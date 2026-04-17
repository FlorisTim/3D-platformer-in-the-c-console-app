using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace text.ModelManagement
{
    internal class FullModel
    {
        public Model[] Models;
        public Rig Rig;
        public string Name;

        public string convertModelsToFile()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("#Version 0");
            sb.AppendLine();

            for (int i = 0; i < Models.Length; i++)
            {
                sb.AppendLine("MODEL_START");
                sb.AppendLine(Models[i].Name);
                sb.AppendLine();
                for (int j = 0; j < Models[i].Data.Length; j++)
                {
                    sb.AppendLine("TRIANGLE_START");
                    sb.AppendLine("P1");
                    sb.AppendLine(Models[i].Data[j].point1.X.ToString());
                    sb.AppendLine(Models[i].Data[j].point1.Y.ToString());
                    sb.AppendLine(Models[i].Data[j].point1.Z.ToString());
                    sb.AppendLine("P2");
                    sb.AppendLine(Models[i].Data[j].point2.X.ToString());
                    sb.AppendLine(Models[i].Data[j].point2.Y.ToString());
                    sb.AppendLine(Models[i].Data[j].point2.Z.ToString());
                    sb.AppendLine("P3");
                    sb.AppendLine(Models[i].Data[j].point3.X.ToString());
                    sb.AppendLine(Models[i].Data[j].point3.Y.ToString());
                    sb.AppendLine(Models[i].Data[j].point3.Z.ToString());
                    sb.AppendLine("COLOR");
                    sb.AppendLine(Models[i].Data[j].color.ToString());
                    sb.AppendLine("TRIANGLE_END");
                }
                sb.AppendLine();
                sb.AppendLine("MODEL_END");

            }
            
            return sb.ToString();
        }
        public FullModel(string name,Model[] models, Rig rig)
        {
            Name = name;
            Models = models;
            Rig = rig;
        }

        public static Dictionary<string, FullModel> FullModels = new Dictionary<string, FullModel>();
    }
}
