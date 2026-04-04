using Microsoft.Win32.SafeHandles;

namespace ArrayAndList
{
    internal class Program
    {
        static void Main(string[] args){
            //SingleDimentionalArray();
            //WorkingList();
            //string name = "saad";
            Console.WriteLine(Disemvowel("This website is for losers LOL!"));
        }
        static void WorkingList() {
            List<int> numberList1 = new List<int>();
            List<int> numberList2 = new List<int>();
            string inp;
            for (int i = 0; i < 3; i++) {
                Console.Write($"Element [{i}] =");
                inp = Console.ReadLine();
                numberList1.Add(Convert.ToInt32(inp));
                Console.WriteLine($"Element [{i}] =");
                inp = Console.ReadLine();
                numberList2.Add(Convert.ToInt32(inp));
            }

            for (int i = 0; i < 3; i++) {
                numberList1[i] += numberList2[i];
                Console.WriteLine($"Element [{i}] = {numberList1[i]}");
            }
        }

        static string Disemvowel(string str) {
            string newStr="";

            for (int i = 0; i < str.Length; i++) {
                if (str[i] == 'a' || str[i] == 'e' || str[i] == 'i' || str[i] == 'o' || str[i] == 'u' || str[i] == 'A' || str[i] =='E' || str[i]=='I' || str[i]=='O' || str[i]=='U'
                    ) {
                    continue;
                }
                newStr+=str[i];

            }
            return newStr;

        }
        static void SingleDimentionalArray() {
            int[] arr = {1,2,3,4,};
            Console.WriteLine(arr[0]);
            int[] arr1 = new int[3];
            int[] arr2 = new int[3];
            
            Console.WriteLine("Enter Element");
            string inp;
            for (int i = 0; i < 3; i++) {
                Console.Write($"Element [{i}]=");
                inp = Console.ReadLine();

                arr1[i] = Convert.ToInt32(inp);

                Console.Write($"Element [{i}]=");
                inp = Console.ReadLine();

                arr2[i] = Convert.ToInt32(inp);
            }

            for (int i = 0; i < 3; i++) {
                arr1[i] += arr2[i];
                Console.Write($"[{arr1[i]}]");

            }
        }
    }
}
