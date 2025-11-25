using Employee_Management_System_2.Exceptions;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_2.Models
{
    public abstract class Person
    {
        public int Id { get; }
        private string _name;
        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new NameEmptyException("Name boş ola bilməz!");

                if (value.Length < 3 || value.Length > 25)
                    throw new NameLengthException("Name 3–25 simvol olmalıdır!");

                _name = value;
            }
        }

        public Person(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public abstract void PrintInfo();
    }
}
