// Program2.cs - Sydney Hotel Reservation and Billing System (Version 1 - original lab program)
// Uses parallel arrays to store guest name, nights stayed, room service choice and total cost.

using System;

namespace SydneyHotel
{
    class Program2
    {
        static void Main(string[] args)
        {
            const int MAX_GUESTS = 5;
            const double ROOM_SERVICE_RATE = 0.10;   // 10% extra for room service

            // Parallel arrays
            string[] names = new string[MAX_GUESTS];
            int[] nights = new int[MAX_GUESTS];
            bool[] roomService = new bool[MAX_GUESTS];
            double[] cost = new double[MAX_GUESTS];

            Console.WriteLine("==============================================");
            Console.WriteLine("   Sydney Hotel Reservation & Billing System  ");
            Console.WriteLine("==============================================");

            for (int i = 0; i < MAX_GUESTS; i++)
            {
                Console.WriteLine($"\nGuest {i + 1}");

                Console.Write("Enter guest name: ");
                names[i] = Console.ReadLine();

                Console.Write("Enter number of nights: ");
                nights[i] = int.Parse(Console.ReadLine());

                Console.Write("Room service required? (y/n): ");
                roomService[i] = Console.ReadLine().Trim().ToLower() == "y";

                cost[i] = nights[i] * GetRate(nights[i]);
                if (roomService[i])
                {
                    cost[i] += cost[i] * ROOM_SERVICE_RATE;
                }
            }

            Console.WriteLine("\n----------------------------------------------");
            Console.WriteLine($"{"Name",-15}{"Nights",-8}{"Room Svc",-10}{"Cost",10}");
            Console.WriteLine("----------------------------------------------");
            for (int i = 0; i < MAX_GUESTS; i++)
            {
                string svc = roomService[i] ? "Yes" : "No";
                Console.WriteLine($"{names[i],-15}{nights[i],-8}{svc,-10}{cost[i],10:C}");
            }
            Console.WriteLine("----------------------------------------------");
        }

        // Nightly rate depends on length of stay
        static double GetRate(int numberOfNights)
        {
            if (numberOfNights <= 3)
                return 100.00;
            else if (numberOfNights <= 10)
                return 80.50;
            else
                return 75.50;
        }
    }
}
