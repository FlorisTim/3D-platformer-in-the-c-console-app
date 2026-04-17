using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Numerics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Xml;
using text.ModelManagement;
using static System.Net.Mime.MediaTypeNames;
using static text.Engine.Camera;

namespace text.Engine.Render
{
    internal partial class Render
    {

        public Camera.Pixel GetPixel(int x, int y, Camera.Screen Field)
        {
            return Field.screen[y][x];
        }
        public void SetField(Camera.Screen Field)
        {
            for (int y = 0; y < Field.height / 2; y++)
            {
                
                for (int x = 0; x < Field.width; x++)
                {
                    colors[y][x] = Field.screen[y][x].Color;
                    field[y][x] = Field.screen[y][x].Symbol;
                    depth[y][x] = Field.screen[y][x].Zdepth;
                }
        
            }
        }

        public Screen ReturnField()
        {
            int color = 231;

            Screen screen = new Screen();
            screen.setSize(width, height);

            for (int y = 0; y < screen.height / 2; y++)
            {
                for (int x = 0; x < screen.width; x++)
                {
                    
                    screen.screen[y][x].Color = colors[y][x];
                    screen.screen[y][x].Symbol = field[y][x];
                    screen.screen[y][x].Zdepth = depth[y][x];
                }
            }

            return screen;
        }
        public void RenderField()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Clear();

            int color = 231;


            for (int y = 0; y < field.Length / 2; y++)
            {
                int fieldylength = field[y].Length;
                for (int x = 0; x < fieldylength; x++)
                {
                    
                    if (colors[y][x] < 0)
                    {
                        if (Camera.Cameras.ContainsKey(colors[y][x]))
                        {
                            Camera.Pixel pixel = GetPixel(x, y, Camera.Cameras[colors[y][x]].CameraScreen);

                            colors[y][x] = pixel.Color;
                            field[y][x] = pixel.Symbol;
                            depth[y][x] = pixel.Zdepth;
                        } else
                        {
                            switch (colors[y][x])
                            {
                                case -10:
                                    stringBuilder.Append(Color((int)depth[y][x]));
                                    break;
                            }
                        }
                    }
                    if (colors[y][x] != color && field[y][x] != ' ')
                    {
                        color = colors[y][x];
                        stringBuilder.Append(Color(colors[y][x] + 1));
                        stringBuilder.Append(field[y][x]);
                        stringBuilder.Append(Color(colors[y][x]));
                    }
                    else
                    {
                        stringBuilder.Append(field[y][x]);
                    }  
                }
                stringBuilder.Append('\n');
            }

            Console.WriteLine(stringBuilder);
            Console.WriteLine(skipped);
        }

        public void CreateField(int x, int y)
        {
            width = x;
            height = y;

            field = new char[height][];
            depth = new double[height][];
            colors = new int[height][];

            for (int i = 0; i < field.Length; i++)
            {
                field[i] = new char[width];
                depth[i] = new double[width];
                colors[i] = new int[width];

            }

        }
        public void FillField(char pixel, bool funkyscene = false, double t = 0)
        {
            sinY = Math.Sin(camDirY);
            cosY = Math.Cos(camDirY);
            sinX = Math.Sin(camDirX);
            cosX = Math.Cos(camDirX);
            sinZ = Math.Sin(camDirZ);
            cosZ = Math.Cos(camDirZ);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    field[y][x] = pixel;

                    //int limit

                    depth[y][x] = double.MaxValue;


                    colors[y][x] = 231;

                }
            }
        }


        
       
   



        }
    }

