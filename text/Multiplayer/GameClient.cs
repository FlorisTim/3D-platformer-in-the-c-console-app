using online;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using text.Assets.Entities;
using text.Engine;

namespace text.Multiplayer
{
    internal partial class GameManagement
    {
        public static bool Waiting = true;
        public static void Join(string join)
        {
            Waiting = true;
            Client.JoinIPAndPort(join);
            string received = "";
            new Thread(() =>
            {
                while (true)
                {
                    if (clientListening)
                    {
                        received = Client.Receive();
                        received = received == null ? "" : received;
                        ParseClientCommand(received);
                    }
                }
            }).Start();
        }
        public static void ClientRequest(string request, string loading)
        {
            Console.Clear();
            expect = 2;
            expectmx = -1;
            string received = "";
            Client.Send($"{Client.Id}:{request}:");
            clientListening = true;
            int patience = 0;
            while (expect > 1)
            {
                patience++;
                Thread.Sleep(500);
            }

        }
        public static void ParseClientCommand(string command)
        {
            if (command == null) { return; }
            if (!command.Contains(argDiv)) { return; }

            string[] arguments = command.Split(argDiv);

            string[] process;
            double x = 0;
            double y = 0;
            double z = 0;
            double x1 = 0;
            double y1 = 0;
            double z1 = 0;
            string name = "";
            int id = -2;

            if (arguments.Length < 3) { return; }
            int origin = -1;
            int.TryParse(arguments[0], out origin);

            //Console.WriteLine($"received {command}");

            if (arguments[1].Contains("SetEntity"))
            {
                process = arguments[2].Split(datDiv);
                try
                {
                    x = double.Parse(process[0], Program.ci);
                    y = double.Parse(process[1], Program.ci);
                    z = double.Parse(process[2], Program.ci);

                    if (arguments[1].Contains("Vel"))
                    {
                        x1 = double.Parse(process[3],Program.ci);
                        y1 = double.Parse(process[4],Program.ci);
                        z1 = double.Parse(process[5], Program.ci);
                        name = process[6];

                        id = int.Parse(process[7], Program.ci);
                    }
                    else
                    {

                        name = process[3];

                        id = int.Parse(process[4], Program.ci);
                    }

                }
                catch (Exception e)
                {
                    Console.WriteLine($"problem parsing: {e}");
                    return;
                }
            }

            switch (arguments[1])
            {
                case "StopWaiting":
                    Waiting = false;
                    break;
                case "SetTimer":
                    try
                    {
                        int timer = int.Parse(arguments[2], Program.ci);
                        foreach (Entities e in gameEntities)
                        {
                            e.timer = timer;
                        }
                    }
                    catch { return; }
                    break;
                case "AssignTriangleToArray":
                    AssignTriangleFromString(arguments[2]);
                    break;
                case "AssignHitboxToArray":
                    AssignHitboxFromString(arguments[2]);
                    break;
                case "CreateEntity":
                    CreateEntityFromString(arguments[2]);
                    break;
                case "Expect":

                    expect = int.Parse(arguments[2], Program.ci);
                    expectmx = expect;
                    errors = 0;
                    break;
                case "SetEntityPos":

                    foreach (Entities e in gameEntities)
                    {

                        if (e.Name == name)
                        {
                            if (e.id == id)
                            {
                                e.X = x;
                                e.Y = y;
                                e.Z = z;
                            }
                        }

                    }
                    break;
               
                case "SetEntityVel":
                   
                    foreach (Entities e in gameEntities)
                    {
                        if (e.Name == name)
                        {
                            if (e.id == id)
                            {
                                e.Xvel = x;
                                e.Yvel = y;
                                e.Zvel = z;
                                e.dirXvel = x1;
                                e.dirYvel = y1;
                                e.dirZvel = z1;
                            }
                        }
                    }
                    break;
                case "SetEntityDir":

                    foreach (Entities e in gameEntities)
                    {
                        if (e.Name == name)
                        {
                            if (e.id == id)
                            {
                                e.dirX = x;
                                e.dirY = y;
                                e.dirZ = z;
                            }
                        }
                    }
                    break;

            }
        }
        public static void CreateEntityFromString(string input)
        {
            string[] entities = input.Split(sdaDiv);

            foreach (string entity in entities)
            {
                string[] data = entity.Split(datDiv);
                try
                {
                    CreateEntity(data[0],
                        new(
                            double.Parse(data[1],Program.ci),
                            double.Parse(data[2],Program.ci),
                            double.Parse(data[3], Program.ci)
                            ),
                        new(
                            double.Parse(data[4],Program.ci),
                            double.Parse(data[5],Program.ci),
                            double.Parse(data[6], Program.ci)
                            ),
                        new(
                            double.Parse(data[7],Program.ci),
                            double.Parse(data[8],Program.ci),
                            double.Parse(data[9], Program.ci)
                            ),
                        int.Parse(data[10], Program.ci)
                        );
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                catch
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    errors++;
                }
                expect -= 1;
                Console.WriteLine($"Attempted Entity {gameEntities.Count}");
                Console.ForegroundColor = ConsoleColor.White;
                
            }
        }
        public static void SinglePlayer()
        {
            Host.HostAndJoinLocally(4990);
            Thread.Sleep(1000);
            GameManagement.hosting = false;
        }
        public static void AssignTriangleFromString(string input)
        {
            string[] triangles = input.Split(sdaDiv);

            foreach (string triangle in triangles)
            {
                string[] data = triangle.Split(datDiv);
                try
                {
                    AssignTriangleToArray(
                        new(
                            double.Parse(data[0],Program.ci),
                            double.Parse(data[1],Program.ci),
                            double.Parse(data[2],Program.ci)
                            ),                 
                        new(                   
                            double.Parse(data[3],Program.ci),
                            double.Parse(data[4],Program.ci),
                            double.Parse(data[5],Program.ci)
                            ),                 
                        new(                   
                            double.Parse(data[6],Program.ci),
                            double.Parse(data[7],Program.ci),
                            double.Parse(data[8], Program.ci)
                            ),
                        int.Parse(data[9], Program.ci),
                        true
                        );
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                catch
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    errors++;
                }
                Console.WriteLine($"Attempted triangle {gameTriangles.Count}");
                expect -= 1;
                Console.ForegroundColor = ConsoleColor.White;
            }
        }
        public static void AssignHitboxFromString(string input)
        {
            string[] boxes = input.Split(sdaDiv);

            foreach (string box in boxes)
            {
                string[] data = box.Split(datDiv);
                try
                {
                    AssignHitboxToArray(

                        double.Parse(data[0],Program.ci),
                        double.Parse(data[1],Program.ci),
                        double.Parse(data[2],Program.ci),
                        double.Parse(data[3],Program.ci),
                        double.Parse(data[4],Program.ci),
                        double.Parse(data[5], Program.ci),

                        int.Parse(data[6], Program.ci)

                        );
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                catch
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    errors++;
                }
                Console.WriteLine($"Attempted hitbox {gameHitboxes.Count}");
                expect -= 1;
                Console.ForegroundColor = ConsoleColor.White;
            }
        }
        public static void MultiPlayer()
        {
            string input = Prompt("Enter the join code to join");
            Console.WriteLine(Host.TextToIp(input).ToString());
            Join($"{Host.TextToIp(input).ToString()}:4990");
            Console.WriteLine("Waiting for id...");
            while (Client.Id < 0)
            {
                Thread.Sleep(100);
            }

            gameTriangles.Clear();
            gameHitboxes.Clear();
            gameEntities.Clear();

            int attempts = 0;

            while (gameTriangles.Count < 2)
            {
                attempts++;
                Thread.Sleep(5000);
                Console.Clear();
                Console.WriteLine($"Triangles Attempt {attempts}");
                ClientRequest("RequestTriangles", "Triangles");

            }
            attempts = 0;
            while (gameHitboxes.Count < 2)
            {
                attempts++;
                Thread.Sleep(5000);
                Console.Clear();
                Console.WriteLine($"Hitboxes Attempt {attempts}");
                ClientRequest("RequestHitboxes", "Hitboxes");

            }
            attempts = 0;
            while (gameEntities.Count < 2)
            {
                attempts++;
                Thread.Sleep(5000);
                Console.Clear();
                Console.WriteLine($"Entities Attempt {attempts}");
                ClientRequest("RequestEntities", "Entities");

            }
            Thread.Sleep(1000);
            Console.Clear();
            Console.WriteLine($"{gameTriangles.Count} Triangles, {gameHitboxes.Count} Hitboxes, {gameEntities.Count} Entities");
            clientListening = true;
            ClientSendRedir("CreateEntity",$"{CreateEntity("player", new(7, 14, 7), new(17, 200, 17), new(0, 0, 0), Client.Id).toString()}");
            Console.Clear();
            render.FillField(' ');
            Program.extraTrigs.Clear();
            Program.RenderText("WAITING", new(-95, 40, 30), new(1, 1, 1));
            Program.RenderText("FOR HOST", new(-95, 10, 30), new(1, 1, 1));
            Camera.Cameras[0].Update(Program.extraTrigs);
            while (Waiting)
            {
                Thread.Sleep(500);
            }


        }
        public static void ClientSendRedir(string cmd,string arguments)
        {
            Client.Send($"{Client.Id}{argDiv}{cmd}{argDiv}{arguments}{argDiv}Redirect");
        }
    }
}
