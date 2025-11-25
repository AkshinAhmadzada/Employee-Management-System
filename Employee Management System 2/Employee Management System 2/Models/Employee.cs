using Employee_Management_System_2.Exceptions;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_2.Models
{
    public class Employee : Person, IPrintable
    {
        public Position? Position { get; set; }

        private decimal? _salary;
        public decimal? Salary
        {
            get => _salary;
            set
            {
                if (value <= 0)
                    throw new InvalidSalaryException("Salary 0-dan böyük olmalıdır!");

                _salary = value;
            }
        }

        private string _department;
        public string Department
        {
            get => _department;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new NameEmptyException("Department boş ola bilməz!");

                if (value.Length < 5 || value.Length > 6)
                    throw new NameLengthException("Department 5–6 simvol olmalıdır!");

                _department = value;
            }
        }

        public DateTime HireDate { get; }
        public Contact WorkInfo { get; set; }

        public Employee(int id, string name, string department,
                        decimal salary, Position? pos, Contact workInfo)
            : base(id, name)
        {
            Department = department;
            Salary = salary;
            Position = pos;
            WorkInfo = workInfo;
            HireDate = DateTime.Now;
        }

        public override void PrintInfo()
        {
            Console.WriteLine("---- Employee Info ----");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Position: {Position?.ToString() ?? "N/A"}");
            Console.WriteLine($"Salary: {Salary?.ToString() ?? "N/A"}");
            Console.WriteLine($"Department: {Department}");
            Console.WriteLine($"Hire Date: {HireDate.ToShortDateString()}");
            Console.WriteLine($"Office: {WorkInfo.OfficeNumber}");
            Console.WriteLine($"Floor: {WorkInfo.Floor}");
            Console.WriteLine("------------------------");
        }
    }
}
