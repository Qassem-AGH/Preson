using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Preson
{
    public class Student : Person
    {
        public string StudentID;

        public void PrintStudentInfo()
        {
            Console.WriteLine($"Namn: {Name}");
            Console.WriteLine($"Ålder: {Age}");
            Console.WriteLine($"Student-ID: {StudentID}");

        }
    }
}
