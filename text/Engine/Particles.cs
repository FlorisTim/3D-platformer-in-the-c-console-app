using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;


namespace text.Engine
{
    internal class Particles
    {
        static Random rnd = new Random();
        public static Dictionary<int, Particles> particles = new Dictionary<int, Particles>();
        public static void Explosion(Render.Render render, Physics.Vector3 pos)
        {
            Add(render, pos, new(0,  5, 0), 160);
            Add(render, pos, new(-1, 5, 0), 160);            
            Add(render, pos, new(0,  5, -1), 160);
            Add(render, pos, new(1,  5, 0), 160);
            Add(render, pos, new(0,  5, 1), 160);            
            Add(render, pos, new(.6,  5, .6), 160);
            Add(render, pos, new(-.6, 5, .6), 160);
            Add(render, pos, new(-.6, 5, -.6), 160);
            Add(render, pos, new(.6,  5, -.6), 160);

        }
        public static void GroundHit(Render.Render render, Physics.Vector3 pos)
        {
            Add(render, pos, new(-1, 2, 0), 240);
            Add(render, pos, new(0, 2, -1), 240);
            Add(render, pos, new(1, 2, 0), 240);
            Add(render, pos, new(0, 2, 1), 240);
            Add(render, pos, new(.6, 2, .6), 240);
            Add(render, pos, new(-.6, 2, .6), 240);
            Add(render, pos, new(-.6, 2, -.6), 240);
            Add(render, pos, new(.6, 2, -.6), 240);

        }
        public static void ProcessAll()
        {
            int[] keys = particles.Keys.ToArray();
            for (int i = 0; i < keys.Length; i++)
            {
                particles[keys[i]].Process();
            }
        }
        public static void DrawAll()
        {
            int[] keys = particles.Keys.ToArray();
            for (int i = 0; i < keys.Length; i++)
            {
                particles[keys[i]].Draw();
            }
        }
        public static void Add(Render.Render render, Physics.Vector3 pos, Physics.Vector3 vel, int color)
        {
            
            int selected = rnd.Next(int.MinValue ,int.MaxValue);
            particles.Add(selected, new(render, pos, vel, color,selected));
        }


        Render.Render render;

        public int id;
        public Physics.Vector3 Pos;
        public Physics.Vector3 Velocity;
        public Physics.Vector3 Div = new(1.03, 1, 1.03);
        public Physics.Vector3 Sub = new(0,.2,0);
        public int lifetime = 0;
        public int Color;

        public Particles(Render.Render render,Physics.Vector3 pos, Physics.Vector3 velocity, int color, int id)
        {
            this.render = render;
            Pos = pos;
            Velocity = velocity;
            Color = color;
            this.id = id;
        }
        public void Draw()
        {
            render.DrawTriCamVector3(Pos, Physics.AddVector3(Pos, new(0, 3, 0)), Physics.AddVector3(Pos, new(3, 0, 3)), true, Color);
        }

        public void Process()
        {
            double chosenDt = Program.deltaTime / 2;

            Velocity = Physics.SubVector3(Velocity, Sub);
            Velocity = Physics.DivVector3(Velocity, Div);

            Pos = Physics.AddVector3(Pos, Velocity);

            lifetime++;

            if (lifetime > 500)
            {
                particles.Remove(id);
            }

        }
    }
}
