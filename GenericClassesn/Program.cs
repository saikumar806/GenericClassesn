using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericClassesn
{
    /*
     * Generi classes are classes that can operate with any data type.
     * When we implement generics as a class level which can be used to create objects of different types.
     * Syntax:
     * class <classname><T>
     * {
     * generic function
     * non generic function
     * }
     * In case of generic class at the time of object creation we can specify the type of the object we will
     * decide the type of the object is called as generic object.
     * we cannot create an object of generic class without specifying the type.
     * or we cannot create a normal object of generic class.
     * using generic object we can invoke generic function and non-generic function.
     * syntax for creating generic object:
     * <classname><T> obj = new <classname><T>();
     * Example:
     * 
     */
    class myclass<T>
    {
        T a;
        internal myclass(T a)
        {
            this.a = a;
        }
        internal void display()
        {
            Console.WriteLine("The value of a is: " + a);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass<int> obj1 = new myclass<int>(10);
            obj1.display();
            myclass<string> obj2 = new myclass<string>("Hello");
            obj2.display();
            myclass<double> obj3 = new myclass<double>(10.25);
            obj3.display();
        }
    }
}
