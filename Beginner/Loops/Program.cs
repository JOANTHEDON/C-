namespace Loops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            WhileLoop();
            DoWhileLoop();
            ForLoop();
            ForEachLoop();
        }
        static void WhileLoop() {
            int sum = 0;
            string input;
            Console.WriteLine("Number of Input :");
            input = Console.ReadLine();
            int noInp = Convert.ToInt32(input);
            int i = 0;
            while (i < noInp) {
                Console.Write("Enter Number :" + (i + 1));
                input = Console.ReadLine();

                sum += Convert.ToInt32(input);
                i++;
            }
            Console.WriteLine("Sum is "+sum);

        }

        static void DoWhileLoop() {
            int i = 0;
            do {
                Console.Write("It will load first time");
                i+=2;
            } while (i % 2 == 0);
        }
        static void ForLoop() {
            //int[][] arr = new int[3][];
            //int[][] arr1 = new int[3][];
            //string inp;
            //Console.WriteLine("Array Element 1");
            //for (int i = 0; i < 3; i++) {
            //    for (int j = 0; j < 3; j++) {
            //        Console.Write($"[{i}][{j}] = ");
            //        inp = Console.ReadLine();
            //        arr[i][j] = Convert.ToInt32(inp);
            //    }
            //}
            //Console.WriteLine("Array Element 2");
            //for (int i = 0; i < 3; i++) {
            //    for (int j = 0; j < 3; j++) {
            //        Console.WriteLine($"[{i}][{j}] = ");
            //        inp = Console.ReadLine();
            //        arr1[i][j] = Convert.ToInt32(inp);
            //    }
            //}

            //Console.WriteLine("Addition of Array");
            //for (int i = 0; i < 3; i++) {
            //    for (int j = 0; j < 3; j++) {
            //        arr[i][j] += arr1[i][j];
            //        Console.Write($"[{i}][{j}]:"+arr[i][j]);
            //    }
            //    Console.WriteLine();
            //}

            string[] nameArray = new string[] { 
                "Code Monkey",
                "Iron Man",
                "Black Widow",
                "Spider- Man"
            };

            for (int i = 0; i < nameArray.Length; i++) {
                Console.WriteLine(nameArray[i]);
            }

            List<string> list = new List<string>() {
                "Code Monkey",
                "Iron Man",
                "Black Widow",
                "Spider Man"
            };

            for (int i = 0; i < list.Count; i++)
                Console.WriteLine(list[i]);
        }

        static void ForEachLoop() {
           string[] name = new string[]{
               "Code Monkey",
               "Iron Man",
               "Black Widow",
               "Spider Man"
            };

            foreach (string name1 in name)
                Console.WriteLine(name1);

            List<string> data = new List<string>() {
                "Code Monkey",
                "Iron Man",
                "Black Widow",
                "Spider Man",
            };

            foreach (string name1 in data) {
                Console.WriteLine(name1);
            }
            
        }


    }
}
