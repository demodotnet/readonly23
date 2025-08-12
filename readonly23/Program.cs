using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace readonly23
{
    /*
     * to declare readonly we have to use readonly keyword.
     * by default readonly is a instance member.
     * readonly can be initalized at the time of declaration (design time) as
     * well as readonly can be inialized in runtime but only with
     * in the constructor but not with in the method.
     * 
     * read only value cannot be changed.
     * 
     * when we will go for readonly?
     * whenever we want to have a field for multiple objects with
     * different values but values should not be chaneed then we can
     * go for readonly field.
     */
    class Employee
    {
        readonly int eno;
        readonly string ename;
        double esal;
        internal Employee(int eno, string ename, double esal)
        {
            this.eno = eno;
            this.ename = ename;
            this.esal = esal;
            Console.WriteLine("Employee num is " + eno);
            Console.WriteLine("Employee name is "+ename);
            Console.WriteLine("Employee sal is "+esal); 
        }
        internal void Hike()
        {
            double incsal = esal * 10 / 100;
            Console.WriteLine("Incremented salary  "+incsal);
            esal = esal + incsal;
            Console.WriteLine("Updated salary is " + esal);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee obj = new Employee(101, "ABC", 25000);
            obj.Hike();


        }
    }
}
