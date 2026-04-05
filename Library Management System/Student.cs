using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public class Student : User
    {
        public override int CalculateReturnDate() => 7;
        public override int MaxBooksAllowed => 3;

    }
}
