#nullable disable
using System;

namespace ComputerRepairManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Computer Repair Management System");

            var db = new Database();
            try
            {
                db.Initialize();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not open the data file: " + ex.Message);
                Console.WriteLine("Data file: " + db.FilePath);
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Enter 1 - for Technician Login");
            Console.WriteLine("Enter 2 - for Customer Login");
            Console.WriteLine("Enter x - to exit");

            Console.Write("User Input: ");

            string checkLogin = Console.ReadLine()?.Trim();

            while (checkLogin != null && checkLogin != "x" && checkLogin != "X")
            {
                try
                {
                    if (checkLogin == "1")
                    {
                        TechnicianMenu(db);
                    }
                    else if (checkLogin == "2")
                    {
                        CustomerMenu(db);
                    }
                    else
                    {
                        Console.WriteLine("Invalid menu selection.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Data error: " + ex.Message);
                }

                Console.WriteLine("\n-------------------------------------------");
                Console.WriteLine("Enter 1 - for Technician Login");
                Console.WriteLine("Enter 2 - for Customer Login");
                Console.WriteLine("Enter x - to exit");
                Console.Write("User Input: ");
                checkLogin = Console.ReadLine()?.Trim();
            }

            Console.WriteLine("\nThank you for using Computer Repair Management System!");
        }

        static void TechnicianMenu(Database db)
        {
            Console.Write("Enter Technician ID: ");
            string techInput = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(techInput) || !db.TechnicianExists(techInput))
            {
                Console.WriteLine("Invalid Technician ID.");
                return;
            }

            Console.Write("Enter Repair Ticket Number to update: ");
            string checkTicket = Console.ReadLine()?.Trim();
            RepairTicket ticket = string.IsNullOrEmpty(checkTicket) ? null : db.GetTicket(checkTicket);

            if (ticket == null)
            {
                Console.WriteLine("Ticket number not found.");
                return;
            }

            Console.WriteLine($"\nUpdating Ticket: {ticket.TicketNumber} ({ticket.CustomerName} - {ticket.DeviceModel})");
            Console.WriteLine($"Current status: {ticket.Status}");
            Console.WriteLine("Select New Status:");
            Console.WriteLine("1 - In Progress");
            Console.WriteLine("2 - Awaiting Parts");
            Console.WriteLine("3 - Ready for Pickup");
            Console.Write("Enter option: ");

            string newStatus = null;
            switch (Console.ReadLine()?.Trim())
            {
                case "1": newStatus = "In Progress"; break;
                case "2": newStatus = "Awaiting Parts"; break;
                case "3": newStatus = "Ready for Pickup"; break;
            }

            if (newStatus == null)
            {
                Console.WriteLine("Invalid option. Status unchanged.");
                return;
            }

            db.UpdateStatus(ticket.TicketNumber, newStatus, techInput);
            Console.WriteLine("Status updated to: " + newStatus);
        }

        static void CustomerMenu(Database db)
        {
            Console.Write("Enter your Repair Ticket Number: ");
            string userInput = Console.ReadLine()?.Trim();
            RepairTicket ticket = string.IsNullOrEmpty(userInput) ? null : db.GetTicket(userInput);

            if (ticket == null)
            {
                Console.WriteLine("Ticket number not found.");
                return;
            }

            Console.WriteLine($"\nWelcome, {ticket.CustomerName}!");

            Console.WriteLine("Type 1 - to view repair status");
            Console.WriteLine("Type 2 - to view estimated cost");
            Console.WriteLine("Type 3 - to exit to main menu");

            Console.Write("Enter your option: ");

            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                switch (choice)
                {
                    case 1:
                        Console.WriteLine($"\n[Ticket: {ticket.TicketNumber}] Device: {ticket.DeviceModel} | Status: {ticket.Status}");
                        break;
                    case 2:
                        Console.WriteLine($"\n[Ticket: {ticket.TicketNumber}] Estimated Repair Cost: ${ticket.EstimatedCost:F2}");
                        break;
                    case 3:
                        Console.WriteLine("Logging out...");
                        break;
                    default:
                        Console.WriteLine("Incorrect input...");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
            }
        }
    }
}
