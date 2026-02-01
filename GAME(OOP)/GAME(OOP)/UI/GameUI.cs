using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using GAME_OOP_.BL;
using GAME_OOP_.DL;
using static GAME_OOP_.DL.GameDL;

namespace GAME_OOP_.UI
{
    public class GameUI
    {

        public GameUI()
        {
            
        }



        public static void ShowMenu()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("=====================================================================");
            Console.WriteLine("||             F O R T R E S S     U N Y E I L D I N G             ||");
            Console.WriteLine("=====================================================================");
        }

        public static void ShowStory()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\nIn a land once ruled by peace, the kingdom's grand castle ");
            Console.WriteLine("now stands as the final bastion against the forces of darkness.");
            Console.WriteLine("Warlord Draxus and his merciless armies have laid waste to the");
            Console.WriteLine("countryside, their sights set on the castle and its treasured ");
            Console.WriteLine("heart: Princess Elena. As the enemy approaches, hope flickers ");
            Console.WriteLine("like a candle in the storm-until you rise. Armed with unyielding");
            Console.WriteLine("courage and a blade of steel, you are the kingdom's last defender.");
            Console.WriteLine("The fate of the castle, the princess, and the entire realm rests in");
            Console.WriteLine("your hands. Stand firm, hero, for the battle begins now");
        }

        public static void ShowPrincess()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.SetCursorPosition(75, 10);
            Console.WriteLine(" |***| ");
            Console.SetCursorPosition(75, 11);
            Console.WriteLine("   O ");
            Console.SetCursorPosition(75, 12);
            Console.WriteLine("  /~\\");
            Console.SetCursorPosition(75, 13);
            Console.WriteLine(" /~~~\\");
            Console.SetCursorPosition(75, 14);
            Console.WriteLine(" ~~~~~ ");
        }

        public static void WaitForContinue()
        {
            Console.SetCursorPosition(10, 20);
            Console.WriteLine("Press 'C' to continue");
            while (Console.ReadKey(true).Key != ConsoleKey.C) { }
        }

        public static void DrawCastle()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("                            /\\                        ");
            Console.WriteLine("                           /  \\                       ");
            Console.WriteLine("                          /    \\                      ");
            Console.WriteLine("              _   _   _   |    |   _   _   _ ");
            Console.WriteLine("             | |_| |_| |  |    |  | |_| |_| |");
            Console.WriteLine("             \\         /  |    |  \\         /");
            Console.WriteLine("              |_______|___|____|___|_______|");
            Console.WriteLine("              |____________________________|");
            Console.WriteLine("              |                            |");
            Console.WriteLine("              |          --------          |");
            Console.WriteLine("              |         /        \\         |");
            Console.WriteLine("              |         |        |         |");
            Console.WriteLine("              |         |        |         |");
            Console.WriteLine("              |_________|________|_________|");
            Console.WriteLine("__________________________________________________________");
        }


        public static void ShowVictory()
        {
            Console.Clear();
            Console.WriteLine("================================================");
            Console.WriteLine("|| CONGRATULATIONS!! YOU SAVED THE PRINCESS<3 ||");
            Console.WriteLine("================================================");
            Console.WriteLine();
            Console.WriteLine(" |^^^|  |***|  ");
            Console.WriteLine("   O      O     ");
            Console.WriteLine("  /|\\./  /~\\  ");
            Console.WriteLine("  / \\   /~~~\\  ");
            Console.WriteLine(" ______ ~~~~~~ ");
        }

        public static void ShowGameOver()
        {
            Console.Clear();
            Console.WriteLine("================================================");
            Console.WriteLine("||        CASTLE DESTROYED!! GAME OVER        ||");
            Console.WriteLine("================================================");
        }
    }
}
