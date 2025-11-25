using Employee_Management_System_2.Models;
using Employee_Management_System_2.Services;
using Newtonsoft.Json;

namespace Employee_Management_System_2
{
    internal class Program
    {
        static void Main()
        {
            EmployeeService service = new();
            service.LoadFromFile();

            while (true)
            {
                Console.WriteLine("\n1. Add");
                Console.WriteLine("2. Remove");
                Console.WriteLine("3. Search");
                Console.WriteLine("4. Update");
                Console.WriteLine("5. List");
                Console.WriteLine("6. Sort");
                Console.WriteLine("7. Filter");
                Console.WriteLine("0. Exit");

                string choice = Console.ReadLine();

                try
                {
                    if (choice == "1")
                    {
                        Console.Write("ID: ");
                        int id = int.Parse(Console.ReadLine());

                        Console.Write("Name: ");
                        string name = Console.ReadLine();

                        Console.Write("Department: ");
                        string dp = Console.ReadLine();

                        Console.Write("Salary: ");
                        decimal salary = decimal.Parse(Console.ReadLine());

                        Console.Write("Office number: ");
                        string office = Console.ReadLine();

                        Console.Write("Floor: ");
                        int floor = int.Parse(Console.ReadLine());

                        var contact = new Contact(office, floor);

                        var emp = new Employee(id, name, dp, salary, Position.Junior, contact);

                        service.AddEmployee(emp);
                        service.SaveToFile();
                    }
                    else if (choice == "2")
                    {
                        Console.Write("ID: ");
                        int id = int.Parse(Console.ReadLine());

                        service.RemoveEmployee(id);
                        service.SaveToFile();
                    }
                    else if (choice == "5")
                    {
                        foreach (var e in service.ListEmployees())
                            e.PrintInfo();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Xəta: " + ex.Message);
                }
            }
        }
    }
}
