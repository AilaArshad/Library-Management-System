using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public class Teacher : User
    {
        public override int CalculateReturnDate() => 90;

        public override int MaxBooksAllowed => 10;
    }
}
