using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GAME_OOP_.BL;

namespace GAME_OOP_.DL
{
    enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver
    }
    public class GameDL
    {
        private readonly CastleBL castle;
        private readonly EnemyBL enemy;

        public GameDL(CastleBL cas,EnemyBL enemy)
        {
            castle = cas;
            this.enemy = enemy;
        }


        public bool IsGameOver()
        {
            return castle.CastleHealth <= 0;
        }

        public bool IsVictory()
        {
            return enemy.EnemyHealth <= 0 && !enemy.Enemy2Alive && !enemy.Enemy3Alive;
        }
    }
}
