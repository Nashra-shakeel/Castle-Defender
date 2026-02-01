using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GAME_OOP_.BL;

namespace GAME_OOP_.UI
{
    public class PlayerUI:IDraw
    {
        private readonly PlayerBL player;
        public PlayerUI(PlayerBL player)
        {
            this.player = player;
        }

        public void Draw()
        {
            Console.SetCursorPosition(player.PlayerX, player.PlayerY);
            Console.WriteLine(" |^^^| ");
            Console.SetCursorPosition(player.PlayerX, player.PlayerY + 1);
            Console.WriteLine("   O ");
            Console.SetCursorPosition(player.PlayerX, player.PlayerY + 2);
            Console.WriteLine("  /|\\\\./");
            Console.SetCursorPosition(player.PlayerX, player.PlayerY + 3);
            Console.WriteLine("  / \\");
            Console.SetCursorPosition(player.PlayerX, player.PlayerY + 4);
            Console.WriteLine(" ______ ");
        }
        public void Erase()
        {
            Console.SetCursorPosition(player.PlayerX, player.PlayerY);
            Console.WriteLine("             "); 

            Console.SetCursorPosition(player.PlayerX, player.PlayerY + 1);
            Console.WriteLine("             "); 

            Console.SetCursorPosition(player.PlayerX, player.PlayerY + 2);
            Console.WriteLine("             "); 

            Console.SetCursorPosition(player.PlayerX, player.PlayerY + 3);
            Console.WriteLine("             "); 

            Console.SetCursorPosition(player.PlayerX, player.PlayerY + 4);
            Console.WriteLine("             "); 
        }

    }
}
