
using System;

namespace HospitalERSystem
{
    class Program
    {
        static CustomMap<int, Patient> patientMap = new CustomMap<int, Patient>();
        static CustomStack<Patient> actionLog = new CustomStack<Patient>();
        static CustomQueue<Patient> outpatientQueue = new CustomQueue<Patient>();
        static CustomPriorityQueue emergencyQueue = new CustomPriorityQueue();
        static CustomSet<string> wardA = new CustomSet<string>();
        static CustomSet<string> wardB = new CustomSet<string>();

        static void PrintSet(string label, CustomSet<string> set)
        {
            Console.Write(label + ": { ");
            for (int i = 0; i < set.Count; i++)
            {
                Console.Write(set.GetAt(i));
                if (i < set.Count - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine(" }");
        }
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
                Console.WriteLine("7. Run Performance Profile");
                Console.WriteLine("0. Exit");
                Console.WriteLine("========================================");

                Console.Write("Enter your choice: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        {
                            Console.Write("Enter Patient ID: ");
                            if (!int.TryParse(Console.ReadLine(), out int id))
                            {
                                Console.WriteLine("Invalid ID. Numbers only.");
                                break;
                            }
                            if (patientMap.TryGet(id, out _))
                            {
                                Console.WriteLine("A patient with that ID already exists.");
                                break;
                            }
                            Console.Write("Enter Name: ");
                            string name = Console.ReadLine() ?? "";
                            Console.Write("Enter Severity (1 = critical ... 5 = minor): ");
                            if (!int.TryParse(Console.ReadLine(), out int severity) || severity < 1 || severity > 5)
                            {
                                Console.WriteLine("Invalid severity. Enter 1 to 5.");
                                break;
                            }
                            Console.Write("Enter Medical History: ");
                            string history = Console.ReadLine() ?? "";
                            Patient newPatient = new Patient(id, name, severity, history);
                            patientMap.Put(id, newPatient);
                            actionLog.Push(newPatient);
                            if (severity >= 4)
                            {
                                outpatientQueue.Enqueue(newPatient);
                                Console.WriteLine("Added to the outpatient queue.");
                            }
                            else
                            {
                                emergencyQueue.Enqueue(newPatient);
                                Console.WriteLine("Added to the emergency priority queue.");
                            }

                            Console.WriteLine("Patient registered.");
                            break;
                        }
                    case "2":
                        {
                            Console.WriteLine("Emergency patients waiting: " + emergencyQueue.Count);
                            Console.WriteLine("1. View most critical patient");
                            Console.WriteLine("2. Treat most critical patient");
                            Console.Write("Choose: ");
                            string? eChoice = Console.ReadLine();
                            if (emergencyQueue.IsEmpty)
                            {
                                Console.WriteLine("The emergency queue is empty.");
                                break;
                            }
                            if (eChoice == "1")
                            {
                                Patient urgent = emergencyQueue.Peek();
                                Console.WriteLine("Most critical: " + urgent.Name + " (ID " + urgent.PatientId + ", severity " + urgent.Severity + ")");
                            }
                            else if (eChoice == "2")
                            {
                                Patient treated = emergencyQueue.Dequeue();
                                if (patientMap.TryGet(treated.PatientId, out _))
                                {
                                    Console.WriteLine("Now treating: " + treated.Name + " (ID " + treated.PatientId + ", severity " + treated.Severity + ")");
                                }
                                else
                                {
                                    Console.WriteLine("Skipped " + treated.Name + ": that registration was undone.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Invalid choice.");
                            }
                            break;
                        }

                    case "3":
                        {
                            Console.WriteLine("Patients waiting: " + outpatientQueue.Count);
                            Console.WriteLine("1. View next patient in line");
                            Console.WriteLine("2. Call next patient");
                            Console.Write("Choose: ");
                            string? qChoice = Console.ReadLine();
                            if (outpatientQueue.IsEmpty)
                            {
                                Console.WriteLine("The outpatient queue is empty.");
                                break;
                            }
                            if (qChoice == "1")
                            {
                                Patient next = outpatientQueue.Peek();
                                Console.WriteLine("Next in line: " + next.Name + " (ID " + next.PatientId + ")");
                            }
                            else if (qChoice == "2")
                            {
                                Patient called = outpatientQueue.Dequeue();
                                if (patientMap.TryGet(called.PatientId, out _))
                                {
                                    Console.WriteLine("Now calling: " + called.Name + " (ID " + called.PatientId + ")");
                                }
                                else
                                {
                                    Console.WriteLine("Skipped " + called.Name + ": that registration was undone.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Invalid choice.");
                            }
                            break;
                        }

                    case "4":
                        {
                            Console.WriteLine("1. View latest action");
                            Console.WriteLine("2. Undo latest registration");
                            Console.Write("Choose: ");
                            string? sub = Console.ReadLine();
                            if (actionLog.IsEmpty)
                            {
                                Console.WriteLine("The action log is empty.");
                                break;
                            }
                            if (sub == "1")
                            {
                                Patient last = actionLog.Peek();
                                Console.WriteLine("Latest action: Registered " + last.Name + " (ID " + last.PatientId + ")");
                            }
                            else if (sub == "2")
                            {
                                Patient undone = actionLog.Pop();
                                patientMap.Remove(undone.PatientId);
                                Console.WriteLine("Undone: registration of " + undone.Name + " (ID " + undone.PatientId + ")");
                            }
                            else
                            {
                                Console.WriteLine("Invalid choice.");
                            }
                            break;
                        }

                    case "5":
                        {
                            Console.Write("Enter Patient ID: ");
                            if (!int.TryParse(Console.ReadLine(), out int searchId))
                            {
                                Console.WriteLine("Invalid ID. Numbers only.");
                                break;
                            }
                            if (patientMap.TryGet(searchId, out Patient found))
                            {
                                Console.WriteLine("--- Patient Record ---");
                                Console.WriteLine("ID: " + found.PatientId);
                                Console.WriteLine("Name: " + found.Name);
                                Console.WriteLine("Severity: " + found.Severity);
                                Console.WriteLine("History: " + found.MedicalHistory);
                            }
                            else
                            {
                                Console.WriteLine("No patient found with that ID.");
                            }
                            break;
                        }

                    case "6":
                        {
                            Console.WriteLine("1. Add license ID to Ward A");
                            Console.WriteLine("2. Add license ID to Ward B");
                            Console.WriteLine("3. Show Union, Intersection, Difference");
                            Console.Write("Choose: ");
                            string? setChoice = Console.ReadLine();
                            if (setChoice == "1" || setChoice == "2")
                            {
                                Console.Write("Enter license ID: ");
                                string licenseId = (Console.ReadLine() ?? "").Trim();
                                if (licenseId == "")
                                {
                                    Console.WriteLine("License ID cannot be empty.");
                                    break;
                                }
                                CustomSet<string> target = setChoice == "1" ? wardA : wardB;
                                if (target.Add(licenseId))
                                {
                                    Console.WriteLine("License ID added.");
                                }
                                else
                                {
                                    Console.WriteLine("Duplicate: that license ID is already in this ward.");
                                }
                            }
                            else if (setChoice == "3")
                            {
                                PrintSet("Ward A", wardA);
                                PrintSet("Ward B", wardB);
                                PrintSet("Union (all staff)", wardA.Union(wardB));
                                PrintSet("Intersection (both wards)", wardA.Intersection(wardB));
                                PrintSet("Difference (Ward A only)", wardA.Difference(wardB));
                            }
                            else
                            {
                                Console.WriteLine("Invalid choice.");
                            }
                            break;
                        }

                    case "7":
                        {
                            Console.WriteLine("Running profile, this may take a few seconds...");
                            string profileOutput = Profiler.Run();
                            Console.WriteLine(profileOutput);
                            Console.WriteLine("Saved to profiling_log.txt");
                            break;
                        }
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
