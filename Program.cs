namespace Preson
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();
            student = new Student()
            {
                Name = "Sara",
                Age = 22,
                StudentID = "STU12345"

            };

            student.PrintStudentInfo();
        }
    }
}
