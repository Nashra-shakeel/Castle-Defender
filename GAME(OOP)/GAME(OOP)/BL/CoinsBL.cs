using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAME_OOP_.BL
{
    public class CoinsBL
    {
         public bool[] CoinsCollected { get; set; } = new bool[4];
        public (int X, int Y)[] CoinPositions { get; } = new (int, int)[]
        {
        (20, 18), (57, 20), (45, 23), (15, 26)
        };
    }
}
