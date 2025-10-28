using System;
using System.Collections.Generic;
using EntityService; // Required reference to EntityService

namespace Menu
{
    public class Menu
    {
        private readonly CircleService _circleService;

        public Menu(CircleService circleService)
        {
            _circleService = circleService;
        }

        public void MainMenu()
        {
            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("--- CIRCLE MANAGEMENT SYSTEM ---");
                Console.WriteLine("1. Show all circles");
                Console.WriteLine("2. Add new circle");
                Console.WriteLine("3. Save changes to file");
                Console.WriteLine("4. Scale circle radius");
                Console.WriteLine("5. Delete circle");
                Console.WriteLine("9. Exit");
                Console.Write("Your choice: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            ShowAllCircles();
                            break;
                        case "2":
                            AddNewCircle();
                            break;
                        case "3":
                            SaveChanges();
                            break;
                        case "4":
                            ScaleCircle();
                            break;
                        case "5":
                            RemoveCircle();
                            break;
                        case "9":
                            running = false;
                            break;
                        default:
                            Console.WriteLine("Unknown command.");
                            System.Threading.Thread.Sleep(1000);
                            break;
                    }
                }
                catch (CircleServiceException ex) // Catching BLL errors
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"BUSINESS LOGIC ERROR: {ex.Message}");
                    Console.ResetColor();
                    Console.WriteLine("\nPress Enter to continue...");
                    Console.ReadLine();
                }
                catch (Exception ex) // Catching all other errors (e.g. DAL)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"CRITICAL ERROR: {ex.Message}");
                    Console.ResetColor();
                    Console.WriteLine("\nPress Enter to continue...");
                    Console.ReadLine();
                }
            }
        }

        private void ShowAllCircles()
        {
            Console.WriteLine("--- List of all circles ---");
            var circles = _circleService.GetAllCircles();
            int count = 0;
            foreach (var circle in circles)
            {
                Console.WriteLine(circle);
                count++;
            }
            if (count == 0)
            {
                Console.WriteLine("Circle list is empty.");
            }

            Console.WriteLine("\nPress Enter to return to menu...");
            Console.ReadLine();
        }

        private void AddNewCircle()
        {
            Console.WriteLine("--- Adding new circle ---");

            try
            {
                Console.Write("Fill color: ");
                string fillColor = Console.ReadLine();

                Console.Write("Border color: ");
                string borderColor = Console.ReadLine();

                Console.Write("Radius: ");
                double radius = double.Parse(Console.ReadLine());

                var newCircle = new CircleModel
                {
                    FillColor = fillColor,
                    BorderColor = borderColor,
                    Radius = radius
                };

                _circleService.AddNewCircle(newCircle);

                Console.WriteLine("Circle successfully added (to memory).");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Invalid number format for radius.");
            }

            System.Threading.Thread.Sleep(1500);
        }

        private void SaveChanges()
        {
            Console.WriteLine("Saving changes to file...");
            _circleService.SaveChanges();
            Console.WriteLine("Successfully saved!");
            System.Threading.Thread.Sleep(1500);
        }

        private void ScaleCircle()
        {
            Console.WriteLine("--- Scale circle radius ---");
            Console.Write("Enter circle ID to scale: ");
            if (!Guid.TryParse(Console.ReadLine(), out Guid id))
            {
                Console.WriteLine("Invalid ID format.");
                System.Threading.Thread.Sleep(1500);
                return;
            }

            Console.Write("Enter scale factor (e.g., 1.5 for 50% increase): ");
            if (!double.TryParse(Console.ReadLine(), out double scaleFactor))
            {
                Console.WriteLine("Invalid scale factor format.");
                System.Threading.Thread.Sleep(1500);
                return;
            }

            _circleService.ScaleCircle(id, scaleFactor);
            Console.WriteLine("Circle scaled (in memory). Don't forget to save!");
            System.Threading.Thread.Sleep(2000);
        }

        private void RemoveCircle()
        {
            Console.WriteLine("--- Delete circle ---");
            Console.Write("Enter circle ID to delete: ");
            if (!Guid.TryParse(Console.ReadLine(), out Guid id))
            {
                Console.WriteLine("Invalid ID format.");
                System.Threading.Thread.Sleep(1500);
                return;
            }

            _circleService.RemoveCircle(id);
            Console.WriteLine("Circle deleted (from memory). Don't forget to save!");
            System.Threading.Thread.Sleep(2000);
        }
    }
}