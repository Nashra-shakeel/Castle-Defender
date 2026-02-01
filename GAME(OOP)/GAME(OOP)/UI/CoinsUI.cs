using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GAME_OOP_.BL;

namespace GAME_OOP_.UI
{
    public class CoinsUI
    {
        private readonly CoinsBL coins;
        private readonly CastleBL castle;
        public CoinsUI(CoinsBL coins, CastleBL castle)
        {
            this.coins = coins;
            this.castle = castle;
        }

        public void DrawCoins()
        {
            for (int i = 0; i < 4; i++)
            {
                if (!coins.CoinsCollected[i] && ShouldShowCoin(i))
                {
                    Console.SetCursorPosition(coins.CoinPositions[i].X, coins.CoinPositions[i].Y);
                    Console.Write("'o'");
                }
            }
        }

        public bool ShouldShowCoin(int coinIndex)
        {
            if (coinIndex == 0)
            {
                return castle.CastleHealth < 450;
            }
            else if (coinIndex == 1)
            {
                return castle.CastleHealth < 300;
            }
            else if (coinIndex == 2)
            {
                return castle.CastleHealth < 230;
            }
            else if (coinIndex == 3)
            {
                return castle.CastleHealth < 150;
            }
            else
            {
                return false;
            }
        }
    }
}
