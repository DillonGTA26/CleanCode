using System;
using System.Collections.Generic;

namespace BadGameCode
{
    class Program
    {
        static void Main(string[] args)
        {
            GameManager manager = new GameManager();
            manager.RunGame();
        }
    }

    class GameManager
    {
        public int playerHealth = 100;
        public int playerGold = 0;
        public List<string> inventory = new List<string>();
        public int enemyHealth = 50;

        public void RunGame()
        {
            Console.WriteLine("Willkommen im Dungeon!");
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\nWas willst du tun?");
                Console.WriteLine("1: Angriff");
                Console.WriteLine("2: Heilen");
                Console.WriteLine("3: Inventar ansehen");
                Console.WriteLine("4: Spiel beenden");
                
                string input = Console.ReadLine();

                if (input == "1")
                {
                    Random rand = new Random();
                    int damage = rand.Next(10, 25);
                    enemyHealth -= damage;
                    Console.WriteLine("Du triffst den Gegner für " + damage + " Schaden!");

                    if (enemyHealth <= 0)
                    {
                        Console.WriteLine("Gegner besiegt! Du findest 20 Gold.");
                        playerGold += 20;
                        inventory.Add("Schwert des Sieges");
                        enemyHealth = 50;
                    }
                    else
                    {
                        int enemyDamage = rand.Next(5, 15);
                        playerHealth -= enemyDamage;
                        Console.WriteLine("Der Gegner schlägt zurück! " + enemyDamage + " Schaden.");
                    }
                }
                else if (input == "2")
                {
                    if (playerGold >= 10)
                    {
                        playerGold -= 10;
                        playerHealth += 20;
                        if (playerHealth > 100) playerHealth = 100;
                        Console.WriteLine("Du kaufst einen Heiltrank. HP: " + playerHealth);
                    }
                    else
                    {
                        Console.WriteLine("Nicht genug Gold! Du brauchst 10, hast aber nur " + playerGold);
                    }
                }
                else if (input == "3")
                {
                    Console.WriteLine("Inventar:");
                    if (inventory.Count == 0)
                    {
                        Console.WriteLine("- Leer -");
                    }
                    else
                    {
                        foreach (string item in inventory)
                        {
                            Console.WriteLine("- " + item);
                        }
                    }
                }
                else if (input == "4")
                {
                    Console.WriteLine("Spiel gespeichert... (Beende)");
                    isRunning = false;
                }
                else
                {
                    Console.WriteLine("Ungültige Eingabe!");
                }

                if (playerHealth <= 0)
                {
                    Console.WriteLine("DU BIST GESTORBEN!");
                    isRunning = false;
                }
            }
        }
    }
}