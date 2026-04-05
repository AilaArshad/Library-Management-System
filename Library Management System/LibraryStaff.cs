using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public class LibraryStaff : User
    {
        public override int CalculateReturnDate() => 21;

        public override int MaxBooksAllowed => 5;

    }
}
