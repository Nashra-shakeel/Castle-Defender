using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GAME_OOP_.BL;

namespace GAME_OOP_.DL
{
    public class BulletsDL
    {
        private readonly BulletsBL state;
        private readonly PlayerBL player;
        private readonly EnemyBL enemy;
        public BulletsDL(BulletsBL state, PlayerBL player, EnemyBL enemy)
        {
            this.state = state;
            this.player = player;
            this.enemy = enemy;
            InitializeBullets();
        }

        public void InitializeBullets()
        {
            int value=state.GetBulletsValue();
            for (int i = 0; i < value; i++)
            {
                state.BulletActive[i] = false;
            }
        }
        public void FireBullet()
        {
            for (int i = 0; i < state.GetBulletsValue(); i++)
            {
                if (state.BulletActive[i]==false)
                {
                    state.BulletX[i] = player.PlayerX + 8;
                    state.BulletY[i] = player.PlayerY + 2;
                    state.BulletActive[i] = true;
                    break;
                }
            }
        }
        public void MoveBullets()
        {
            for (int i = 0; i < state.GetBulletsValue(); i++)
            {
                if (state.BulletActive[i])
                {
                    state.BulletX[i]++;

                    // Check if bullet hit enemy 1
                    if (state.BulletX[i] >= enemy.Enemy1X &&
                        state.BulletX[i] <= enemy.Enemy1X + 7 &&
                        state.BulletY[i] >= enemy.Enemy1Y &&
                        state.BulletY[i] <= enemy.Enemy1Y + 7)
                    {
                        enemy.EnemyHealth -= 5;
                        state.BulletActive[i] = false;
                        if (enemy.EnemyHealth <= 0) enemy.Enemy1Alive = false;
                        continue;
                    }

                    // Check if bullet went off screen
                    if (state.BulletX[i] > 70)
                    {
                        state.BulletActive[i] = false;
                    }
                    if (enemy.Enemy2Alive &&
                        state.BulletX[i] >= enemy.Enemy2X && state.BulletX[i] <= enemy.Enemy2X + 2 &&
                        state.BulletY[i] >= enemy.Enemy2Y && state.BulletY[i] <= enemy.Enemy2Y + 3)
                    {
                        enemy.Enemy2Alive = false;
                    }

                    if (enemy.Enemy3Alive &&
                        state.BulletX[i] >= enemy.Enemy3X && state.BulletX[i] <= enemy.Enemy3X + 2 &&
                        state.BulletY[i] >= enemy.Enemy3Y && state.BulletY[i] <= enemy.Enemy3Y + 3)
                    {
                        enemy.Enemy3Alive = false;
                    }

                }
            }
        }
    }
}
