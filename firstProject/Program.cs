using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace firstProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the employee details:");

            Console.WriteLine("Enter employee ID:");
            int id = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter employee Name:");
            string Name = Console.ReadLine();
            Console.WriteLine("Enter employee Salary:");
            int Salary = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter employee department:");
            string dept = Console.ReadLine();

            Console.WriteLine("\nEmployee details are as follows :");
            Console.WriteLine($"employee ID : {id}");
            Console.WriteLine($"employee Name : {Name}");
            Console.WriteLine("employee salary: " + Salary);
            Console.WriteLine("employee department :" + dept);

            Console.ReadKey();
        }
    }
}
