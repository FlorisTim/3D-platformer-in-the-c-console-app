using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace text.Engine.Render
{
    internal partial class Render
    {
        public bool SetPoint(double x, double y, char pixel, double zdepth, int color)
        {
            y = 0 - y;

            x = x + width * .5;
            y = (y + height * .5) * .5;

            if (x >= 0 && x < width && y >= 0 && y < height)
            {
                
                int selectedX = (int)x;
                int selectedY = (int)y;

                double test = depth[selectedY][selectedX];

                if (zdepth <= test)
                {
                    
                    field[selectedY][selectedX] = pixel;
                    depth[selectedY][selectedX] = zdepth;
                    if (globalComplex)
                    {
                        
                        colors[selectedY][selectedX] = color;

                    }
                    return true;


                }
                return false;
            }
            return false;
        }
        public void SetLine(double x1, double y1, double x2, double y2, char pixel, int color)
        {
            double offsetx = x2 - x1;
            double offsety = y2 - y1;

            int amount = (int)Math.Max(Math.Abs(offsety), Math.Abs(offsetx));

            for (int i = 0; i < amount; i++)
            {
                x1 += offsetx / amount;
                y1 += offsety / amount;
                SetPoint(x1, y1, pixel, 0, color);
            }
        }
        public bool SetLine3D(double x1, double y1, double z1, double x2, double y2, double z2, int color)
        {
            string pixels = depthstring;

            bool output = false;

            if (z1 < 0 && z2 < 0)
            {
                return false;
            }

            x1 = Project(x1, z1);
            y1 = Project(y1, z1);

            x2 = Project(x2, z2);
            y2 = Project(y2, z2);


            double offsetx = x2 - x1;
            double offsety = y2 - y1;
            double offsetz = z2 - z1;

            int amount = (int)Math.Max(Math.Abs(offsety), Math.Abs(offsetx));
            if (amount > 800)
            {
                amount = 800;
            }

            int lengthMax = depthstring.Length;

            offsetx = offsetx / amount;
            offsety = offsety / amount;
            offsetz = offsetz / amount;

            int check = (int)(amount * 0.8);

            for (int i = 0; i < amount; i++)
            {
                x1 += offsetx;
                y1 += offsety;
                z1 += offsetz;

                double z1d = z1 * .2;

                if (z1d > 0 && z1d < lengthMax)

                {
                    output |= SetPoint(x1, y1, pixels[(int)z1d], z1, color);

                    if (i > check)
                    {
                        if (!output)
                        {
                            return output;
                        }
                    }
                }
            }
            return output;
        }
    }
}
