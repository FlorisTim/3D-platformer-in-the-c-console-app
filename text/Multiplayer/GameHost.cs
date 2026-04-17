using online;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using text.Assets.Entities;
using text.Engine;

namespace text.Multiplayer
{
    internal partial class GameManagement
    {
        public static void StartedHosting()
        {
            hosting = true;
            ClearTriangleArray();
            ClearHitboxArray();
            ClearEntityArray();

            Client.Id = 0;

            CreateEntity("player", new(7, 14, 7), new(17, 200, 17), new(0, 0, 0), Client.Id);

            if (Program.testWorld)
            {
                GenerateTestWorld();
            }
            else
            {
                GenerateWorld();
            }

            new Thread(() =>
            {
                while (hosting)
                {                    
                    ParseHostCommand(Host.Receive());
                }
            }).Start();

        }
        public static void HostSendHitboxArray(int client)
        {
            
                Host.Send($"-1:Expect:{gameHitboxes.Count}", client);
                Thread.Sleep(5000);
                for (int i = 0; i < gameHitboxes.Count; i++)
                {

                    StringBuilder sb = new StringBuilder();
                    sb.Append($"-1:AssignHitboxToArray:");

                    Model.Box tr = gameHitboxes[i];

                    sb.Append(EncodeData([tr.X,tr.Y,tr.Z,tr.Xs,tr.Ys,tr.Zs,tr.Color]));


                    Host.Send(sb.ToString(), client);
                    Thread.Sleep(20);
                }
                Thread.Sleep(1000);
                Host.Send($"-1:Finished:0", client);
          
        }
        public static void HostSendTriangleArray(int client)
        {
            int ext = 37;
   
                Host.Send($"-1:Expect:{gameTriangles.Count}", client);
                Thread.Sleep(5000);
                for (int i = 0; i < gameTriangles.Count; i += ext+1)
                {

                    StringBuilder sb = new StringBuilder();
                    sb.Append($"-1:AssignTriangleToArray:");

                    Model.Triangle tr = gameTriangles[i];

                    sb.Append(EncodeData([tr.point1.X, tr.point1.Y, tr.point1.Z], true));
                    sb.Append(EncodeData([tr.point2.X, tr.point2.Y, tr.point2.Z], true));
                    sb.Append(EncodeData([tr.point3.X, tr.point3.Y, tr.point3.Z], true));
                    sb.Append(EncodeData([tr.color]));

                    for (int j = 0; j < ext; j++)
                    {
                        if (i < gameTriangles.Count - (j + 2))
                        {
                            tr = gameTriangles[i + (j + 1)];
                            sb.Append(sdaDiv);

                            sb.Append(EncodeData([tr.point1.X, tr.point1.Y, tr.point1.Z], true));
                            sb.Append(EncodeData([tr.point2.X, tr.point2.Y, tr.point2.Z], true));
                            sb.Append(EncodeData([tr.point3.X, tr.point3.Y, tr.point3.Z], true));
                            sb.Append(EncodeData([tr.color]));
                        }
                    }


                    Thread.Sleep(10);
                    Host.Send(sb.ToString(), client);
                }
                Thread.Sleep(1000);
                Host.Send($"-1:Finished:0", client);

        }
        public static void HostSendEntityArray(int client)
        {

            int ext = 0;

                Host.Send($"-1:Expect:{gameEntities.Count}", client);
                Thread.Sleep(5000);
                for (int i = 0; i < gameEntities.Count; i += ext + 1)
                {

                    StringBuilder sb = new StringBuilder();
                    sb.Append($"-1:CreateEntity:");

                    Entities tr = gameEntities[i];

                    sb.Append(tr.toString(true));

                    for (int j = 0; j < ext; j++)
                    {
                        if (i < gameEntities.Count - (j + 2))
                        {
                            tr = gameEntities[i + (j + 1)];
                            sb.Append(sdaDiv);
                            sb.Append(tr.toString(true));
                        }
                    }


                    Thread.Sleep(10);
                    Host.Send(sb.ToString(), client);
                }
                Thread.Sleep(1000);
                Host.Send($"-1:Finished:0", client);



        }
        public static void ParseHostCommand(string command)
        {

            if (command == null) { return; }
            if (!command.Contains(argDiv)) { return; }

            //Console.WriteLine($"host received: {command}");

            string[] arguments = command.Split(argDiv);

            if (arguments.Length < 3) { return; }
            int origin = -1;
            if (!int.TryParse(arguments[0], out origin)) {  return; }

            switch (arguments[1].Trim())
            {
                case "RequestAll":
                    new Thread(() => { HostSendTriangleArray(origin);
                        HostSendHitboxArray(origin);
                        HostSendEntityArray(origin);
                    }).Start();
                    break;
                case "RequestTriangles":
                    Console.WriteLine("triangles requested!");
                    new Thread(() => { HostSendTriangleArray(origin); }).Start();
                    break;
                case "RequestHitboxes":
                    Console.WriteLine("hitboxes requested!");
                    new Thread(() =>
                    {
                        HostSendHitboxArray(origin);
                    }).Start();
                    break;
                case "RequestEntities":
                    new Thread(() =>
                    {
                        Console.WriteLine("entities requested!");
                        HostSendEntityArray(origin);
                    }).Start();
                    break;
            }
            if (arguments.Length == 4)
            {
                switch (arguments[3].Trim())
                {
                    case "Redirect":
                        Host.SendtoAllExcept(command, origin);
                        if (origin != Client.Id)
                        {
                            ParseClientCommand(command);
                        }
                        break;
                    case "Echo":
                        Host.SendtoAllExcept(command, -1);
                        break;
                    case "Back":
                        Host.Send(command, origin);
                        break;
                }
            }
            

        }
        public static void StartHosting()
        {
            string code = Host.HostAndJoin(4990);
            Thread.Sleep(1000);
            Console.Clear();
            render.FillField(' ');
            Program.extraTrigs.Clear();
            Program.RenderText("YOUR JOIN CODE", new(-95, 40, 30), new(1, 1, 1));
            Program.RenderText(code, new(-52, 10, 30), new(1, 1, 1), -100);
            Camera.Cameras[0].Update(Program.extraTrigs);
            Prompt("");
            for (int i = 0; i < 10; i++)
            {
                Host.SendtoAllExcept("-1:StopWaiting:0", -1);
                Thread.Sleep(50);
            }
        }
    }
}
