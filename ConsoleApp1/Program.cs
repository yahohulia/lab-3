using System;
using System.IO;
using Entity;
using EntityContext;
using EntityService;
using Menu;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
          AppContext.SetSwitch("System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization", true);

          Console.WriteLine("=== CIRCLE SERIALIZATION DEMO ===");
          Console.WriteLine("Choose serialization type:");
          Console.WriteLine("1. JSON");
          Console.WriteLine("2. XML");
          Console.WriteLine("3. Binary (.dat)");
          Console.Write("Your choice: ");

          string choice = Console.ReadLine();
          string filePath;
          DataProvider<Circle> provider;

          string myFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "Data");

          switch (choice)
          {
              case "2":
                  filePath = Path.Combine(myFolderPath, "circles.xml");
                  provider = new XmlDataProvider<Circle>();
                  Console.WriteLine("XML storage selected.");
                  break;
              case "3":
                  filePath = Path.Combine(myFolderPath, "circles.dat");
                  provider = new BinaryDataProvider<Circle>();
                  Console.WriteLine("Binary storage selected.");
                  break;
              case "1":
              default:
                  filePath = Path.Combine(myFolderPath, "circles.json");
                  provider = new JsonProvider<Circle>();
                  Console.WriteLine("JSON storage selected.");
                  break;
          }

          try
          {
              var context = new EntityContext<Circle>(filePath, provider);

              var service = new CircleService(context);

              var menu = new Menu.Menu(service);

              menu.MainMenu();
          }
          catch (Exception ex)
          {
              Console.ForegroundColor = ConsoleColor.Red;
              Console.WriteLine("\nError occurred:");
              Console.WriteLine(ex.Message);
              Console.ResetColor();
              Console.WriteLine("\nPress Enter to exit...");
              Console.ReadLine();
          }
      }
  }
}