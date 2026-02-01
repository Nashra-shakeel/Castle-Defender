using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GAME_OOP_.BL;

namespace GAME_OOP_.UI
{
    public class Enemy1UI:IDraw
    {
        private readonly EnemyBL enemy;
        public Enemy1UI(EnemyBL enemy)
        {
            this.enemy = enemy;
        }

        public void Draw()
        {
            Console.SetCursorPosition(enemy.Enemy1X, enemy.Enemy1Y);
            Console.WriteLine("     ___          ");
            Console.SetCursorPosition(enemy.Enemy1X, enemy.Enemy1Y + 1);
            Console.WriteLine(" _   | |   _");
            Console.SetCursorPosition(enemy.Enemy1X, enemy.Enemy1Y + 2);
            Console.WriteLine("| |__| |__| |");
            Console.SetCursorPosition(enemy.Enemy1X, enemy.Enemy1Y + 3);
            Console.WriteLine("|_|  | |  |_| ");
            Console.SetCursorPosition(enemy.Enemy1X, enemy.Enemy1Y + 4);
            Console.WriteLine("| | |___| | |");
            Console.SetCursorPosition(enemy.Enemy1X, enemy.Enemy1Y + 5);
            Console.WriteLine("| |_______| |");
            Console.SetCursorPosition(enemy.Enemy1X, enemy.Enemy1Y + 6);
            Console.WriteLine("|_| |___| |_|");
        }
        public void Erase()
        {
            for (int i = 0; i < 7; i++)
            {
                Console.SetCursorPosition(enemy.Enemy1X, enemy.Enemy1Y + i);
                Console.WriteLine("                   ");
            }
        }
    }
}
