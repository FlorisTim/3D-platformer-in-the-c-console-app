using online;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using text.Engine;
using text.ModelManagement;

namespace text.Assets.Entities
{
    internal partial class Entities
    {
        public double size = 5;
        
        public void Render(int camera = 0)
        {
            if (!renders) { return; } 
            try
            {
                switch (Name)
                {
                    case "player":
                        RenderPlayer(camera);
                        break;
                    case "platformA":
                        RenderPlatform(124);
                        break;
                    case "platformB":
                        RenderPlatform(222);
                        break;
                    case "platformC":
                        RenderPlatform(51);
                        break;
                    case "enemy":
                        RenderEnemy();
                        break;
                    case "portal1":
                        RenderPortal(1,2, camera);
                        break;
                    case "portal2":
                        RenderPortal(2,1, camera);
                        break;
                }
            }
            catch (Exception ex) 
            {
                Console.WriteLine($"Couldnt render!!! {ex}");
            }
        }
        public void RenderPortal(int start, int destination, int cam)
        {
            
            if (cam == -destination) { return; }
            int off = 8 / portalQuality;
            int off2 = 14 / portalQuality;
            double step = 2.5 * portalQuality;
            for (int i = 0; i < off; i++)
            {
                for (int j = 0; j < off2; j++)
                {
                    render.DrawRectangleCamApplied(X + (i * step), Y + (j * step), Z, 5, 5, 0, -start);
                }
            }
        }

        public void RenderPlayer(int camera)
        {
            if (extraData[0] == 1 || id != Client.Id || camera != 0)
            {
                render.RenderFModel(FullModel.FullModels["Player"], new(X, Y, Z), new(0, dirY + 3.14159, 0), false, true, Animation.Animations[animation], (((double)timer) / 400) * animationSpeed, skin);
            }
        }
        public void RenderEnemy()
        {
            render.RenderFModel(FullModel.FullModels["Enemy"], new(X, Y, Z), new(0, dirY + 3.14159, 0), false, true, Animation.Animations[$"Enemy1{animation}"], (((double)timer) / 400) * animationSpeed, skin);
        }
        public void RenderPlatform(int color)
        {
            render.RenderPlatform(X, Y, Z, size, 7, color);
        }
    }
}
