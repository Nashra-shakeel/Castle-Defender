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
    public class Enemy2:EnemyDL
    {
        private readonly EnemyBL state;
        private readonly CastleBL castle;
        private readonly PlayerBL player;
        
        public Enemy2(EnemyBL state, CastleBL castle, PlayerBL player)
        {
            this.state = state;
            this.castle = castle;
            this.player = player;
        }

        public override void Move()
        {
            IDraw draw = new Enemy2UI(state);
            if (state.Enemy2Alive)
            {
                draw.Erase(); 

                state.Enemy2Y--;

                draw.Draw(); 

                if (state.Enemy2Y < 16)
                {
                    draw.Erase();
                    state.Enemy2Y = 24; 
                    castle.CastleHealth -= 10;
                }

            }
        }

        public override void Collisions()
        {
            if (state.Enemy2Alive &&
                state.Enemy2X >= player.PlayerX &&
                state.Enemy2X <= player.PlayerX + 6 &&
                state.Enemy2Y >= player.PlayerY &&
                state.Enemy2Y <= player.PlayerY + 3)
            {
                state.Enemy2Alive = false;
            }
        }
    }
}
