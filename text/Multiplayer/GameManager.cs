using online;
using System;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using text.Assets.Entities;
using text.Engine.Render;
using text.Multiplayer;

namespace text.Multiplayer
{
    internal partial class GameManagement
    {
        public static List<Model.Triangle> gameTriangles = new List<Model.Triangle>();
        public static List<Model.Box> gameHitboxes = new List<Model.Box>();
        public static List<Entities> gameEntities = new List<Entities>();

        static char argDiv = ':';
        static char datDiv = ';';
        static char sdaDiv = '=';

        static Render render;
        static Physics physics;

        static int expect = 0;
        static int expectmx = 0;
        static int errors = 0;

        static string request;

        static bool clientListening = false;

        public static bool hosting = false;
        public static bool hostBehaviour = true;
        public static string EncodeData(object[] objects, bool includeLast = false)
        {
            string output = "";
            int index = 0;
            foreach (object obj in objects)
            {
                index++;

                //INTERFACES ARE AMAZING!!!!
                if (obj is IFormattable)
                {
                    IFormattable f = (IFormattable)obj;
                    output += f.ToString(null, Program.ci);
                } else if (obj is string)
                {
                    string f = (string)obj;
                    output += f.ToString(Program.ci);
                }
                else if (obj is bool)
                {
                    bool f = (bool)obj;
                    output += f.ToString(Program.ci);
                }
                else
                {
                    Console.WriteLine("WHAT THE HELLY IS THIS TYPE?????? " + obj.GetType().ToString());
                }

                if (index < objects.Length || includeLast)
                {
                    output += datDiv;
                }

            }
            return output;
        }

        public static void BootPlayer(bool external = true)
        {
            gameEntities.Clear();
            gameHitboxes.Clear();
            gameTriangles.Clear();
            Engine.Camera.Cameras[0].Rotation.X = 0;
            Engine.Camera.Cameras[0].Rotation.Y = 0;
            Engine.Camera.Cameras[0].Rotation.Z = 0;
            Engine.Camera.Cameras[0].Position.X = 0;
            Engine.Camera.Cameras[0].Position.Y = 0;
            Engine.Camera.Cameras[0].Position.Z = 0;
            if (external)
            {
                Program.t = 80 + Program.loadTime;
                Program.GameState = "MainMenu";
            }
            Client.Disconnect();
            Host.Disconnect();

            hosting = false;
            hostBehaviour = true;

            AssignPlatform(-55, -40, 40, 5, 20, 44, true);

            ClearEntityArray();

            CreateEntity("enemy", new(3, 6, 3), new(-30, 200, 70), new(0, 0, 0));
            CreateEntity("enemy", new(3, 6, 3), new(-30, 210, 85), new(0, 0, 0));
            CreateEntity("enemy", new(3, 6, 3), new(-20, 220, 50), new(0, 0, 0));
            CreateEntity("enemy", new(3, 6, 3), new(002, 230, 63), new(0, 0, 0));
        }
        public static string Prompt(string prompt)
        {
            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.White;
            Console.WriteLine(prompt);
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Black;
            return Console.ReadLine();
        }
        public static void AssignClasses(Render r, Physics p)
        {
            render = r;
            physics = p;
        }
        public static void PromptPlayerIntent(string already = null)
        {
            string prompt = already;
            if (already == null)
            {
                prompt = Prompt("SinglePlayer/Host/Join");
            }

            switch (prompt.ToLower().Trim())
            {
                case "host":
                    hostBehaviour = true;
                    StartHosting();
                    break;
                case "join":
                    hostBehaviour = false;
                    MultiPlayer();
                    break;
                default:
                    SinglePlayer();
                    hostBehaviour = true;
                    break;
            }
        }
        public static void UpdatePlayerVelocities(Physics.Vector3 vel)
        {

        }
        public static void AssignPlatform(double x, double y, double z, double size, int square, int color, bool hitbox, bool alternating = true)
        {
            for (double i = 0; i < square * square; i++)
            {
                double xof = (i % square * size);
                double zof = Math.Floor(i / square) * size;


                AssignRectangleToArray(x + xof, y, z + zof, size, size, size, (int)(alternating ? (i % 3)+ color : color));

             }
            if (hitbox)
            { AssignHitboxToArray(x + (size * square) / 2, y + size / 2, z + (size * square / 2), size * square, size, size * square, 1); }
        }
        public static Entities CreateEntity(string name, Physics.Vector3 hitbox, Physics.Vector3 position, Physics.Vector3 rotation, int id = 0)
        {
            Entities entity = new Entities(physics, render, name, hitbox, position, rotation, id);
            gameEntities.Add(entity);
            return entity;
        }
        public static void GenerateTestWorld()
        {
            int x = 0;
            int y = -30;
            int z = 0;
            int off = 10;
            AssignPlatform(x, y, z, 3, 35, 18, true);

            z += 30;
            x += 50;
            CreateEntity("portal1", new(0, 0, 0), new(x, y, z), new(0, 0, 0));


            z += 1000;
            AssignPlatform(x, y, z, 3, 35, 41, true);
            z += 30;
            x += 25;
            CreateEntity("portal2", new(0, 0, 0), new(x, y, z), new(0, 0, 0));

        }
        public static void GenerateWorld()
        {
            Random rnd = new Random();

            int x = 0;
            int y = -30;
            int z = 0;

            for (int i = 0; i < 25; i++)
            {

                int selected = rnd.Next(0, 5);
                if (i < 3) { selected = 999; }
                switch (selected)
                {
                    case 0:
                        CreateEntity("platformA", new(35, 5, 35), new(x + 17, y, z + 17), new(0, 0, 0),0);

                        break;
                    case 1:
                        CreateEntity("platformB", new(35, 5, 35), new(x + 17, y + 60, z + 17), new(0, 0, 0),0);
                        y += 120;
                        break;
                    case 2:
                        CreateEntity("platformC", new(35, 5, 35), new(x + 17, y, z + 17), new(0, 0, 0),0);
                        break;
                    default:
                        AssignPlatform(x, y, z, 5, 7, 236, true);
                        if (rnd.Next(0, 5) == 0)
                        {
                            CreateEntity("enemy", new(3, 6, 3), new(x + 17, y + 25, z + 17), new(0, 0, 0), rnd.Next(int.MinValue, int.MaxValue));
                        }
                        break;

                }



                y += rnd.Next(0, 15);

                int changeforward = 70 + rnd.Next(0, 30);
                int changesideward = rnd.Next(-30, 30);

                z += changeforward;
                x += changesideward;


            }
            AssignPlatform(x, y, z, 5, 7, 143, true);
            for (int i = 0; i < 10; i++)
            {
                z += 35;
                AssignPlatform(x, y, z, 5, 7, 143, true);
                
            }
            
            CreateEntity("portal1", new(0, 0, 0), new(x+6, y+5, z+15), new(0, 0, 0));

            AssignPlatform(0, 0, -2000, 5, 15, 18, true);
            CreateEntity("portal2", new(0, 0, 0), new(6, 5, -1985), new(0, 0, 0));
        }

    }
}