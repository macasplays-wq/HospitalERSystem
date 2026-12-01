
using System;

namespace HospitalERSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.Clear();

                Console.WriteLine("========================================");
                Console.WriteLine("   HOSPITAL EMERGENCY ROOM SYSTEM");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Register New Patient");
                Console.WriteLine("2. View Emergency Patients");
                Console.WriteLine("3. View Outpatient Queue");
                Console.WriteLine("4. View Doctor's Action Log");
                Console.WriteLine("5. View Patient Medical Records");
                Console.WriteLine("6. Manage Patient Identifiers");
                Console.WriteLine("0. Exit");
                Console.WriteLine("========================================");

                Console.Write("Enter your choice: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Patient registration selected.");
                        break;

                    case "2":
                        Console.WriteLine("Emergency patient list selected.");
                        break;

                    case "3":
                        Console.WriteLine("Outpatient queue selected.");
                        break;

                    case "4":
                        Console.WriteLine("Doctor's action log selected.");
                        break;

                    case "5":
                        Console.WriteLine("Medical records selected.");
                        break;

                    case "6":
                        Console.WriteLine("Patient identifiers selected.");
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("Exiting Hospital ER System...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine();
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }
            }
        }
    }
}
