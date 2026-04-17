using online;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using text.Engine;
using text.Engine.Render;
using text.ModelManagement;
using text.Multiplayer;

namespace text.Assets.Entities
{
    internal partial class Entities
    {
        int CrudeDist2D(Entities target)
        {
            return (int)(Math.Abs(target.X - X) + Math.Abs(target.Z - Z));
        }
        int CrudeDist3D(Entities target, Physics.Vector3? pos = null)
        {
            if (pos != null)
            {
                return (int)(Math.Abs(target.X - pos.Value.X) + Math.Abs(target.Z - pos.Value.Z) + Math.Abs(target.Y - pos.Value.Y));
            }
            return (int)(Math.Abs(target.X - X) + Math.Abs(target.Z - Z) + Math.Abs(target.Y - Y));
        }
        void PointTowards(Entities entity)
        {
            dirY = Physics.GetDirFrom(new(X, Z), new(entity.X, entity.Z));
            UpdateDirHost();
        }
        void Move(double strength)
        {
            Xvel += Math.Sin(dirY) * strength;
            Zvel += Math.Cos(dirY) * strength;
            UpdateVelHost();
        }
        void Jump(double strength)
        {
            Yvel += strength;
            UpdateVelHost();
            onGround = false;
            notGrounded = 0;
        }

        void GenericAnimations(bool includeFalling = true)
        {
            animation = "Idle";

            if (Math.Abs(Xvel) > .1 || Math.Abs(Zvel) > .1)
            {
                animationSpeed = (Math.Abs(Xvel) + Math.Abs(Zvel)) / 3;
                animation = "Walking";
            }
            if (includeFalling)
            {
                if (Yvel < -3)
                {
                    animation = "Falling";
                }
            }
        }

        void EnemyBehaviour()
        {
            if (state == "Start")
            { 
                state = "Idle";
            }
            Entities target = null;


            target = getEntityWithName("player", entities);
            
            
            if (target == null)
            {
                target = getEntityWithName("enemy", entities);
            }
            if (target != null)
            {
                PointTowards(target);
                if (onGround)
                {

                    if (CrudeDist2D(target) > 5 && CrudeDist2D(target) < 30)
                    {
                        Move(.12);
                    }
                    else
                    {
                        if (CrudeDist3D(target) < 10)
                        {
                            target.Move(-1);
                            target.Jump(1);
                        }

                        Move(-1);
                    }

                }
            }
            if (timer%300 == 0)
            {
                UpdatePosHost();
                UpdateVelHost();
                UpdateDirHost();
            }
        }
        void MovingPlatformABehaviour()
        {
            if (state == "Start")
            {
                id = rnd.Next(0, 9999999);
                GameManagement.AssignHitboxToArray(X, Y, Z, 35, 7, 35, id);

                state = "Idle";



            }

            X = extraData[0] + Math.Sin((double)(timer + Z) / 20) * 30;

            render.RenderPlatform(X, Y, Z, 5, 7, 124);
            GameManagement.SetHitboxPos(id, new(X, Y, Z), true);


        }
        void MovingPlatformBBehaviour()
        {
            if (state == "Start")
            {
                id = rnd.Next(0, 9999999);
                GameManagement.AssignHitboxToArray(X, Y, Z, 35, 7, 35, id);

                state = "Idle";


            }

            Y = extraData[1] + Math.Sin((double)(timer) / 100+(Z*10)) * 60;

            GameManagement.SetHitboxPos(id, new(X, Y, Z), true);


            
        }
        void MovingPlatformCBehaviour()
        {
            if (state == "Start")
            {
                id = rnd.Next(0, 9999999);
                GameManagement.AssignHitboxToArray(X, Y, Z, 35, 7, 35, id);

                state = "Idle";


            }

            size = extraData[3]-2.5 + Math.Sin((double)(timer + Z) / 200) * 2.5;

            GameManagement.SetHitboxSize(id, new(size * 7, 5, size * 7), true);
           

        } 
        void PlayerBehaviour()
        {
            if (state == "Start")
            {
                extraData = [0];

                state = "Idle";
            }

            if (Y < -300)
            {
                Y = 200;
                X = 17;
                Z = 17;
            }

            dirX = Math.Clamp(dirX, -1, 1);

            if (id == Client.Id)
            {
                if (extraData[0] == 0)
                {
                    Camera.Cameras[0].SetPos(new(X, Y + 17, Z));
                    Camera.Cameras[0].SetDir(new(dirX, dirY, dirZ));
                }
                else if (extraData[0] == 1)
                {
                    Camera.Cameras[0].SetPos(new(
                        X + -Math.Sin(render.camDirY) * (30 + dirX * 30),
                        Y + 16 - dirX * 20,
                        Z + -Math.Cos(render.camDirY) * (30 + dirX * 30)));

                    Camera.Cameras[0].SetDir(new(dirX, dirY, dirZ));


                }
            }
            animationSpeed = 10;
            if (Input.Key('v'))
            {
                
                Yvel = 0;
            }
            GenericAnimations();

            if (id == Client.Id)
            {
                bool update = false;
                if (Input.Key('w'))
                {
                    Move(1.2);
                }
                if (Input.Key('s'))
                {
                    Move(-1.2);
                }
                if (Input.Key('t'))
                {
                    extraData[0] = 1 - extraData[0];
                }

                if (Input.Key('e'))
                {
                    dirXvel += .03;
                    update = true;

                }
                if (Input.Key('q'))
                {
                    dirXvel -= .03;
                    update = true;

                }

                if (Input.Key('a'))
                {
                    dirYvel -= .03;
                    update = true;

                }
                if (Input.Key('d'))
                {
                    dirYvel += .03;
                    update = true;

                }

                if (Input.Key(' ') && onGround)
                {
                    Jump(2.2);

                }
                if (update)
                {
                    UpdateVelHost();
                }
                if (timer % 25 == 0)
                {
                    UpdatePosHost();
                    UpdateDirHost();
                }

            }
        }
        void PortalBehaviour(int start, int destination)
        {
            Entities[] entities = GameManagement.gameEntities.ToArray();
            Entities player = getEntityWithName("player", entities, 400);
    
            if (player != null)
            {
                Entities target = getEntityWithName($"portal{destination}", entities, int.MaxValue);

                Physics.Vector3 distance = new Physics.Vector3(X - target.X, Y - target.Y, Z - target.Z);

                Camera.Cameras[-start].SetPos(Physics.SubVector3(Camera.Cameras[0].Position, distance));
                Camera.Cameras[-start].SetDir(Camera.Cameras[0].Rotation);
                Camera.Cameras[-start].Update([], -start);
                if (player.lastPortalDestination == start)
                {
                    renders = false;
                }
                bool check = false;
                int off = 16 / portalQuality;
                int off2 = 28 / portalQuality;
                double size = 1.25 * portalQuality;
                for (int i = 0; i < off; i++)
                {
                    for (int j = 0; j < off2; j++)
                    {
                        if ((CrudeDist3D(player, new Physics.Vector3(X + (i * size), Y + (j * size), Z)) < 5))
                        {
                            if (player.lastPortalDestination != start)
                            {
                                player.X -= distance.X;
                                player.Y -= distance.Y;
                                player.Z -= distance.Z;

                                player.lastPortalDestination = destination;
                            }
                            else
                            {
                                check |= true;
                            }
                        }
                    }
                }
                if (!check && player.lastPortalDestination == start)
                {
                    player.lastPortalDestination = 0;
                    renders = true;
                }
            }
        }
       
    }
}
