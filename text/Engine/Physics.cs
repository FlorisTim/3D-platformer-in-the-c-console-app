using System.Text;
using text.Assets.Entities;
using text.Engine.Render;
using text.Multiplayer;

namespace text
{
   
    internal class Physics
    {



        public static int hitboxArraySize = 0;

        //nice to have

        public static double GetDirFrom(Vector2 pos1,Vector2 pos2)
        {
            return Math.Atan2((pos2.X - pos1.X), (pos2.Y - pos1.Y));
        }
        public struct Vector2
        {
            public double X;
            public double Y;

            public Vector2(double x, double y)
            {
                X = x;
                Y = y;
            }
        }
        public struct Vector3
        {
            public double X;
            public double Y;
            public double Z;

            public Vector3(double x, double y, double z)
            {
                X = x;
                Y = y;
                Z = z;
            }
        }

        public struct Plane
        {
            public Vector3 A;
            public Vector3 B;
            public Vector3 C;
            public Vector3 D;

            public Plane(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
            {
                A = a;
                B = b;
                C = c;
                D = d;
            }
        }

        public static Vector3 ParseVector3(string line)
        {
            string[] parts = line.Split(',');

            double x = double.Parse(parts[0], Program.ci);
            double y = double.Parse(parts[1], Program.ci);
            double z = double.Parse(parts[2], Program.ci);

            return new Vector3(x, y, z);
        }
        public static Vector3 AddVector3(Vector3 a, Vector3 b)
        {
            return (
                new Vector3(
                    a.X + b.X,
                    a.Y + b.Y,
                    a.Z + b.Z)
                );


        }
        public static Vector3 DivVector3(Vector3 a, Vector3 b)
        {
            return (
                new Vector3(
                    a.X / b.X,
                    a.Y / b.Y,
                    a.Z / b.Z)
                );


        }
        public static Vector3 SubVector3(Vector3 a, Vector3 b)
        {
            return (
                new Vector3(
                    a.X - b.X,
                    a.Y - b.Y,
                    a.Z - b.Z)
                );


        }
        public static bool CompareVector3(Vector3 a, Vector3 b)
        {
            return a.X == b.X&&
                   a.Y == b.Y&&
                   a.Z == b.Z;
        }

        public static bool ComparePlane(Plane plane1, Plane plane2)
        {
            return CompareVector3(plane1.A, plane2.A) &&
                   CompareVector3(plane1.B, plane2.B) &&
                   CompareVector3(plane1.C, plane2.C) &&
                   CompareVector3(plane1.D, plane2.D);
        }
        public static Vector3 RotateVector3(Vector3 pos, Vector3 dir)
        {
            double x = pos.X;
            double y = pos.Y;
            double z = pos.Z;


            double sinX = Math.Sin(-dir.X);
            double cosX = Math.Cos(-dir.X);

            double sinY = Math.Sin(-dir.Y);
            double cosY = Math.Cos(-dir.Y);

            double sinZ = Math.Sin(-dir.Z);
            double cosZ = Math.Cos(-dir.Z);

            Vector2 t;

            t = Render.RotatePlane(x, z, sinY, cosY);
            x = t.X;
            z = t.Y;

            t = Render.RotatePlane(y, z, sinX, cosX);
            y = t.X;
            z = t.Y;

            t = Render.RotatePlane(x, y, sinZ, cosZ);
            x = t.X;
            y = t.Y;

            return new(x, y, z);


        }
        public static bool AABBCollision(Vector3 pos1, Vector3 size1, Vector3 pos2, Vector3 size2)
        {
            return (
                    Math.Abs(pos1.X - pos2.X) < (size1.X + size2.X) * 0.5 &&
                    Math.Abs(pos1.Y - pos2.Y) < (size1.Y + size2.Y) * 0.5 &&
                    Math.Abs(pos1.Z - pos2.Z) < (size1.Z + size2.Z) * 0.5
                    );
        }



       
    }
}