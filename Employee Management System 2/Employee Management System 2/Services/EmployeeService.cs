using Employee_Management_System_2.Exceptions;
using Employee_Management_System_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Newtonsoft.Json;
using System.IO;

namespace Employee_Management_System_2.Services
{
    public class EmployeeService
    {
        private List<Employee> employees = new();
        private string filePath = "Data/employees.json";

        // Add
        public void AddEmployee(Employee emp)
        {
            if (employees.Any(x => x.Id == emp.Id))
                throw new DuplicateEmployeeException("ID artıq mövcuddur!");

            employees.Add(emp);
        }

        // Remove
        public void RemoveEmployee(int id)
        {
            var emp = employees.FirstOrDefault(x => x.Id == id);
            if (emp == null)
                throw new EmployeeNotFoundException("Employee tapılmadı!");

            employees.Remove(emp);
        }

        // Search
        public Employee SearchEmployee(string name)
        {
            return employees.FirstOrDefault(x => x.Name.ToLower().Contains(name.ToLower()));
        }

        // Update simple version
        public void UpdateEmployee(int id, string newName)
        {
            var emp = employees.FirstOrDefault(x => x.Id == id);

            if (emp == null)
                throw new EmployeeNotFoundException("Employee tapılmadı!");

            emp.Name = newName;
        }

        // List
        public List<Employee> ListEmployees()
        {
            return employees;
        }

        // Sort
        public List<Employee> SortEmployees(string type)
        {
            return type switch
            {
                "id" => employees.OrderBy(x => x.Id).ToList(),
                "name" => employees.OrderBy(x => x.Name).ToList(),
                "date" => employees.OrderBy(x => x.HireDate).ToList(),
                "salary" => employees.OrderBy(x => x.Salary).ToList(),
                _ => employees
            };
        }

        // Filter
        public List<Employee> FilterEmployees(string name, decimal min, decimal max)
        {
            return employees
                .Where(x => x.Name.ToLower().Contains(name.ToLower())
                    && x.Salary >= min
                    && x.Salary <= max)
                .ToList();
        }

        // Save
        public void SaveToFile()
        {
            File.WriteAllText(filePath, JsonConvert.SerializeObject(employees, Newtonsoft.Json.Formatting.Indented));
        }

        // Load
        public void LoadFromFile()
        {
            if (!File.Exists(filePath))
            {
                employees = new List<Employee>();
                return;
            }

            try
            {
                string data = File.ReadAllText(filePath);
                employees = JsonConvert.DeserializeObject<List<Employee>>(data);
            }
            catch
            {
                throw new System.IO.FileLoadException("File oxunmadı!");
            }
        }
    }
}
