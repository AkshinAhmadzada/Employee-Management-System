using Employee_Management_System_2.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_2.Models
{
    public struct Contact
    {
        public string OfficeNumber { get; set; }
        public int Floor { get; set; }

        public Contact(string officeNumber, int floor)
        {
            if (string.IsNullOrWhiteSpace(officeNumber))
                throw new InvalidWorkInfoException("Office number boş ola bilməz!");

            if (floor <= 0)
                throw new InvalidWorkInfoException("Floor 0-dan böyük olmalıdır!");

            OfficeNumber = officeNumber;
            Floor = floor;
        }
    }
}
