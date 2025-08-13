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
     * 
     * 
     * readonly                             instance varibale
     * readonly keyword                     No keyword
     * Initalization can be done            Initalization can be done during
     * during declaration and               declaration and can also in runtime in constructor or in method
     * also in run time but                 also 
     * only in constructor.
     * Value cannot be changed              Value can be changes.
     * When?                                when?
     * whenever  we require a field        whenever we require  a field for all the objects
     * for all the objects with            with different values but value is require to
     * different values but value          change in future then we will go for
     * doesnot required to change           instnace varables.
     * then we will go for                  ex:esal,sloc....
     * read only
     * ex:empno,empname,sid,sname.
     * 
     * readonly                             constant
     * readonly keyword                     const keyword
     * by default instance                  by default static 
     * readonly can be initalized at        constant can be initalized only at the time of declaration that is
     * the time of declaration as well      during design time cannot be initialized in run time.
     * as runtime that is in constructor.
     * readonly value will be differ        constant value will be same for all the objects.
     * from one object to another
     * object
     * 
     * 
     * instance varibale                    static varibales
     * no keyword                           static keyword
     * initalization is done in             for initalization is done in static constructor.
     * instance constructor
     * memory is allocating at the time     memory is allocating when class is loading.
     * of object is creating
     * value will be different              value is same for all the obejcts.
     * from one object to
     * another object
     * memory will be deallocated           memory will be deallocated when the class is unloading
     * when the object is
     * destroyed.
     * 
     * Instance method                      static method
     * no keyword                           static keyword
     * to access instance varibales         to access static varibales we use static methods.
     * we go for instance method
     * Purpose of instance method           purpose of static method is to change the static varibale values.
     * is to change the instance varibale
     * values.
     * instance method we have to invoke    static method we have to invoke with the help of class name.
     * by using object.
     * 
     * Instance constructor                 static constructor
     * No keyword                           static keyword
     * it can contain access                it cannot contain  access modifier
     * modifier
     * it can contain parameters            It cannot contain parameters.
     * Within instance constructor          Within static constructor we can initalize only 
     * we can initalize instance and        static varibales 
     * also static varibales.
     * when?                                when?
     * Instance constructor will invoke     static constructor will invoke when the class is loading.
     * when the object is creating 
     * with in a single class we can        with in a single class we can have 
     * have multiple instance               only one static constructor.
     * constructor.
     * 
     * Constructor                          Method
     * Constructor name same as             Method name will be user defined
     * class name.
     * It will conatain initalization       It will constain modification logic.
     * logic.
     * Constructor will invoke automa
     * tically.
     * If instance constructor at the    Method can be invoked  by programmer  according to the requirement.
     * time of creating object
     * and if it static at the  time
     * of loading class.
     * No return type                       Method can contain return types.
     * 
     * 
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
