using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAME_OOP_.BL
{
    public class EnemyBL
    {
        // Enemy positions and states
        public int Enemy1X { get;  set; } = 2;
        public int Enemy1Y { get;  set; } = 27;
        public int Enemy2X { get; set; } = 18;
        public int Enemy2Y { get; set; } = 24;
        public int Enemy3X { get; set; } = 55;
        public int Enemy3Y { get; set; } = 24;
        public int EnemyHealth { get; set; } = 100;
        public bool Enemy1Alive { get; set; } = true;
        public bool Enemy2Alive { get; set; } = true;
        public bool Enemy3Alive { get; set; } = true;
        public bool IsMovingRight { get;  set; } = true;

    }
}
