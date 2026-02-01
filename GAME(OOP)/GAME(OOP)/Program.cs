using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using GAME_OOP_.BL;
using GAME_OOP_.DL;
using GAME_OOP_.UI;

namespace GAME_OOP_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.CursorVisible = false;

            // Initialization
            BulletsBL bullets = new BulletsBL();
            CastleBL castle = new CastleBL();
            CoinsBL coins = new CoinsBL();
            EnemyBL enemy = new EnemyBL();
            PlayerBL player = new PlayerBL();
            BulletsDL BDL = new BulletsDL(bullets, player, enemy);
            GameDL gameLogic = new GameDL(castle, enemy);

            IDraw currentDrawer = new PlayerUI(player);

            GameState currentState = GameState.MainMenu;


            // Show intro screens
            GameUI.ShowMenu();
            GameUI.ShowStory();
            GameUI.ShowPrincess();
            GameUI.WaitForContinue();
            Console.Clear();

            currentState = GameState.Playing;

            while (true)
            {
                if (currentState == GameState.Playing)
                {
                    if (Console.KeyAvailable)
                    {
                        ConsoleKey key = Console.ReadKey(true).Key;

                        if (key == ConsoleKey.P)
                        {
                            currentState = GameState.Paused;
                            continue;
                        }
                        PlayerDL player1 = new PlayerDL(player, BDL);
                        player1.Move(key);
                    }
                    CharactersDL Characters = new Enemy1(enemy);
                    Characters.Move();
                    Characters = new Enemy2(enemy, castle, player);
                    Characters.Move();
                    Characters = new Enemy3(enemy, castle, player);
                    Characters.Move();

                    BDL.MoveBullets();

                    EnemyDL collisions = new Enemy2(enemy, castle, player);
                    collisions.Collisions();
                    collisions = new Enemy3(enemy, castle, player);
                    collisions.Collisions();

                    CoinsDL coin = new CoinsDL(coins, castle, player);
                    coin.CheckCoins();

                    Console.SetCursorPosition(0, 0);
                    GameUI.DrawCastle();
                    Console.ForegroundColor = ConsoleColor.Magenta;

                    Console.SetCursorPosition(60, 5);
                    Console.Write($"Castle Health: {castle.CastleHealth}   ");
                    Console.SetCursorPosition(60, 7);
                    Console.Write($"Enemy Health: {enemy.EnemyHealth}   ");

                    currentDrawer = new PlayerUI(player);
                    currentDrawer.Draw();

                    if (enemy.Enemy1Alive)
                    {
                        currentDrawer = new Enemy1UI(enemy);
                        currentDrawer.Draw();
                    }
                    if (enemy.Enemy2Alive)
                    {
                        currentDrawer = new Enemy2UI(enemy);
                        currentDrawer.Draw();
                    }
                    if (enemy.Enemy3Alive)
                    {
                        currentDrawer = new Enemy3UI(enemy);
                        currentDrawer.Draw();
                    }

                    for (int i = 0; i < bullets.GetBulletsValue(); i++)
                    {
                        if (bullets.BulletActive[i])
                        {
                            Console.SetCursorPosition(bullets.BulletX[i], bullets.BulletY[i]);
                            Console.Write("*");
                        }
                    }

                    CoinsUI coins1 = new CoinsUI(coins, castle);
                    coins1.DrawCoins();

                    if (gameLogic.IsVictory())
                    {
                        currentState = GameState.GameOver;
                        GameUI.ShowVictory();
                        break;
                    }

                    if (gameLogic.IsGameOver())
                    {
                        currentState = GameState.GameOver;
                        GameUI.ShowGameOver();
                        break;
                    }

                    Thread.Sleep(50);
                }
                else if (currentState == GameState.Paused)
                {
                    Console.SetCursorPosition(50, 30);
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Game Paused. Press 'P' to resume.");

                    while (true)
                    {
                        if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.P)
                        {
                            currentState = GameState.Playing;
                            break;
                        }
                    }
                }
            }
        }
    }
}
