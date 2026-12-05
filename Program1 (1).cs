
using System;

namespace TigerSoccerClub
{
    class Program
    {
        public Program(int players, string name, string registration, string jersey, double price)
        {
            Players = players;
            Name = name;
            Registration = registration;
            Jersey = jersey;
            Price = price;
        }

        public int Players { get; set; }
        public string Name { get; set; }
        public string Registration { get; set; }
        public string Jersey { get; set; }
        public double Price { get; set; }

        static void Main(string[] args)
        {
            int i = 0;
            double total = 0;
            int jerseyamt = 100;
            string Name = "";
            string Registration = "";
            string Jersey = "";
            int initalamt_kids = 150;
            int initalamt_adult = 230;

            // Welcome heading
            string s = "*****Welcome to TigerSoccerClub*****";
            Console.SetCursorPosition((Console.WindowWidth - s.Length) / 2, Console.CursorTop);
            Console.WriteLine(s);

            Console.Write("Enter the number of players per registration: ");

            if (!int.TryParse(Console.ReadLine(), out int Players))
            {
                Console.WriteLine("Invalid input. Please enter a number between 1 and 4.");
                return;
            }

            // CHANGE 1: Improved player number validation
            if (Players > 4 || Players < 1)
            {
                Console.WriteLine("Invalid number of players. Please enter a number between 1 and 4.");
                return;
            }

            if (Players == 1)
            {
                Console.Write("Enter name: ");
                Name = Console.ReadLine() ?? "";

                Console.Write("Registration type (Kids/Adult): ");
                Registration = Console.ReadLine()?.Trim() ?? "";

                Console.Write("Enter Yes/No to indicate whether you want a jersey: ");
                Jersey = Console.ReadLine()?.Trim() ?? "";

                // CHANGE 2: Accept different capitalisation for registration and jersey
                if (Registration.Equals("Kids", StringComparison.OrdinalIgnoreCase) &&
                    Jersey.Equals("Yes", StringComparison.OrdinalIgnoreCase))
                {
                    total = initalamt_kids + jerseyamt;
                }
                else if (Registration.Equals("Kids", StringComparison.OrdinalIgnoreCase) &&
                         Jersey.Equals("No", StringComparison.OrdinalIgnoreCase))
                {
                    total = initalamt_kids;
                }
                else if (Registration.Equals("Adult", StringComparison.OrdinalIgnoreCase) &&
                         Jersey.Equals("Yes", StringComparison.OrdinalIgnoreCase))
                {
                    total = initalamt_adult + jerseyamt;
                }
                else if (Registration.Equals("Adult", StringComparison.OrdinalIgnoreCase) &&
                         Jersey.Equals("No", StringComparison.OrdinalIgnoreCase))
                {
                    total = initalamt_adult;
                }
                else
                {
                    Console.WriteLine("Invalid registration type or jersey choice.");
                    return;
                }

                Console.WriteLine("Total price from " + Name + " is: " + total);

                string s1 = "Summary of Registrations";
                Console.SetCursorPosition((Console.WindowWidth - s1.Length) / 2, Console.CursorTop);
                Console.WriteLine(s1);
                Console.WriteLine("******************************************************************************************************");
                Console.WriteLine("Name    Type    Jersey    Total");
                Console.WriteLine(Name + " " + Registration + " " + Jersey + " " + total);
            }
            else
            {
                for (i = 0; i < Players; i++)
                {
                    Console.Write("Enter name: ");
                    Name = Console.ReadLine() ?? "";

                    Console.Write("Registration type (Kids/Adult): ");
                    Registration = Console.ReadLine()?.Trim() ?? "";

                    Console.Write("Enter Yes/No to indicate whether you want a jersey: ");
                    Jersey = Console.ReadLine()?.Trim() ?? "";

                    double basePrice;

                    if (Registration.Equals("Kids", StringComparison.OrdinalIgnoreCase))
                    {
                        basePrice = initalamt_kids;
                    }
                    else if (Registration.Equals("Adult", StringComparison.OrdinalIgnoreCase))
                    {
                        basePrice = initalamt_adult;
                    }
                    else
                    {
                        Console.WriteLine("Invalid registration type. Please enter Kids or Adult.");
                        continue;
                    }

                    double jerseyPrice;

                    if (Jersey.Equals("Yes", StringComparison.OrdinalIgnoreCase))
                    {
                        jerseyPrice = jerseyamt;
                    }
                    else if (Jersey.Equals("No", StringComparison.OrdinalIgnoreCase))
                    {
                        jerseyPrice = 0;
                    }
                    else
                    {
                        Console.WriteLine("Invalid jersey choice. Please enter Yes or No.");
                        continue;
                    }

                    double originalPrice = basePrice + jerseyPrice;
                    double discount = originalPrice * 5 / 100;
                    total = originalPrice - discount;

                    Console.WriteLine("Total price from " + Name + " is: " + total);

                    Console.WriteLine("Summary of Registrations");
                    Console.WriteLine("******************************************************************************************************");
                    Console.WriteLine("Name    Type    Jersey    Total");
                    Console.WriteLine(Name + " " + Registration + " " + Jersey + " " + total);
                    Console.WriteLine();
                }
            }
        }
    }
}
