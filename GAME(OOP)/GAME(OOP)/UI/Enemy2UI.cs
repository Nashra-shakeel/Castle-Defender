using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GAME_OOP_.BL;

namespace GAME_OOP_.UI
{
    public class Enemy2UI:IDraw
    {
        private readonly EnemyBL enemy;
        public Enemy2UI(EnemyBL enemy)
        {
            this.enemy = enemy;
        }

        public void Draw()
        {
            Console.SetCursorPosition(enemy.Enemy2X, enemy.Enemy2Y);
            Console.WriteLine(" /\\");
            Console.SetCursorPosition(enemy.Enemy2X, enemy.Enemy2Y + 1);
            Console.WriteLine(" || ");
            Console.SetCursorPosition(enemy.Enemy2X, enemy.Enemy2Y + 2);
            Console.WriteLine(" || ");
        }
        public void Erase()
        {
            for (int i = 0; i < 3; i++)
            {
                Console.SetCursorPosition(enemy.Enemy2X, enemy.Enemy2Y + i);
                Console.WriteLine("    ");
            }
        }

    }
}
