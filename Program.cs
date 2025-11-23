using System;

namespace Enum_Struct_Nullable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Create a Weapon (all fields required):");

            int capacity = ReadInt("Magazine capacity (>0): ", min: 1);
            int bullets = ReadInt($"Initial bullets (0..{capacity}): ", min: 0, max: capacity);
            double emptySeconds = ReadDouble("Seconds to empty full magazine (>0): ", min: 0.0001);
            FireMode mode = ReadFireMode("Fire mode (0 = Single, 1 = Automatic): ");

            var weapon = new Weapon(capacity, bullets, emptySeconds, mode);
            Console.WriteLine();
            Console.WriteLine("Weapon created:");
            Console.WriteLine(weapon);
            Console.WriteLine();

            bool running = true;
            while (running)
            {
                ShowMenu();
                var choice = Console.ReadLine()?.Trim();
                Console.WriteLine();
                switch (choice)
                {
                    case "0":
                        Console.WriteLine(weapon);
                        break;
                    case "1":
                        weapon.Shoot();
                        break;
                    case "2":
                        weapon.Fire();
                        break;
                    case "3":
                        Console.WriteLine($"Bullets needed to fill magazine: {weapon.GetRemainBulletCount()}");
                        break;
                    case "4":
                        weapon.Reload();
                        break;
                    case "5":
                        weapon.ChangeFireMode();
                        break;
                    case "6":
                        running = false;
                        break;
                    case "7":
                        HandleEdit(weapon);
                        break;
                    default:
                        Console.WriteLine("Unknown option. Enter 0..7.");
                        break;
                }

                Console.WriteLine();
            }

            Console.WriteLine("Program exiting.");
        }

        static void ShowMenu()
        {
            Console.WriteLine("Shortcuts:");
            Console.WriteLine("0 - Get information");
            Console.WriteLine("1 - Shoot");
            Console.WriteLine("2 - Fire (empty magazine)");
            Console.WriteLine("3 - GetRemainBulletCount");
            Console.WriteLine("4 - Reload");
            Console.WriteLine("5 - ChangeFireMode");
            Console.WriteLine("6 - Exit");
            Console.WriteLine("7 - Edit (T = capacity, S = bullets, D = empty seconds)");
            Console.Write("Choose option: ");
        }

        static void HandleEdit(Weapon weapon)
        {
            Console.WriteLine("Edit mode: T - change capacity, S - change bullets, D - change empty seconds");
            Console.Write("Choice: ");
            var key = Console.ReadKey();
            Console.WriteLine();
            try
            {
                if (key.Key == ConsoleKey.T)
                {
                    int newCap = ReadInt("New capacity (>0): ", min: 1);
                    weapon.UpdateCapacity(newCap);
                    Console.WriteLine("Capacity updated.");
                }
                else if (key.Key == ConsoleKey.S)
                {
                    int newBullets = ReadInt($"New bullets (0..{weapon.MagazineCapacity}): ", min: 0, max: weapon.MagazineCapacity);
                    weapon.UpdateBullets(newBullets);
                    Console.WriteLine("Bullets updated.");
                }
                else if (key.Key == ConsoleKey.D)
                {
                    double newSeconds = ReadDouble("New empty seconds (>0): ", min: 0.0001);
                    weapon.UpdateEmptySeconds(newSeconds);
                    Console.WriteLine("Empty seconds updated.");
                }
                else
                {
                    Console.WriteLine("Unknown edit command.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int v) && v >= min && v <= max)
                    return v;
                Console.WriteLine($"Please enter a valid integer between {min} and {max}.");
            }
        }

        static double ReadDouble(string prompt, double min = double.MinValue)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out double v) && v >= min)
                    return v;
                Console.WriteLine($"Please enter a valid number >= {min}.");
            }
        }

        static FireMode ReadFireMode(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (s == "0") return FireMode.Single;
                if (s == "1") return FireMode.Automatic;
                Console.WriteLine("Enter 0 for Single, 1 for Automatic.");
            }
        }
    }
}
