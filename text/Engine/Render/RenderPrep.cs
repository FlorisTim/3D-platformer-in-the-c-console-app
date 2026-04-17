using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace text.Engine.Render
{
    internal partial class Render
    {
        public double FOV = 100;


        public double camX = 0;
        public double camY = 0;
        public double camZ = 0;
        public double camDirX = 0;
        public double camDirY = 0;
        public double camDirZ = 0;

        double sinY;
        double cosY;
        double sinX;
        double cosX;
        double sinZ;
        double cosZ;

        public int width;
        public int height;

        public bool globalComplex = true;

        public string depthstring = "███████▓▓▓▓▓▓▒▒▒▒▒░░░░░░#::::...  ";

        char[][] field;
        double[][] depth;
        int[][] colors;

        public int maxLines = 20;

        int skipped;

        public Model.Triangle[] triangleArray;

        int triangleArraySize;

        string Color(int color)
        {
            return "\u001b[38;5;" + color % 256 + "m";
        }


        double Project(double v, double z)
        {
            if (z < 4) { z = 4; }
            return v / z * FOV;
        }

        public static Physics.Vector2 RotatePlane(double x, double y, double sin, double cos)
        {
            Physics.Vector2 output;

            output.X = x * cos - y * sin;
            output.Y = x * sin + y * cos;

            return output;
        }

    }
}
