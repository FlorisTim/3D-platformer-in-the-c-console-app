using online;
using System;
using System.Drawing;
using System.Globalization;
using System.Net;
using System.Net.WebSockets;
using System.Numerics;
using System.Reflection;
using text.Assets.Entities;
using text.Engine;
using text.Engine.Render;
using text.ModelManagement;
using text.Multiplayer;


namespace text
{
    
    internal class Program
    {
        public static CultureInfo ci = CultureInfo.InvariantCulture;
        public static List<Model.Triangle> extraTrigs = new List<Model.Triangle>();
        public static double t = 0;
        public static string GameState = "Startup";
        public static double loadTime = 50;
        public static double deltaTime = 1;
        public static bool testWorld = false;
        static void Main(string[] args)
        {

            //prep
            Console.CursorVisible = true;

            //classes
            Random random = new Random();

            Input input = new Input();
            Physics physics = new Physics();
            Render render = new Render();

            GameManagement.AssignClasses(render, physics);

            int m = 5;

            int Swidth = 75 * m;
            int Sheight = 45 * m;

            //creating scene

            render.FOV = 10 * m;

            int menuSelectedOption = 0;
            long delaycheck = 6;
            
            
            bool LiveOpt = false;
            string assetLoad = "TotalManifest.fman0";

            //debug option
            Console.WriteLine("debug, test, or press enter to continue normally");
            string prompt = Console.ReadLine();

            if (prompt == "debug")
            {
                while (prompt != "ext")
                {
                    Console.Clear();
                    Console.WriteLine("--------------------------.");
                    Console.WriteLine("clt - change load time    ]");
                    Console.WriteLine("css - change screen size  ]");
                    Console.WriteLine("fov - set FOV             ]");
                    Console.WriteLine("fgs - force game state    ]");
                    Console.WriteLine("lop - toggle live opt     ]");
                    Console.WriteLine("cal - change assets file  ]");
                    Console.WriteLine("twd - testworld           ]");
                    Console.WriteLine("--------------------------:");
                    Console.WriteLine("ovw - returns all vars    ]");
                    Console.WriteLine("ext - exit debug          ]");
                    Console.WriteLine("--------------------------`");
                    prompt = Console.ReadLine();
                    Console.WriteLine();

                    switch (prompt)
                    {
                        case "twd":
                            testWorld = !testWorld;
                            Console.WriteLine($"Toggled testworld: {testWorld}");
                            break;
                        case "clt":
                            Console.WriteLine($"Current load time is {loadTime}, change it to");
                            loadTime = int.Parse(Console.ReadLine(),ci);
                            break;
                        case "css":
                            Console.WriteLine($"Current screen dimensions are {Swidth}x{Sheight}");
                            Console.WriteLine("Change width to");
                            Swidth = int.Parse(Console.ReadLine(),ci);
                            Console.WriteLine("Change heigth to");
                            Sheight = int.Parse(Console.ReadLine(),ci);

                            break;
                        case "fov":
                            Console.WriteLine($"Current FOV is {render.FOV}, change it to");
                            render.FOV = int.Parse(Console.ReadLine(),ci);
                            break;
                        case "fgs":
                            Console.WriteLine($"Game will start with gamestate \"{GameState}\", change it to");
                            GameState = Console.ReadLine();
                            break;
                        case "lop":
                            Console.WriteLine($"Live opt is currently set to {LiveOpt}, change it to");
                            LiveOpt = bool.Parse(Console.ReadLine());
                            break;
                        case "cal":
                            Console.WriteLine($"Assets file is currently set to {assetLoad}, change it to");
                            assetLoad = Console.ReadLine();
                            break;
                        case "ovw":
                            Console.WriteLine($"load time                 {loadTime}");
                            Console.WriteLine($"screen dimensions         {Swidth}x{Sheight}");
                            Console.WriteLine($"FOV                       {render.FOV}");
                            Console.WriteLine($"GameState                 \"{GameState}\"");
                            Console.WriteLine($"LiveOpt                   {LiveOpt}");
                            Console.WriteLine($"Assets File               \"{assetLoad}\"");
                            Console.WriteLine();
                            Console.WriteLine("Press enter");
                            Console.ReadLine();

                            break;
                    }
                }
            }
            Console.Clear();


            //loading assets
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Loading Assets");

            RMALoader.Load(assetLoad);

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Press enter to continue");
            Console.ReadLine();

            if (prompt == "test")
            {

                Console.Clear();
                render.CreateField(100, 100);
                Console.WriteLine("[TEST]");
                string test = Console.ReadLine();
                render.FillField('T');
                Console.Clear();
                render.RenderField();
                prompt = Console.ReadLine();
                double tim = 0;

                Console.CursorVisible = false;

                if (prompt != "edit")
                {
                    while (!Input.Key('z'))
                    {
                        Input.CheckKey();
                        if (Input.Key('w'))
                        {
                            render.camZ++;
                        }
                        if (Input.Key('s'))
                        {
                            render.camZ--;
                        }
                        tim += 0.01;

                        render.FillField(' ');

                        Console.SetCursorPosition(0, 0);
                        render.RenderFModel(FullModel.FullModels[test], new(0, 0, 20), new(Math.Sin(tim), Math.Cos(tim), Math.Sin(tim)));
                        render.RenderField();


                    }
                }
                Console.ForegroundColor = ConsoleColor.DarkBlue;

                if (prompt == "edit")
                {
                    double rotationX = 0;
                    double rotationY = 0;
                    double rotationZ = 0;

                    bool renderModel = true;
                    bool renderBones = false;

                    int selectedBone = -1;
                    int selectedModel = -1;
                    int selectedTriangle = -1;

                    bool focus = false;

                    List<Model.Triangle> triangles = new List<Model.Triangle>();

                    Rig.Bone sb = new Rig.Bone();
                    Model md = new(null, null);

                    while (prompt != "exit")
                    {
                        Input.CheckKey();
                        if (Input.Key('w'))
                        {
                            render.camZ++;
                        }
                        if (Input.Key('s'))
                        {
                            render.camZ--;
                        }
                        tim += 0.01;

                        render.FillField(' ');

                        Console.SetCursorPosition(0, 0);
                        Console.Clear();

                        if (!focus)
                        {
                            render.RenderFModel(FullModel.FullModels[test], new(0, 0, 20), new(rotationX, rotationY, rotationZ), renderBones, renderModel);
                        }
                        else
                        {
                            render.RenderModel(FullModel.FullModels[test].Models[selectedModel], new(0, 0, 20), new(1, 1, 1), new(rotationX, rotationY, rotationZ));
                        }

                        render.RenderField();

                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write("Bones:");
                        for (int i = 0; i < FullModel.FullModels[test].Rig.Data.Length; i++)
                        {
                            if (i != 0)
                            {
                                Console.Write(",");
                            }
                            Console.Write($" {i} = {FullModel.FullModels[test].Rig.Data[i].Name}");

                        }
                        Console.WriteLine();
                        Console.Write("Models:");
                        for (int i = 0; i < FullModel.FullModels[test].Models.Length; i++)
                        {
                            if (i != 0)
                            {
                                Console.Write(",");
                            }
                            Console.Write($" {i} = {FullModel.FullModels[test].Models[i].Name}");

                        }
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Cyan;

                        Console.Write("Editor: ");
                        Console.Write("forward | ");
                        Console.Write("back | ");
                        Console.Write("rotateX | ");
                        Console.Write("rotateY | ");
                        Console.Write("rotateZ | ");
                        Console.Write("resetRotation | ");
                        Console.Write("showModel | ");
                        Console.Write("showBones | ");
                        Console.Write("hideModel | ");
                        Console.Write("hideBones | ");
                        Console.Write("selectBone | ");
                        Console.Write("printRig | ");
                        Console.Write("selectModel | ");
                        Console.Write("printModels | ");


                        if (selectedBone > -1)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;

                            Console.WriteLine();
                            Console.Write($"Bone {selectedBone} / {FullModel.FullModels[test].Rig.Data[selectedBone].Name}: ");
                            Console.Write("deselectBone | ");
                            Console.Write("setParent | ");
                            Console.Write("setX | ");
                            Console.Write("setY | ");
                            Console.Write("setZ | ");
                            Console.Write("setXdir | ");
                            Console.Write("setYdir | ");
                            Console.Write("setZdir | ");
                            Console.Write("setXoff | ");
                            Console.Write("setYoff | ");
                            Console.Write("setZoff | ");
                            Console.Write("setXdiroff | ");
                            Console.Write("setYdiroff | ");
                            Console.Write("setZdiroff | ");
                        }
                        if (selectedModel > -1)
                        {
                            triangles = md.Data.ToList();
                            selectedBone = -1;
                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            Console.Write($"Triangles: {FullModel.FullModels[test].Models[selectedModel].Data.Length}");


                            Console.ForegroundColor = ConsoleColor.Red;

                            Console.WriteLine();
                            Console.Write($"Model {selectedModel} / {FullModel.FullModels[test].Models[selectedModel].Name}: ");
                            Console.Write("deselectModel | ");
                            Console.Write("selectTriangle | ");
                            Console.Write("addTriangle | ");
                            Console.Write("focus | ");

                            if (selectedTriangle > -1)

                            {

                                Console.ForegroundColor = ConsoleColor.Magenta;

                                Console.WriteLine();
                                Console.Write($"Triangle {selectedTriangle}: ");
                                Console.Write("setPoint1X | ");
                                Console.Write("setPoint1Y | ");
                                Console.Write("setPoint1Z | ");
                                Console.Write("setPoint2X | ");
                                Console.Write("setPoint2Y | ");
                                Console.Write("setPoint2Z | ");
                                Console.Write("setPoint3X | ");
                                Console.Write("setPoint3Y | ");
                                Console.Write("setPoint3Z | ");
                                Console.Write("setColor | ");
                                Console.Write("DeleteTriangle | ");

                            }

                        }

                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine();
                        Console.Write("Editor: exit");

                        Console.ForegroundColor = ConsoleColor.White;
                        Console.SetCursorPosition(0, 0);

                        prompt = Console.ReadLine();

                        switch (prompt)
                        {
                            case "focus":
                                focus = !focus;
                                break;
                            case "back":
                                render.camZ -= 1;
                                break;
                            case "forward":
                                render.camZ += 1;
                                break;
                            case "rotateX":
                                rotationX = double.Parse(Console.ReadLine(),ci);
                                break;
                            case "rotateY":
                                rotationY = double.Parse(Console.ReadLine(),ci);
                                break;
                            case "rotateZ":
                                rotationZ = double.Parse(Console.ReadLine(),ci);
                                break;
                            case "resetRotation":
                                rotationX = 0;
                                rotationY = 0;
                                rotationZ = 0;
                                break;
                            case "hideModel":
                                renderModel = false;
                                break;
                            case "showModel":
                                renderModel = true;
                                break;
                            case "hideBones":
                                renderBones = false;
                                break;
                            case "showBones":
                                renderBones = true;
                                break;
                            case "selectBone":
                                selectedBone = int.Parse(Console.ReadLine(),ci);
                                sb = FullModel.FullModels[test].Rig.Data[selectedBone];
                                break;
                            case "selectModel":
                                selectedModel = int.Parse(Console.ReadLine(),ci);
                                md = FullModel.FullModels[test].Models[selectedModel];

                                break;
                            case "printRig":
                                Console.SetCursorPosition(0, 0);
                                Console.Clear();
                                Console.WriteLine(FullModel.FullModels[test].Rig.convertToFile());
                                Console.ReadLine();
                                break;
                            case "printModels":
                                Console.SetCursorPosition(0, 0);
                                Console.Clear();
                                Console.WriteLine(FullModel.FullModels[test].convertModelsToFile());
                                Console.ReadLine();
                                break;
                        }
                        switch (prompt)
                        {
                            case "deselectBone":
                                selectedBone = -1;
                                break;
                            case "setParent":
                                sb.Parent = int.Parse(Console.ReadLine(),ci);
                                break;
                            case "setX":
                                sb.Pos.X = int.Parse(Console.ReadLine(),ci);
                                break;                                
                            case "setY":                              
                                sb.Pos.Y = int.Parse(Console.ReadLine(),ci);
                                break;                                
                            case "setZ":                              
                                sb.Pos.Z = int.Parse(Console.ReadLine(),ci);
                                break;                                
                            case "setXdir":                           
                                sb.Dir.X = int.Parse(Console.ReadLine(),ci);
                                break;                                 
                            case "setYdir":                            
                                sb.Dir.Y = int.Parse(Console.ReadLine(),ci);
                                break;                                 
                            case "setZdir":                            
                                sb.Dir.Z = int.Parse(Console.ReadLine(),ci);
                                break;
                            case "setXoff":
                                sb.PosOff.X = int.Parse(Console.ReadLine(),ci);
                                break;                                   
                            case "setYoff":                              
                                sb.PosOff.Y = int.Parse(Console.ReadLine(),ci);
                                break;                                  
                            case "setZoff":                             
                                sb.PosOff.Z = int.Parse(Console.ReadLine(),ci);
                                break;                                   
                            case "setXdiroff":                           
                                sb.DirOff.X = int.Parse(Console.ReadLine(),ci);
                                break;                                    
                            case "setYdiroff":                            
                                sb.DirOff.Y = int.Parse(Console.ReadLine(),ci);
                                break;                                    
                            case "setZdiroff":                            
                                sb.DirOff.Z = int.Parse(Console.ReadLine(), ci);
                                break;


                        }

                        Model.Triangle triangle = new Model.Triangle();
                        if (selectedTriangle > -1)
                        {
                            triangle = triangles[selectedTriangle];
                        }

                        switch (prompt)
                        {
                            case "deselectModel":
                                selectedModel = -1;
                                break;
                            case "selectTriangle":
                                selectedTriangle = int.Parse(Console.ReadLine(),ci);
                                triangle = triangles[selectedTriangle];
                                break;
                            case "addTriangle":
                                triangles.Add(new(new(0, 0, 0), new(5, 0, 0), new(5, 5, 0), 0));
                                md.Data = triangles.ToArray();
                                break;
                            case "setPoint1X":
                                triangle.point1.X = double.Parse(Console.ReadLine(), ci);
                                break;
                            case "setPoint1Y":
                                triangle.point1.Y = double.Parse(Console.ReadLine(), ci);
                                break;
                            case "setPoint1Z":
                                triangle.point1.Z = double.Parse(Console.ReadLine(), ci);
                                break;
                            case "setPoint2X":
                                triangle.point2.X = double.Parse(Console.ReadLine(), ci);
                                break;
                            case "setPoint2Y":
                                triangle.point2.Y = double.Parse(Console.ReadLine(), ci);
                                break;
                            case "setPoint2Z":
                                triangle.point2.Z = double.Parse(Console.ReadLine(), ci);
                                break;
                            case "setPoint3X":
                                triangle.point3.X = double.Parse(Console.ReadLine(), ci);
                                break;
                            case "setPoint3Y":
                                triangle.point3.Y = double.Parse(Console.ReadLine(), ci);
                                break;
                            case "setPoint3Z":
                                triangle.point3.Z = double.Parse(Console.ReadLine(), ci);
                                break;
                            case "setColor":
                                triangle.color = int.Parse(Console.ReadLine(), ci);
                                break;
                            case "deleteTriangle":
                                triangles.RemoveAt(selectedTriangle);
                                selectedTriangle = -1;
                                break;


                        }

                        if (selectedTriangle > -1)
                        {
                            triangles[selectedTriangle] = triangle;
                            md.Data = triangles.ToArray();

                        }
                        if (selectedBone > -1)
                        {
                            FullModel.FullModels[test].Rig.Data[selectedBone] = sb;
                        }
                        if (selectedModel > -1)
                        {

                            FullModel.FullModels[test].Models[selectedModel] = md;
                        }
                    }
                }

                Console.ForegroundColor = ConsoleColor.White;
            }

            render.CreateField(Swidth, Sheight);

            //informing the player
            Console.Clear();
            Console.WriteLine("zoom out and press enter, then zoom until the white square fits the screen and press enter again");
            Console.ReadLine();


            //hiding the cursor
            Console.CursorVisible = false;

            //player info
            render.FillField('█');

            render.RenderField();

            Console.ReadLine();

            
            long now = 0;

            //main loop

            Random rnd = new Random();

            
            CreateCamera(0);
            CreateCamera(-1);
            CreateCamera(-2);


            while (true)
            {
                now = DateTime.Now.Ticks;

                try
                {
                    gameTick();
                } catch
                {
                    GameManagement.BootPlayer();
                }


                long compared = DateTime.Now.Ticks - now;

                deltaTime = (double)compared / 100000;
                if (LiveOpt == true)
                {
                    render.maxLines += 1;
                    if (compared - 100000 > delaycheck)
                    {
                        render.maxLines -= 2;
                    }

                    render.maxLines = Math.Clamp(render.maxLines, 1, 20);
                }

                extraTrigs.Clear();
            }

            void gameTick()
            {
                t += .05*deltaTime;

                switch (GameState)
                {
                    case "Startup":
                        gameStateStartup(t);
                        break;
                    case "Intro":
                        gameStateIntro(t);
                        break;
                    case "MainMenu":
                        gameStateMainMenu(t);
                        if (t < (80 + loadTime))
                        {
                            t = (80 + loadTime);
                        }
                        break;
                    case "Prep":
                        
                        break;

                }

                
                Entities[] entities = GameManagement.gameEntities.ToArray();
                for (int i = 0; i < entities.Length; i++)
                {
                    entities[i].Update(entities);
                }
                Particles.ProcessAll();

                

                
                Camera.Cameras[0].Update(extraTrigs);

                Input.CheckKey();
                if (Input.Key('r'))
                {
                    render.globalComplex = !render.globalComplex;
                }
                if (Input.Key('z'))
                {
                    t += 5;
                }

                if (Input.Key('+'))
                {
                    m++;
                    Swidth = 75 * m;
                    Sheight = 45 * m;
                    render.FOV = 10 * m;
                    render.CreateField(Swidth, Sheight);
                }
                if (Input.Key('-'))
                {
                    Console.Clear();
                    m--;
                    Swidth = 75 * m;
                    Sheight = 45 * m;
                    render.FOV = 10 * m;
                    render.CreateField(Swidth, Sheight);
                }
                if (Input.keyInfo == ConsoleKey.Escape)
                {
                    GameManagement.BootPlayer();
                    Input.keyInfo = ConsoleKey.None;
                }
            }


            void gameStateStartup(double t)
            {
                RenderText("LOADING ", new(-52, 10, 30), new(1, 1, 1), (int)t * 2);

                if (t > loadTime)
                {
                    GameState = "Intro";
                }
            }
            void gameStateIntro(double t)
            {
                double q = Math.Clamp(Math.Abs(Math.Sin(t)), .5, 1);
                double r = Math.Clamp(Math.Abs(Math.Cos(t)), .5, 1);

                t -= loadTime;

                RenderText("COOL", new(-40, 50, 200 - t * 5), new(r, q, 1));
                RenderText("PLATFORMER", new(-90, 40, 220 - t * 5), new(r, q, 1), 40);

                RenderText("MADE BY", new(-40, 20, 330 - t * 5), new(r, q, 1));
                RenderText("FLORIS TIMMERMANS", new(-120, -20, 350 - t * 5), new(r, q, 1), -162);



                if (t > 70)
                {
                    GameState = "MainMenu";
                }
            }

            
            void gameStateMainMenu(double t)
            {
                if (t < 80 + loadTime)
                {
                    //any first tick code here

                    GameManagement.BootPlayer(false);

                }
           

                string selectedOption = TextMenu(["Singleplayer","host","join"]);

                if (Input.Key('\r'))
                {
                    Console.Clear();
                    GameManagement.PromptPlayerIntent(selectedOption);
                    GameState = "Prep";
                }
            }
            
            
            void CreateCamera(int id)
            {
                bool main = (id == 0);
                Camera.Cameras.Add(id, new(render, new(0, 0, 0), new(0, 0, 0), main));
            }

            string TextMenu(string[] text)
            {
                double x = -90;
                double y = 50;
                int current = 0;
                foreach(string s in text)
                {
                    if (menuSelectedOption == current)
                    {
                        double sin = Math.Clamp(Math.Abs(Math.Sin(t)), .5, 1);
                        double cos = Math.Clamp(Math.Abs(Math.Cos(t)), .5, 1);
                        RenderText(s.ToUpper(), new(x, y, 30), new(sin, cos, 1), -150 + (int)(t*10));
                    } else
                    {
                        RenderText(s.ToUpper(), new(x, y, 30), new(1, 1, 1), -150);
                    }
                    y -= 25;
                    current++;
                }

                if (Input.keyInfo == ConsoleKey.UpArrow)
                {
                    menuSelectedOption = menuSelectedOption < 1 ? text.Length-1 : menuSelectedOption - 1;
                    Input.keyInfo = ConsoleKey.None;
                }
                if (Input.keyInfo == ConsoleKey.DownArrow)
                {
                    menuSelectedOption = (menuSelectedOption+1) % text.Length;
                    Input.keyInfo = ConsoleKey.None;
                }
                return text[menuSelectedOption];
            }


        }
        public static void AddToExtraTrigs(List<Model.Triangle> triangles)
        {
            extraTrigs.AddRange(triangles);
        }
        public static void RenderText(string text, Physics.Vector3 pos, Physics.Vector3 size, int color = 0)
        {
            AddToExtraTrigs(Render.RenderText(text, pos, size, color));
        }

    }
}
