namespace Functions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            findEven();
            string takeInp = Console.ReadLine();
            int val = Convert.ToInt32(takeInp);
            findOdd(val);

            Console.WriteLine(findGreater());
        }

        static void findEven() {
            Console.Write("Enter Number :");
            string takeInp = Console.ReadLine();
            int a = Convert.ToInt32(takeInp);


            if (a % 2 == 0)
                Console.WriteLine("Even " + a);
            else
                Console.WriteLine("Odd " + a); 
        }

        static void findOdd(int a) {
            if (a % 2 == 0)
                Console.WriteLine("Even Number " + a);
            else
                Console.WriteLine("Odd Number "+a);
        }

        static int findGreater() {
            string input;
            int a, b;
            Console.Write("Enter Number 1:");
            input = Console.ReadLine();
            a = Convert.ToInt32(input);
            Console.Write("Enter Number 2:");
            input = Console.ReadLine();
            b = Convert.ToInt32(input);

            if (a > b)
                return a;
            return b;
            
        }
    }
}
