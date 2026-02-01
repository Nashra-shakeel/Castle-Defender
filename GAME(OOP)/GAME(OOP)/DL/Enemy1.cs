using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using GAME_OOP_.BL;
using GAME_OOP_.UI;

namespace GAME_OOP_.DL
{
    public class Enemy1:EnemyDL
    {
        private readonly EnemyBL state;
        public Enemy1(EnemyBL state)
        {
            this.state = state;
        }

        public override void Move()
        {
            IDraw draw = new Enemy1UI(state);

            if (state.Enemy1Alive)
            {
                draw.Erase();

                if (state.IsMovingRight)
                {
                    state.Enemy1X++;
                    if (state.Enemy1X > 60)
                        state.IsMovingRight = false;
                }
                else
                {
                    state.Enemy1X--;
                    if (state.Enemy1X < 2)
                        state.IsMovingRight = true;
                }

                draw.Draw();

            }
        }

    }
}
