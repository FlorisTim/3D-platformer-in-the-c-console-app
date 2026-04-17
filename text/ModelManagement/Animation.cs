using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static text.Model;

namespace text.ModelManagement
{

    
    internal class Animation
    {


        public KeyFrame[] Data;
        public string Name;

        public static Dictionary<string, Animation> Animations = new Dictionary<string, Animation>();

        public Animation(string name, KeyFrame[] data)
        {
            Data = data;
            Name = name;
        }
        public struct KeyFrame(double time,int tween, Mutation[] mutations)
        {
            public int Tween = tween;
            public double Time = time;
            public Mutation[] Mutations = mutations;
        }
        public struct  Mutation(int bone, Physics.Vector3 pos, Physics.Vector3 dir)
        {
            public int Bone = bone;
            public Physics.Vector3 Position = pos;
            public Physics.Vector3 Direction = dir;
        }
        

        public static void Load(string file, string addition = "")
        {
            if (!LoadMethods.VerifyFileName(file,".fani0")) { return; }
            string[] read = File.ReadAllLines(file);

            List<KeyFrame> currentFrames = new List<KeyFrame>();
            List<Mutation> currentMutations = new List<Mutation>();

            Mutation currentMutation = new(0, new(0, 0, 0), new(0, 0, 0));

            double time = 0;
            int tween = 0;
            string name = "";



            for (int i = 0; i < read.Length; i++)
            {
                switch (read[i].Trim())
                {
                    case "ANIMATION_START":
                        currentFrames.Clear();
                        i++;
                        name = read[i].Trim();
                        break;
                    case "ANIMATION_END":
                        Animations.Add(addition+name, new(name, currentFrames.ToArray()));
                        Console.WriteLine($"{file} >> Built animation {name}");

                        break;
                    case "KEYFRAME_START":
                        currentMutations.Clear();

                        break;
                    case "KEYFRAME_END":
                        currentFrames.Add(new(time,tween,currentMutations.ToArray()));

                        break;
                    case "interpolation":
                        i++;
                        tween = int.Parse(read[i].Trim(),Program.ci);

                        break;
                    case "time":
                        i++;
                        time = double.Parse(read[i].Trim(), Program.ci);
                        break;
                    case "MUTATION_START":
                        currentMutation = new(0, new(0, 0, 0), new(0, 0, 0));
                        break;
                    case "MUTATION_END":
                        currentMutations.Add(currentMutation);
                        break;
                    case "bone":
                        i++;
                        currentMutation.Bone = int.Parse(read[i].Trim(), Program.ci);
                        break;
                    case "xp":
                        i++;
                        currentMutation.Position.X = double.Parse(read[i].Trim(), Program.ci);
                        break;
                    case "yp":
                        i++;
                        currentMutation.Position.Y = double.Parse(read[i].Trim(), Program.ci);
                        break;
                    case "zp":
                        i++;
                        currentMutation.Position.Z = double.Parse(read[i].Trim(), Program.ci);
                        break;
                    case "xd":
                        i++;
                        currentMutation.Direction.X = double.Parse(read[i].Trim(), Program.ci)* 0.0174533;
                        break;
                    case "yd":
                        i++;
                        currentMutation.Direction.Y = double.Parse(read[i].Trim(), Program.ci) * 0.0174533;
                        break;
                    case "zd":
                        i++;
                        currentMutation.Direction.Z = double.Parse(read[i].Trim(), Program.ci) * 0.0174533;
                        break;
                }

            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Loaded all animations in {file}");
            Console.ForegroundColor = ConsoleColor.White;

        }
    }
}
