using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GAME_OOP_.BL;

namespace GAME_OOP_.DL
{
    public class CoinsDL
    {
        private readonly CoinsBL coins;
        private readonly CastleBL castle;
        private readonly PlayerBL player;
        public CoinsDL(CoinsBL coins, CastleBL castle, PlayerBL player)
        {
            this.coins = coins;
            this.castle = castle;
            this.player = player;
        }

        public void CheckCoins()
        {
            for (int i = 0; i < 4; i++)
            {
                if (!coins.CoinsCollected[i] &&
                    coins.CoinPositions[i].X >= player.PlayerX &&
                    coins.CoinPositions[i].X <= player.PlayerX + 6 &&
                    coins.CoinPositions[i].Y >= player.PlayerY &&
                    coins.CoinPositions[i].Y <= player.PlayerY + 3)
                {
                    coins.CoinsCollected[i] = true;
                    castle.CastleHealth += i < 2 ? 30 : 20;
                }
            }
        }
    }
}
