using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using text.Assets.Entities;
using text.Multiplayer;

namespace text.Engine
{
    internal class Camera
    {
        public static Dictionary<int, Camera> Cameras = new Dictionary<int, Camera>();

        public Physics.Vector3 Position;
        public Physics.Vector3 Rotation;
        public Screen CameraScreen;
        public Render.Render render;

        public bool Main;
        public struct Screen()
        {
            public int width;
            public int height;
            public Pixel[][] screen;
            public void setSize(int width,int height)
            {
                this.width = width;
                this.height = height;

                screen = new Pixel[height][];
                for (int y = 0; y < height; y++)
                {
                    screen[y] = new Pixel[width];
                }
            }
        }
        public struct Pixel()
        {
            public char Symbol;
            public int Color;
            public double Zdepth;
        }
        public Camera(Render.Render render, Physics.Vector3 pos, Physics.Vector3 dir, bool main = false)
        {
            
            this.render = render;
            Position = pos;
            Rotation = dir;
            Main = main;
            if (!main)
            {
                CameraScreen.setSize(render.width,render.height);
            }
          
        }

        public void SetPos(Physics.Vector3 pos)
        {
            Position = pos;
        }

        public void SetDir(Physics.Vector3 dir)
        {
            Rotation = dir;
        }

        public void Update(List<Model.Triangle> triangles, int id = 0)
        {
            Model.Triangle[] trigs = triangles.ToArray();

            render.camDirX = Rotation.X;
            render.camDirY = Rotation.Y;
            render.camDirZ = Rotation.Z;

            render.camX = Position.X;
            render.camY = Position.Y;
            render.camZ = Position.Z;

            render.FillField(' ');
            render.DrawTriangleArray();
            Particles.DrawAll();
            Entities[] entities = GameManagement.gameEntities.ToArray();
            for (int i = 0; i < entities.Length; i++)
            {
                entities[i].Render(id);
            }
            
            for (int i = 0;i < trigs.Length; i++)
            {
                Model.Triangle trig = trigs[i];

                render.DrawTriCamVector3(trig.point1, trig.point2, trig.point3, true, trig.color);
            }

            if (Main)
            {
                
                Console.SetCursorPosition(0, 0);
                render.RenderField();
            }
            if (!Main)
            {
                CameraScreen = render.ReturnField();
            }
        }
    }
}
