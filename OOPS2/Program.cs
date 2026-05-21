using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS2
{
    class student
    {
        int sid;
        string sname;
        public student(int sid, string sname)
        {
            this.sid = sid;
            this.sname = sname;
        }
        public void Display()
        {
            Console.WriteLine("student id is:" + sid);
            Console.WriteLine("student name is:" + sname);
            Console.WriteLine("-----New changes made  ------");
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter number of students");
            int n = Convert.ToInt32(Console.ReadLine());
            student[] students = new student[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("\n Enter student details");
                Console.WriteLine("Enter student id");
                int id = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter student name");
                string name = Console.ReadLine();
                students[i] = new student(id, name);
            }
            Console.WriteLine("student details are");
            for (int i = 0; i < students.Length; i++)
            {
                students[i].Display();

            }
        }
    }
}