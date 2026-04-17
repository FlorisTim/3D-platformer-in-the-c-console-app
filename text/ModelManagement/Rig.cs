using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static text.Model;

namespace text.ModelManagement
{

    internal class Rig
    {
        public Bone[] Data;
        public string Name;

        public string convertToFile()
        {
            StringBuilder file = new StringBuilder();

            file.AppendLine("#Version 0");
            file.AppendLine();
            file.AppendLine("RIG_START");
            file.AppendLine(Name);
            file.AppendLine();

            for (int i = 0; i < Data.Length; i++)
            {
                Bone bone = Data[i];

                file.AppendLine("BONE_START");
                file.AppendLine("NAME");
                file.AppendLine(bone.Name);
                file.AppendLine("PARENT");
                file.AppendLine($"{bone.Parent}");
                file.AppendLine("pos");
                file.AppendLine($"{bone.Pos.X}, {bone.Pos.Y}, {bone.Pos.Z}");
                file.AppendLine("dir");
                file.AppendLine($"{bone.Dir.X}, {bone.Dir.Y}, {bone.Dir.Z}");
                file.AppendLine("posoff");
                file.AppendLine($"{bone.PosOff.X}, {bone.PosOff.Y}, {bone.PosOff.Z}");
                file.AppendLine("diroff");
                file.AppendLine($"{bone.DirOff.X}, {bone.DirOff.Y}, {bone.DirOff.Z}");
                file.AppendLine("BONE_END");
                file.AppendLine();

            }

            file.AppendLine();
            file.AppendLine("RIG_END");

            return file.ToString();
        }

        public Rig(string name, Bone[] data)
        {
            Data = data;
            Name = name;
        }
        public struct Bone(int parent,string name, Physics.Vector3 xyzOff, Physics.Vector3 dirOff, Physics.Vector3 xyz, Physics.Vector3 dir)
        {
            public string Name = name;
            public int Parent = parent;
            public Physics.Vector3 Pos = xyz;
            public Physics.Vector3 Dir = dir;
            public Physics.Vector3 PosOff = xyzOff;
            public Physics.Vector3 DirOff = dirOff;
        }

        public static Dictionary<string, Rig> Rigs = new Dictionary<string, Rig>();

        public static void Load(string file)
        {
            if (!LoadMethods.VerifyFileName(file, ".frig0")) { return; }
            string[] read = File.ReadAllLines(file);

            List<Bone> bones = new List<Bone>();
            string rigName = "";

            Bone boneBuilder = new Bone();

            for (int i = 0; i < read.Length; i++)
            {

                string nexttrim;
                if (i == read.Length-1)
                {
                    nexttrim = read[i].Trim();
                } else
                {
                    nexttrim = read[i + 1].Trim();
                }

                switch (read[i].Trim())
                    {
                        case "RIG_START":
                            rigName = read[i + 1];
                            i += 1;
                            break;
                        case "RIG_END":
                            Console.WriteLine($"{file} >> Built rig {rigName}");
                            Rigs.Add(rigName, new(rigName, bones.ToArray()));
                            bones = new List<Bone>();
                            break;

                        case "BONE_START":
                            boneBuilder = new Bone();
                            break;
                        case "NAME":
                            boneBuilder.Name = nexttrim;
                            i += 1;
                            break;
                        case "PARENT":
                            boneBuilder.Parent = int.Parse(nexttrim, Program.ci);
                            i += 1;
                            break;
                        case "pos":
                            boneBuilder.Pos = Physics.ParseVector3(nexttrim);
                            i += 1;
                            break;
                        case "dir":
                            boneBuilder.Dir = Physics.ParseVector3(nexttrim);
                            i += 1;
                            break;
                        case "posoff":
                            boneBuilder.PosOff = Physics.ParseVector3(nexttrim);
                            i += 1;
                            break;
                        case "diroff":
                            boneBuilder.DirOff = Physics.ParseVector3(nexttrim);
                            i += 1;
                            break;
                        case "BONE_END":
                            bones.Add(boneBuilder);
                            break;
                    }

            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Loaded all rigs in {file}");
            Console.ForegroundColor = ConsoleColor.White;

        }
    }
}
