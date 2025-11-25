using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_2.Exceptions
{
    public class DuplicateEmployeeException : Exception
    {
        public DuplicateEmployeeException(string msg) : base(msg) { }
    }
}
