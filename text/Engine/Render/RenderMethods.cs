using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using text.ModelManagement;
using text.Multiplayer;

namespace text.Engine.Render
{
    internal partial class Render
    {
        public void RenderFModel(FullModel Model, Physics.Vector3 pos, Physics.Vector3 dir, bool bones = false, bool model = true, Animation animation = null, double time = 0, int skin = 0)
        {
            if (animation != null)
            {
                Model.Rig = ApplyAnimation(Model.Rig, animation, time);
            }
            RenderRig(Model.Rig, Model.Models, pos, dir, bones, model, skin);
        }
        public Rig ApplyAnimation(Rig rig, Animation animation, double time)
        {
            var frames = animation.Data;

            if (frames.Length == 0) return rig;

            time = time % frames.Last().Time;

            Animation.KeyFrame a = frames[0];
            Animation.KeyFrame b = frames[0];


            for (int i = 0; i < frames.Length - 1; i++)
            {
                if (frames[i].Time <= time && frames[i + 1].Time > time)
                {
                    a = frames[i];
                    b = frames[i + 1];
                    break;
                }
            }


            double span = b.Time - a.Time;
            double t = 0;
            if (span > 0)
            {
                t = (time - a.Time) / span;
            }

            Animation.Mutation[] mutationsA = a.Mutations;
            Animation.Mutation[] mutationsB = b.Mutations;

            if (mutationsA == null || mutationsB == null)
            { return rig; }

            for (int j = 0; j < mutationsA.Length; j++)
            {
                int boneIndex = mutationsA[j].Bone;

                Animation.Mutation ma = mutationsA[j];
                Animation.Mutation mb = mutationsB[Math.Clamp(j,0,mutationsB.Length-1)];

                Rig.Bone bone = rig.Data[boneIndex];

                bone.Pos = Lerp(ma.Position, mb.Position, t);
                bone.Dir = Lerp(ma.Direction, mb.Direction, t);

                rig.Data[boneIndex] = bone;
            }

            return rig;
        }
        public static Physics.Vector3 Lerp(Physics.Vector3 a, Physics.Vector3 b, double t)
        {
            return new Physics.Vector3(
                a.X + (b.X - a.X) * t,
                a.Y + (b.Y - a.Y) * t,
                a.Z + (b.Z - a.Z) * t
            );
        }
        public void RenderRig(Rig rig, Model[] models, Physics.Vector3 Pos, Physics.Vector3 Dir, bool sbones = false, bool model = true, int skin = 0)
        {
            Rig.Bone[] bones = rig.Data;

            Physics.Vector3[] wPos = new Physics.Vector3[bones.Length];
            Physics.Vector3[] wDir = new Physics.Vector3[bones.Length];

            for (int i = 0; i < bones.Length && i < models.Length; i++)
            {
                Physics.Vector3 dir = new();
                Physics.Vector3 localDir = Physics.AddVector3(bones[i].DirOff, bones[i].Dir);

                if (bones[i].Parent == -1)
                {
                    Physics.Vector3 localPos = Physics.AddVector3(bones[i].Pos, bones[i].PosOff);
                    wPos[i] = Physics.AddVector3(Pos, localPos);
                    wDir[i] = Physics.AddVector3(localDir, Dir);
                    dir = wDir[i];
                }
                else
                {
                    int parent = bones[i].Parent;

                    Physics.Vector3 localPos = Physics.RotateVector3(Physics.AddVector3(bones[i].Pos, bones[i].PosOff), wDir[parent]);

                    wDir[i] = Physics.AddVector3(wDir[parent], localDir);

                    wPos[i] = Physics.AddVector3(wPos[parent], localPos);

                    dir = wDir[i];
                }
                

                if (sbones)
                {
                    DrawRectangleCamApplied(wPos[i].X, wPos[i].Y, wPos[i].Z, 1, 1, 1, (bones[i].Parent + 3) * 12);
                }

                if (model)
                {
                    if (models[i].Data != null)
                    {
                        RenderModel(models[i], wPos[i], new(.5, .5, .5), wDir[i], skin);
                    }
                }

            }
        }
        public void RenderModel(Model model, Physics.Vector3 pos, Physics.Vector3 size, Physics.Vector3 dir, int colorOffset = 0)
        {

            Model.Triangle[] triangles = model.Data;

            for (int i = 0; i < triangles.Length; i++)
            {
                Physics.Vector3 Point1 = triangles[i].point1;
                Physics.Vector3 Point2 = triangles[i].point2;
                Physics.Vector3 Point3 = triangles[i].point3;

                if (!dir.Equals(new Physics.Vector3(0, 0, 0)))
                {
                    Point1 = Physics.RotateVector3(Point1, dir);
                    Point2 = Physics.RotateVector3(Point2, dir);
                    Point3 = Physics.RotateVector3(Point3, dir);
                }

                double sizex = size.X;
                double sizey = size.Y;
                double sizez = size.Z;

                double xoff = pos.X;
                double yoff = pos.Y;
                double zoff = pos.Z;

                double x1 = Point1.X * sizex + xoff;
                double y1 = Point1.Y * sizey + yoff;
                double z1 = Point1.Z * sizez + zoff;

                double x2 = Point2.X * sizex + xoff;
                double y2 = Point2.Y * sizey + yoff;
                double z2 = Point2.Z * sizez + zoff;

                double x3 = Point3.X * sizex + xoff;
                double y3 = Point3.Y * sizey + yoff;
                double z3 = Point3.Z * sizez + zoff;


                DrawTriangleCamApplied(x1, y1, z1, x2, y2, z2, x3, y3, z3, depthstring, true, triangles[i].color + colorOffset);
            }
        }

        public static List<Model.Triangle> GrabModel(Model model, Physics.Vector3 pos, Physics.Vector3 size, Physics.Vector3 dir, int colorOffset = 0)
        {

            Model.Triangle[] triangles = model.Data;
            List<Model.Triangle> newtrigs = new List<Model.Triangle>();

            for (int i = 0; i < triangles.Length; i++)
            {
                Physics.Vector3 Point1 = triangles[i].point1;
                Physics.Vector3 Point2 = triangles[i].point2;
                Physics.Vector3 Point3 = triangles[i].point3;

                if (!dir.Equals(new Physics.Vector3(0, 0, 0)))
                {
                    Point1 = Physics.RotateVector3(Point1, dir);
                    Point2 = Physics.RotateVector3(Point2, dir);
                    Point3 = Physics.RotateVector3(Point3, dir);
                }

                double sizex = size.X;
                double sizey = size.Y;
                double sizez = size.Z;

                double xoff = pos.X;
                double yoff = pos.Y;
                double zoff = pos.Z;

                double x1 = Point1.X * sizex + xoff;
                double y1 = Point1.Y * sizey + yoff;
                double z1 = Point1.Z * sizez + zoff;

                double x2 = Point2.X * sizex + xoff;
                double y2 = Point2.Y * sizey + yoff;
                double z2 = Point2.Z * sizez + zoff;

                double x3 = Point3.X * sizex + xoff;
                double y3 = Point3.Y * sizey + yoff;
                double z3 = Point3.Z * sizez + zoff;


                newtrigs.Add(new(new(x1, y1, z1), new(x2, y2, z2), new(x3, y3, z3), triangles[i].color + colorOffset));
            }
            return newtrigs;
        }
        public static List<Model.Triangle> RenderText(string text, Physics.Vector3 pos, Physics.Vector3 size, int color = 0)
        {
            List<Model.Triangle> newtrigs = new List<Model.Triangle>();

            Model[] alphabet = [
                Model.Models["Letter_A"],
                Model.Models["Letter_B"],
                Model.Models["Letter_C"],
                Model.Models["Letter_D"],
                Model.Models["Letter_E"],
                Model.Models["Letter_F"],
                Model.Models["Letter_G"],
                Model.Models["Letter_H"],
                Model.Models["Letter_I"],
                Model.Models["Letter_J"],
                Model.Models["Letter_K"],
                Model.Models["Letter_L"],
                Model.Models["Letter_M"],
                Model.Models["Letter_N"],
                Model.Models["Letter_O"],
                Model.Models["Letter_P"],
                Model.Models["Letter_Q"],
                Model.Models["Letter_R"],
                Model.Models["Letter_S"],
                Model.Models["Letter_T"],
                Model.Models["Letter_U"],
                Model.Models["Letter_V"],
                Model.Models["Letter_W"],
                Model.Models["Letter_X"],
                Model.Models["Letter_Y"],
                Model.Models["Letter_Z"]
            ];
            char[] symbols = [
    'A',
    'B',
    'C',
    'D',
    'E',
    'F',
    'G',
    'H',
    'I',
    'J',
    'K',
    'L',
    'M',
    'N',
    'O',
    'P',
    'Q',
    'R',
    'S',
    'T',
    'U',
    'V',
    'W',
    'X',
    'Y',
    'Z'
];

            double x = pos.X;
            double y = pos.Y;
            double z = pos.Z;

            double sx = size.X;
            double sy = size.Y;
            double sz = size.Z;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];

                if (symbols.Contains(c))
                {
                    Model current = alphabet[Array.IndexOf(symbols, c)];
                    newtrigs.AddRange(GrabModel(current, new(x + i * 15, y, z), new(sx, sy, sz), new(0, 0, 0), i + color));
                    
                }
            }
            return newtrigs;
        }
        public void RenderPlatform(double x, double y, double z, double size, int square, int color)
        {
            if (z - camZ > 200) { return; }

            double half = size * square / 2;

            x -= half;
            z -= half;
            for (double i = 0; i < square * square; i++)
            {
                double xof = i % square * size;
                double zof = Math.Floor(i / square) * size;


                DrawRectangleCamApplied(x + xof, y, z + zof, size, size, size, color + (int)(i % 3));

            }

        }
        public void DrawTriangleArray()
        {
            skipped = 0;

            for (int i = 0; i < GameManagement.gameTriangles.Count; i++)
            {
                Model.Triangle tri = GameManagement.gameTriangles[i];

                bool visible = false;


                visible = DrawTriCamVector3(
                tri.point1,
                tri.point2,
                tri.point3,
                globalComplex,
                tri.color
            );

                tri.Flag = visible;

                GameManagement.gameTriangles[i] = tri;
            }
        }
        
        public void DrawRectangleCamApplied(double x, double y, double z, double xs, double ys, double zs, int color)
        {
            double hxs = xs / 2;
            double hys = ys / 2;
            double hzs = zs / 2;

            double xT = x + hxs;
            double yT = y + hys;
            double zT = z + hzs;

            double xF = x - hxs;
            double yF = y - hys;
            double zF = z - hzs;

            Physics.Vector3 FFF = new(xF, yF, zF);
            Physics.Vector3 FFT = new(xF, yF, zT);
            Physics.Vector3 FTF = new(xF, yT, zF);
            Physics.Vector3 FTT = new(xF, yT, zT);

            Physics.Vector3 TFF = new(xT, yF, zF);
            Physics.Vector3 TFT = new(xT, yF, zT);
            Physics.Vector3 TTF = new(xT, yT, zF);
            Physics.Vector3 TTT = new(xT, yT, zT);

            DrawTriCamVector3(FFT, TFT, TTT, true, color);
            DrawTriCamVector3(FFT, TTT, FTT, true, color);

            DrawTriCamVector3(TFF, FFF, FTF, true, color);
            DrawTriCamVector3(TFF, FTF, TTF, true, color);

            DrawTriCamVector3(FFF, FFT, FTT, true, color);
            DrawTriCamVector3(FFF, FTT, FTF, true, color);

            DrawTriCamVector3(TFT, TFF, TTF, true, color);
            DrawTriCamVector3(TFT, TTF, TTT, true, color);
            
            DrawTriCamVector3(FTT, TTT, TTF, true, color);
            DrawTriCamVector3(FTT, TTF, FTF, true, color);

            DrawTriCamVector3(FFF, TFF, TFT, true, color);
            DrawTriCamVector3(FFF, TFT, FFT, true, color);
        }
        public Model.Triangle RotateTriangle(Model.Triangle tri, Physics.Vector3 sin, Physics.Vector3 cos)
        {
            Physics.Vector2 translation;

            double x1 = tri.point1.X;
            double y1 = tri.point1.Y;
            double z1 = tri.point1.Z;

            double x2 = tri.point2.X;
            double y2 = tri.point2.Y;
            double z2 = tri.point2.Z;

            double x3 = tri.point3.X;
            double y3 = tri.point3.Y;
            double z3 = tri.point3.Z;

            // Y rotation
            translation = RotatePlane(x1, z1, sin.Y, cos.Y);
            x1 = translation.X;
            z1 = translation.Y;

            translation = RotatePlane(x2, z2, sin.Y, cos.Y);
            x2 = translation.X;
            z2 = translation.Y;

            translation = RotatePlane(x3, z3, sin.Y, cos.Y);
            x3 = translation.X;
            z3 = translation.Y;

            // X rotation
            translation = RotatePlane(y1, z1, sin.X, cos.X);
            y1 = translation.X;
            z1 = translation.Y;

            translation = RotatePlane(y2, z2, sin.X, cos.X);
            y2 = translation.X;
            z2 = translation.Y;

            translation = RotatePlane(y3, z3, sin.X, cos.X);
            y3 = translation.X;
            z3 = translation.Y;

            //Z rotation

            translation = RotatePlane(x1, y1, sin.Z, cos.Z);
            x1 = translation.X;
            y1 = translation.Y;

            translation = RotatePlane(x2, y2, sin.Z, cos.Z);
            x2 = translation.X;
            y2 = translation.Y;

            translation = RotatePlane(x3, y3, sin.Z, cos.Z);
            x3 = translation.X;
            y3 = translation.Y;

            return new Model.Triangle(new(x1, y1, z1), new(x2, y2, z2), new(x3, y3, z3));

        }

        public Physics.Vector3 dirToOff(Physics.Vector3 pos)
        {
            Physics.Vector2 translation;

            double x = pos.X;
            double y = pos.Y;
            double z = pos.Z;

            translation = RotatePlane(x, z, sinY, cosY);
            x = translation.X;
            z = translation.Y;


            translation = RotatePlane(y, z, sinX, cosX);
            y = translation.X;
            z = translation.Y;


            translation = RotatePlane(x, y, sinZ, cosZ);
            x = translation.X;
            y = translation.Y;

            return new(x,y,z);

        }
        public bool DrawTriangleCamApplied(
            double x1, double y1, double z1,
            double x2, double y2, double z2,
            double x3, double y3, double z3,
            string pixels, bool complex, int color)
        {
            int maxDist = 500;

            if (Math.Abs(z3 - camZ) > maxDist ||
                Math.Abs(y3 - camY) > maxDist ||
                Math.Abs(x3 - camX) > maxDist)
            { return false; }

            //offsets

            //x offset
            x1 -= camX;
            x2 -= camX;
            x3 -= camX;

            //y offset
            y1 -= camY;
            y2 -= camY;
            y3 -= camY;

            //z offset
            z1 -= camZ;
            z2 -= camZ;
            z3 -= camZ;

            //rotations
            Physics.Vector2 translation;


            // Y rotation
            translation = RotatePlane(x1, z1, sinY, cosY);
            x1 = translation.X;
            z1 = translation.Y;

            translation = RotatePlane(x2, z2, sinY, cosY);
            x2 = translation.X;
            z2 = translation.Y;

            translation = RotatePlane(x3, z3, sinY, cosY);
            x3 = translation.X;
            z3 = translation.Y;

            // X rotation
            translation = RotatePlane(y1, z1, sinX, cosX);
            y1 = translation.X;
            z1 = translation.Y;

            translation = RotatePlane(y2, z2, sinX, cosX);
            y2 = translation.X;
            z2 = translation.Y;

            translation = RotatePlane(y3, z3, sinX, cosX);
            y3 = translation.X;
            z3 = translation.Y;

            //Z rotation

            translation = RotatePlane(x1, y1, sinZ, cosZ);
            x1 = translation.X;
            y1 = translation.Y;

            translation = RotatePlane(x2, y2, sinZ, cosZ);
            x2 = translation.X;
            y2 = translation.Y;

            translation = RotatePlane(x3, y3, sinZ, cosZ);
            x3 = translation.X;
            y3 = translation.Y;


            if (complex)
            {
                DrawTriangle(
                    x1, y1, z1,
                    x2, y2, z2,
                    x3, y3, z3,
                    pixels, color);
            }

            bool test = false;

            test |= SetLine3D(x1, y1, z1, x2, y2, z2, color);

            test |= SetLine3D(x3, y3, z3, x2, y2, z2, color);

            test |= SetLine3D(x1, y1, z1, x3, y3, z3, color);

            return test;

        }
        public bool DrawTriangle(
            double x1, double y1, double z1,
            double x2, double y2, double z2,
            double x3, double y3, double z3,
            string pixels, int color)
        {
            double far = 300;
            double fart = 175 * (z1 * 0.02);
            


            if ((z1 > far || x1 > fart || x1 < -fart || y1 > fart || y1 < -fart) && color > 0) { return false; }
            //sort values
            if (y1 > y2)
            {
                (x1, x2) = (x2, x1);
                (y1, y2) = (y2, y1);
                (z1, z2) = (z2, z1);
            }

            if (y1 > y3)
            {
                (x1, x3) = (x3, x1);
                (y1, y3) = (y3, y1);
                (z1, z3) = (z3, z1);
            }

            if (y2 > y3)
            {
                (x2, x3) = (x3, x2);
                (y2, y3) = (y3, y2);
                (z2, z3) = (z3, z2);
            }

            bool output = false;

            double dx1 = x2 - x1;
            double dy1 = y2 - y1;
            double dz1 = z2 - z1;

            double dx2 = x3 - x1;
            double dy2 = y3 - y1;
            double dz2 = z3 - z1;



            int mult = 1;


            if (z3 < 5)
            {
                mult = 6;
            }
            else 
            if(z3 < 20)
            {
                mult = 10;
            }else
            if (z3 < 40)
            {
                mult = 20;
            } else
            if (z3 < 100)
            {
                mult = 3;
            }

            if (mult > maxLines)
            {
                mult = maxLines;
            }

            int steps = (int)Math.Max(
                Math.Abs(dx1),
                Math.Max(Math.Abs(dy1), Math.Abs(dz1))
            ) * mult;

            steps = Math.Clamp(steps, 0, 2000);

            for (int i = 0; i <= steps; i++)
            {
                double t = (double)i / steps;

                double xa = x1 + dx1 * t;
                double ya = y1 + dy1 * t;
                double za = z1 + dz1 * t;

                double xb = x1 + dx2 * t;
                double yb = y1 + dy2 * t;
                double zb = z1 + dz2 * t;

                output |= SetLine3D(xa, ya, za, xb, yb, zb, color);

            }
            return output;

        }
        public bool DrawTriCamVector3(Physics.Vector3 a, Physics.Vector3 b, Physics.Vector3 c, bool complex, int color)
        {
            return DrawTriangleCamApplied(
                a.X, a.Y, a.Z,
                b.X, b.Y, b.Z,
                c.X, c.Y, c.Z,
                depthstring,
                complex,
                color
            );
        }
    }
}
