using online;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using text.Engine;
using text.Engine.Render;
using text.ModelManagement;
using text.Multiplayer;

namespace text.Assets.Entities
{
    internal partial class Entities
    {
        Render render;
        Physics physics;
        FullModel fullModel;

        public static int globalTime = 0;
        public static int portalQuality = 1;

        //name used to decide behaviour of enitity, like player will make it controllable and stuff
        public string Name;

        //makes a hitbox
        public double HitboxX;
        public double HitboxY;
        public double HitboxZ;

        //x y and z position and dirs
        public double X;
        public double Y;
        public double Z;

        public double dirX;
        public double dirY;
        public double dirZ;

        //x y and z velocities
        public double Xvel;
        public double Yvel;
        public double Zvel;
        double lastYvel;

        public double dirXvel;
        public double dirYvel;
        public double dirZvel;

        public int lastPortalDestination = 0;

        public bool onGround = false;
        int notGrounded = 0;

        public int skin;
        double animationSpeed = 1;
        string animation = "Idle";
        string state = "Start";
        public int id = 0;

        public bool clientSide = false;

        public int timer = 0;

        Entities[] entities;
        Random rnd = new Random();

        public bool gravity = true;
        public bool collisions = true;
        public bool anyphysics = true;
        public bool renders = true;

        public double stepsize = 2;

        public double[] extraData;

        public string toString(bool original = false)
        {
            if (original)
            {
                return (GameManagement.EncodeData([Name, HitboxX, HitboxY, HitboxZ, extraData[0], extraData[1], extraData[2], dirX, dirY, dirZ, id]));
            }
            return (GameManagement.EncodeData([Name,HitboxX,HitboxY,HitboxZ,X,Y,Z,dirX,dirY,dirZ,id,anyphysics]));
        }
        public Entities getEntityWithName(string name, Entities[] entities, int maxdist = 500)
        { 
            Entities candidate = null;
            int crudeDistance = maxdist;
            for (int i = 0; i < entities.Length; i++)
            {
                int measure = (int)(Math.Abs(entities[i].X - X) + Math.Abs(entities[i].Z - Z));

                if (entities[i].Name == name && measure < crudeDistance && measure > 1)
                {
                    crudeDistance = measure;
                    candidate = entities[i];
                }
            }
            return candidate;
        }

        public void UpdateAsHost()
        {
            if (GameManagement.hosting)
            {
                if (globalTime % 200 == 0)
                {
                    if (Name == "player")
                    {
                        GameManagement.ClientSendRedir("SetTimer", GameManagement.EncodeData([timer]));
                    }
                    else if (Math.Abs(render.camX - X) + Math.Abs(render.camY - Y) < 300)
                    {
                        UpdateDirHost();
                        UpdatePosHost();
                        UpdateVelHost();
                    }
                }
            }
        }

        public void UpdateVelHost()
        {
            GameManagement.ClientSendRedir("SetEntityVel",GameManagement.EncodeData([Xvel,Yvel,Zvel,dirXvel,dirYvel,dirZvel,Name,id]));
        }
        public void UpdatePosHost()
        {
            GameManagement.ClientSendRedir("SetEntityPos", GameManagement.EncodeData([X, Y, Z, Name, id]));
        }
        public void UpdateDirHost()
        {
            GameManagement.ClientSendRedir("SetEntityDir", GameManagement.EncodeData([dirX, dirY, dirZ, Name, id]));
        }
        public bool Colliding()
        {
            if (!collisions) { return false; }
            Model.Box[] hitboxes = GameManagement.gameHitboxes.ToArray();
            for (int i = 0; i < hitboxes.Length;i++)
            {
                double Az = hitboxes[i].Z;
                double Azs = hitboxes[i].Zs;
                if (Az - Z < Azs)
                {
                    double Ax = hitboxes[i].X;
                    double Ay = hitboxes[i].Y;
                    
                    double Axs = hitboxes[i].Xs;
                    double Ays = hitboxes[i].Ys;
                    

                    if (Physics.AABBCollision(new(X, Y, Z), new(HitboxX, HitboxY+1, HitboxZ), new(Ax, Ay, Az), new(Axs, Ays + 1, Azs)))
                    {
                        return true;
                    }
                }
            }

            return false;
        }


        public void Update(Entities[] Entities)
        {

            entities = Entities;

            timer++;
            
            //behaviour
            switch (Name)
            {
                case "player":
                    PlayerBehaviour();
                    UpdateAsHost();
                    break;
                case "enemy":
                    if ((Math.Abs(render.camX - X) + Math.Abs(render.camY - Y) < 300))
                    {
                        if (GameManagement.hosting || GameManagement.hostBehaviour)
                        {
                            EnemyBehaviour();
                        }
                        GenericAnimations(false);
                    }
                    break;
                case "platformA":
                    MovingPlatformABehaviour();
                    UpdateAsHost();
                    anyphysics = false;
                    break;
                case "platformB":
                    MovingPlatformBBehaviour();
                    UpdateAsHost();
                    anyphysics = false;
                    break;
                case "platformC":
                    MovingPlatformCBehaviour();
                    UpdateAsHost();
                    anyphysics = false;
                    break;
                case "portal1":
                    PortalBehaviour(1,2);
                    UpdateAsHost();
                    anyphysics = false;
                    break;
                case "portal2":
                    PortalBehaviour(2, 1);
                    UpdateAsHost();
                    anyphysics = false;
                    break;
            }
            

            if (!anyphysics) { return; }
            double chosenDt = Program.deltaTime / 2;
            double Xvd = Xvel * chosenDt;
            double Yvd = Yvel * chosenDt;
            double Zvd = Zvel * chosenDt;

            //physics
            lastYvel = Yvel;

            dirXvel *= Math.Pow(.91 , chosenDt);
            dirYvel *= Math.Pow(.91 , chosenDt);
            dirZvel *= Math.Pow(.91 , chosenDt);

            dirX += dirXvel * chosenDt;
            dirY += dirYvel * chosenDt;
            dirZ += dirZvel * chosenDt;

            if (gravity)
            {
                Xvel *= Math.Pow(.91 , chosenDt);
                Yvel -= .05 * chosenDt;
                Zvel *= Math.Pow(.91, chosenDt);
            }



            X += Xvd;

            if (Colliding())
            {
                X -= Xvd;
                Y += stepsize;
                X += Xvd;

                if (Colliding())
                {
                    X -= Xvd;
                    Y -= stepsize;

                    Xvel *= -.5*chosenDt;
                }
            }

            Y += Yvd;

            if (Colliding())
            {
                Y -= Yvd;

                if (Yvd < 0)
                {
                    onGround = true;
                    notGrounded = 0;
                }

                Yvel = 0;
            }
            else
            {
                notGrounded++;
                if (notGrounded > 4)
                {
                    onGround = false;
                }
            }

            Z += Zvd;

            if (Colliding())
            {
                Z -= Zvd;
                Y += stepsize;
                Z += Zvd;

                if (Colliding())
                {
                    Z -= Zvd;
                    Y -= stepsize;

                    Zvel *= -.5*chosenDt;
                }
            }
            if (Math.Abs(Yvel-lastYvel) > 2)
            {
                Particles.GroundHit(render,new(X,Y-10,Z));
            }

        }



        public Entities(Physics physics, Render render, string name, Physics.Vector3 hitbox, Physics.Vector3 pos, Physics.Vector3 dir, int id = 0)
        {
            this.render = render;
            this.physics = physics;

            Name = name;

            HitboxX = hitbox.X;
            HitboxY = hitbox.Y;
            HitboxZ = hitbox.Z;

            X = pos.X;
            Y = pos.Y;
            Z = pos.Z;
           
            dirX = dir.X;
            dirY = dir.Y;
            dirZ = dir.Z;
            
            this.id = id;

            extraData = [X, Y, Z, size];
            Console.WriteLine($"created entity with data: {toString(true)}");
        }

    }
}
