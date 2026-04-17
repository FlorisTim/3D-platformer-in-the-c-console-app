using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using text.Engine.Render;
using static text.Model;

namespace text.ModelManagement
{
    internal class RMALoader
    {
        
        public static void Load(string file)
        {
            Render rnd = new Render();

            if (!LoadMethods.VerifyFileName(file, ".fman0")) { return; }

            string[] read = File.ReadAllLines(file);

            int mode = 0;

            FullModel fullModel = new FullModel("", [], new("", []));


            for (int i = 0; i < read.Length; i++)
            {
                string current = read[i].Trim();
                if (current != "")
                {
                    switch (current)
                    {
                        case "MODEL":
                            mode = 0;
                            break;
                        case "RIG":
                            mode = 1;
                            break;
                        case "ANIMATION":
                            mode = 2;
                            break;
                        case "FULLMODEL":
                            mode = 5;
                            break;

                    }
                    if (current[0] == '+')
                    {
                        current = current.Substring(1);
                        switch (mode)
                        {
                            case 0:
                                Model.Load(current);
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine($"{file} >> Loaded {current}");
                                break;
                            case 1:
                                Rig.Load(current);
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine($"{file} >> Loaded {current}");
                                break;
                            case 2:
                                Animation.Load(current);
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine($"{file} >> Loaded {current}");
                                break;


                        }
                    }
                    if (mode == 5)
                    {
                        switch (current[0])
                        {
                            case 'c':
                                fullModel = new FullModel(current.Substring(1), [], new("", []));
                                break;
                            case 'm':
                                string[] strings = current.Substring(1).Trim().Split(',');
                                Model[] models = new Model[strings.Length];

                                for (int j = 0; j < strings.Length; j++)
                                {
                                    
                                        models[j] = Model.Models[strings[j].Trim()];
                                    
                                }

                                fullModel.Models = models;

                                
                                break;
                            case 'r':
                                if (Rig.Rigs.ContainsKey(current.Substring(1).Trim()))
                                {
                                    fullModel.Rig = Rig.Rigs[current.Substring(1).Trim()];
                                } else
                                {
                                    Console.WriteLine($"Rig {current.Substring(1).Trim()} does not exist");
                                }
                                    break;
                            case 'a':
                                FullModel.FullModels.Add(fullModel.Name, fullModel);
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine($"{file} >> Built Fmodel {fullModel.Name}");


                                rnd.CreateField(50, 50);
                                rnd.FillField(' ');
                                rnd.RenderFModel(fullModel, new(0, 0, 50), new(0, 0, 0));
                                rnd.RenderField();

                                break;


                        }
                    }
                }

            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Loaded all assets from {file}");
            Console.ForegroundColor = ConsoleColor.White;

        }
    }
}
