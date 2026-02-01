using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAME_OOP_.BL
{
    public class BulletsBL
    {
        // Bullet information
        private const int MaxBullets = 10;
        public int[] BulletX = new int[MaxBullets];
        public int[] BulletY = new int[MaxBullets];
        public bool[] BulletActive = new bool[MaxBullets];
        public int[] PrevBulletX = new int[MaxBullets];
        public int[] PrevBulletY = new int[MaxBullets];
        public int GetBulletsValue()
        {
            return MaxBullets;
        }
    }
}
