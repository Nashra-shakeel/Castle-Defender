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
    public class Enemy3:EnemyDL
    {
        private readonly EnemyBL state;
        private readonly CastleBL castle;
        private readonly PlayerBL player;
        public Enemy3(EnemyBL state, CastleBL castle, PlayerBL player)
        {
            this.state = state;
            this.castle = castle;
            this.player = player;
        }

        public override void Move()
        {
            IDraw draw = new Enemy3UI(state);

            if (state.Enemy3Alive)
            {
                draw.Erase();

                state.Enemy3Y--;
                state.Enemy3X--;

                draw.Draw();

                if (state.Enemy3Y < 16)
                {
                    draw.Erase();
                    state.Enemy3Y = 24;
                    state.Enemy3X = 55;
                    castle.CastleHealth -= 10;
                }

            }
        }
 
        public override void Collisions()
        {
            if (state.Enemy3Alive &&
                state.Enemy3X >= player.PlayerX &&
                state.Enemy3X <= player.PlayerX + 6 &&
                state.Enemy3Y >= player.PlayerY &&
                state.Enemy3Y <= player.PlayerY + 3)
            {
                state.Enemy3Alive = false;
            }
        }
    }
}
