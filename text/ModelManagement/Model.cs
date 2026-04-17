using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using text.ModelManagement;
using static text.Model;

namespace text
{
    internal class Model
    {
        public string Name;
        public Triangle[] Data;

        public static string BoxToString(Box box)
        {
            return $"{box.X}_{box.Y}_{box.Z}_{box.Xs}_{box.Ys}_{box.Zs}_{box.Color}";
        }
        public Model(string name, Triangle[] model)
        {
            Name = name;
            Data = model;
        }
        public struct Box
        {
            
            public double X;
            public double Y;
            public double Z;

            public double Xs;
            public double Ys;
            public double Zs;

            public double Color;

            public Box(double x, double y, double z, double xs, double ys, double zs, int color)
            {
                X = x; Y = y; Z = z;
                Xs = xs; Ys = ys; Zs = zs;
                Color = color;
            }
        }
        public struct Triangle
        {
            public Physics.Vector3 point1;
            public Physics.Vector3 point2;
            public Physics.Vector3 point3;
            public int color;
            public bool Flag = true;

            public Triangle(Physics.Vector3 Point1, Physics.Vector3 Point2, Physics.Vector3 Point3, int Color = 0, bool flag = true)
            {
                point1 = Point1;
                point2 = Point2;
                point3 = Point3;
                color = Color;
                Flag = flag;
            }
        }

        public static Dictionary<string, Model> Models = new Dictionary<string, Model>();

        public static void Load(string file)
        {
            if (!LoadMethods.VerifyFileName(file, ".f3dm0")) { return; }
            string[] read = File.ReadAllLines(file);

            int trgs = 0;

            string modelName = null;

            List<Triangle> triangles = new List<Triangle>();

            Triangle triangleBuilder = new Triangle();

            Physics.Vector3 point1;
            Physics.Vector3 point2;
            Physics.Vector3 point3;

            for (int i = 0; i < read.Length; i++)
            {
                switch (read[i].Trim())
                {
                    case "MODEL_START":
                        modelName = read[i + 1];
                        trgs = 0;
                        i += 1;

                        triangles.Clear();
                        break;
                    case "MODEL_END":
                        if (modelName != null)
                        {
                            Console.WriteLine($"{file} >> Built model {modelName}");

                            Models.Add(modelName, new(modelName, triangles.ToArray()));
                        } else
                        {
                            string[] Gen =  (file +i).Split('/');

                            string newname = (Gen[Gen.Length - 1]).Split('.')[0] + "-" + i;

                            Console.WriteLine($"{file} >> Model name is null, Built model as {newname}");

                            Models.Add(newname, new(newname, triangles.ToArray()));
                        }

                            break;

                    case "TRIANGLE_START":
                        trgs++;
                        triangleBuilder = new Triangle();

                        point1 = new Physics.Vector3();
                        point2 = new Physics.Vector3();
                        point3 = new Physics.Vector3();
                        break;

                    case "P1":
                        point1.X = double.Parse(read[i + 1], Program.ci);
                        point1.Y = double.Parse(read[i + 2], Program.ci);
                        point1.Z = double.Parse(read[i + 3], Program.ci);

                        i += 3;

                        triangleBuilder.point1 = point1;
                        break;
                    case "P2":
                        point2.X = double.Parse(read[i + 1],Program.ci);
                        point2.Y = double.Parse(read[i + 2],Program.ci);
                        point2.Z = double.Parse(read[i + 3], Program.ci);

                        i += 3;

                        triangleBuilder.point2 = point2;
                        break;
                    case "P3":
                        point3.X = double.Parse(read[i + 1],Program.ci);
                        point3.Y = double.Parse(read[i + 2],Program.ci);
                        point3.Z = double.Parse(read[i + 3], Program.ci);

                        i += 3;

                        triangleBuilder.point3 = point3;
                        break;
                    case "COLOR":
                        triangleBuilder.color = int.Parse(read[i + 1], Program.ci);

                        i += 1;

                        break;
                    case "TRIANGLE_END":
                        triangles.Add(triangleBuilder);
                        break;
                }

            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Loaded all models in {file}");
            Console.ForegroundColor = ConsoleColor.White;

        }



    }
}
