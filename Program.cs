using System;
using System.Globalization;

namespace Lab_25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter entry time (yyyy-MM-dd HH:mm): ");
            string entryInput = Console.ReadLine();
            Console.Write("Enter exit time (yyyy-MM-dd HH:mm): ");
            string exitInput = Console.ReadLine();

            var session = new ParkingSession(entryInput, exitInput);

            if (!session.IsValid)
            {
                Console.WriteLine("Invalid times: Exit must be after entry.");
                return;
            }
            decimal hourlyRate = 3.00m;
            decimal flatRate = 15.00m;
            decimal progressiveFee = CalculateProgressiveFee(session.Hours);

            decimal hourlyFee = session.Hours * hourlyRate;
            decimal cheapest = Math.Min(hourlyFee, Math.Min(flatRate, progressiveFee));
            string plan = cheapest == hourlyFee ? "Hourly" : (cheapest == flatRate ? "Flat" : "Progressive");

            Console.WriteLine($"Duration: {session.Hours} hour(s)");
            Console.WriteLine($"Hourly: ${hourlyFee:0.00}, Flat: ${flatRate:0.00}, Progressive: ${progressiveFee:0.00}");
            Console.WriteLine($"Cheapest plan: {plan} (${cheapest:0.00})");
        }
        static decimal CalculateProgressiveFee(int hours)
        {
            if (hours <= 0) return 0;
            decimal fee = 0;
            if (hours >= 1)
            {
                fee += 5;
                hours--;
            }
            if (hours > 0)
            {
                int nextTwo = Math.Min(2, hours);
                fee += nextTwo * 4;
                hours -= nextTwo;
            }
            if (hours > 0)
            {
                fee += hours * 3;
            }
            return fee;
        }
    }
    public class ParkingSession
    {
        public DateTime Entry { get; }
        public DateTime Exit { get; }
        public bool IsValid { get; }
        public int Hours { get; }

        public ParkingSession(string entry, string exit)
        {
            if (DateTime.TryParseExact(entry, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime entryTime) &&
                DateTime.TryParseExact(exit, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime exitTime) &&
                exitTime > entryTime)
            {
                Entry = entryTime;
                Exit = exitTime;
                IsValid = true;
                Hours = (int)Math.Ceiling((Exit - Entry).TotalMinutes / 60.0);
            }
            else
            {
                IsValid = false;
            }
        }
    }
}