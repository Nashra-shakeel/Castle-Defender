using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GAME_OOP_.BL;
using GAME_OOP_.UI;

namespace GAME_OOP_.DL
{
     public class PlayerDL
    {
        private readonly PlayerBL player;
        private readonly BulletsDL bullets;
        public PlayerDL(PlayerBL player, BulletsDL bullets)
        {
            this.player = player;
            this.bullets = bullets;
        }

        public void Move(ConsoleKey key)
        {
            IDraw draw = new PlayerUI(player); // Assuming PlayerUI implements IDraw and takes PlayerBL

            draw.Erase();

            if (key == ConsoleKey.LeftArrow && player.PlayerX > 0)
            {
                player.PlayerX--;
            }
            else if (key == ConsoleKey.RightArrow && player.PlayerX < 60)
            {
                player.PlayerX++;
            }
            else if (key == ConsoleKey.UpArrow && player.PlayerY > 15)
            {
                player.PlayerY--;
            }
            else if (key == ConsoleKey.DownArrow && player.PlayerY < 26)
            {
                player.PlayerY++;
            }
            else if (key == ConsoleKey.Spacebar)
            {
                bullets.FireBullet(); // FireBullet doesn't affect position, so no draw needed
            }

            draw.Draw();
        }

     }
}
