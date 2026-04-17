using online;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using text.Assets.Entities;

namespace text.Multiplayer
{
    internal partial class GameManagement
    {
        public static void ClearTriangleArray()
        {
            gameTriangles.Clear();
        }
        public static void ClearHitboxArray()
        {
            gameHitboxes.Clear();
        }
        public static void ClearEntityArray()
        {
            gameEntities.Clear();
        }

        public static void AssignTriangleToArray(Physics.Vector3 pos1, Physics.Vector3 pos2, Physics.Vector3 pos3, int color, bool flag, bool informHost = false)
        {
            gameTriangles.Add(new(pos1, pos2, pos3, color, flag));

            if (informHost)
            {
                Client.Send($"{Client.Id}:AssignTriangle:{pos1.X},{pos1.Y},{pos1.Z},{pos2.X},{pos2.Y},{pos2.Z},{pos3.X},{pos3.Y},{pos3.Z},{color},{flag}");
            }
        }
        public static void AssignPlaneToArray(Physics.Plane plane, int color)
        {
            AssignTriangleToArray(plane.A, plane.B, plane.C, color, true);
            AssignTriangleToArray(plane.A, plane.C, plane.D, color, true);
        }
        public static void AssignRectangleToArray(double x, double y, double z, double xs, double ys, double zs, int color, bool informHost = false)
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


            AssignPlaneToArray(new(new(xF, yF, zT), new(xT, yF, zT), new(xT, yT, zT), new(xF, yT, zT)), color);
            AssignPlaneToArray(new(new(xT, yF, zF), new(xF, yF, zF), new(xF, yT, zF), new(xT, yT, zF)), color);
            AssignPlaneToArray(new(new(xF, yF, zF), new(xF, yF, zT), new(xF, yT, zT), new(xF, yT, zF)), color);
            AssignPlaneToArray(new(new(xT, yF, zT), new(xT, yF, zF), new(xT, yT, zF), new(xT, yT, zT)), color);
            AssignPlaneToArray(new(new(xF, yT, zT), new(xT, yT, zT), new(xT, yT, zF), new(xF, yT, zF)), color);
            AssignPlaneToArray(new(new(xF, yF, zF), new(xT, yF, zF), new(xT, yF, zT), new(xF, yF, zT)), color);

            if (informHost)
            {
                Client.Send($"{Client.Id}:AssignRectangle:{x},{y},{z},{xs},{ys},{zs},{color}");
            }
        }

        public static void SetHitboxPos(int id, Physics.Vector3 pos, bool moveEntities, bool informHost = false)
        {

            for (int i = 0; i < gameHitboxes.Count; i++)
            {
                if (gameHitboxes[i].Color == id)
                {
                    double currentx = gameHitboxes[i].X;
                    double currenty = gameHitboxes[i].Y;
                    double currentz = gameHitboxes[i].Z;

                    if (moveEntities)
                    {
                        double padding = 2;

                        double currenthx = gameHitboxes[i].Xs + padding;
                        double currenthy = gameHitboxes[i].Ys + padding;
                        double currenthz = gameHitboxes[i].Zs + padding;

                        for (int j = 0; j < gameEntities.Count; j++)
                        {
                            Entities currentEnt = gameEntities[j];

                            if (currentEnt.collisions && currentEnt.anyphysics)
                            {

                                double entX = currentEnt.X;
                                double entY = currentEnt.Y;
                                double entZ = currentEnt.Z;

                                double entHX = currentEnt.HitboxX + padding;
                                double entHY = currentEnt.HitboxY + padding;
                                double entHZ = currentEnt.HitboxZ + padding;

                                if (Physics.AABBCollision(
                                    new(currentx, currenty, currentz),
                                    new(currenthx, currenthy, currenthz),
                                    new(entX, entY, entZ),
                                    new(entHX, entHY, entHZ)))
                                {
                                    gameEntities[j].X -= currentx - pos.X;
                                    gameEntities[j].Y -= currenty - pos.Y;
                                    gameEntities[j].Z -= currentz - pos.Z;
                                }
                            }
                        }
                    }

                    Model.Box current = gameHitboxes[i];

                    current.X = pos.X;
                    current.Y = pos.Y;
                    current.Z = pos.Z;

                    gameHitboxes[i] = current;
                }
            }
            if (informHost)
            {
                Client.Send($"{Client.Id}:SetHitboxPos:{id},{pos.X},{pos.Y},{pos.Z},{moveEntities}");
            }
        }
        public static void SetHitboxSize(int id, Physics.Vector3 pos, bool moveEntities, bool informHost = false)
        {
            for (int i = 0; i < gameHitboxes.Count; i++)
            {
                if (gameHitboxes[i].Color == id)
                {

                    double currenthx = gameHitboxes[i].Xs;
                    double currenthy = gameHitboxes[i].Ys;
                    double currenthz = gameHitboxes[i].Zs;

                    Model.Box current = gameHitboxes[i];

                    current.Xs = pos.X;
                    current.Ys = pos.Y;
                    current.Zs = pos.Z;

                    gameHitboxes[i] = current;
                }
            }

            if (informHost)
            {
                Client.Send($"{Client.Id}:SetHitboxSize:{id},{pos.X},{pos.Y},{pos.Z},{moveEntities}");
            }
        }

        public static void AssignHitboxToArray(double x, double y, double z, double xs, double ys, double zs, int id, bool informHost = false)
        {
            gameHitboxes.Add(new(x, y, z, xs, ys, zs, id));

            if (informHost)
            {
                Client.Send($"{Client.Id}:AssignHitbox:{x},{y},{z},{xs},{ys},{zs},{id}");
            }
        }
    }
}
