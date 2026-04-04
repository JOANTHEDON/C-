using System.Runtime.CompilerServices;

namespace Static
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StaticClass.rollNo = 29;
            StaticClass.name = "Saad";
            StaticClass.Display();

            NonStaticClass nonStatic = new NonStaticClass();
            NonStaticClass.rollNo = 29;
            NonStaticClass.Display();
        }
        class NonStaticClass {
            public static int rollNo;
            public static void Display() {
                Console.WriteLine("Roll No : " + rollNo);
            }
        }
        static class StaticClass {

            public static int rollNo;
            public static string name;
            
            static StaticClass() {
                Console.WriteLine("Everything in Static class is static\n this is constructor in static class");
            }

            public static void Display() {
                Console.WriteLine("Roll No : " + rollNo);  
                Console.WriteLine("Name : " + name);
            }
        }
    }
}
