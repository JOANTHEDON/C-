namespace Class
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student stud = new Student();
            stud.SetData();
            stud.GetData();
        }
    }

    class Student {
        int rollNo;
        string name,div;
        int noOfSubjects;
        int[] subject = new int[5];
        int total=0;
        public void SetData() {
            Console.Write("Enter Roll No :");
            rollNo = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Name :");
            name = Console.ReadLine();
            Console.Write("Enter Division :");
            div = Console.ReadLine();
            Console.Write("Enter Number of Subjects");
            int i = 0;
            noOfSubjects = Convert.ToInt32(Console.ReadLine());
            while (i<noOfSubjects){
                Console.Write("Subject " + (i + 1));
                subject[i] = Convert.ToInt32(Console.ReadLine());
                i++;
            }
        }

        public void GetData() {
            Console.WriteLine("Roll No :"+rollNo);
            Console.WriteLine("Name :"+name);
            Console.WriteLine("Division :"+div);
            for (int i = 0; i < noOfSubjects; i++) {
                Console.WriteLine($"Subject {i+1} {subject[i]}");
                total += subject[i];
            }
            Console.WriteLine("Total " + total);

        }

        public Student() {
            Console.WriteLine("This is Constructor we can use this to initialize the vlue so that we can use it");
            Console.WriteLine("It does not need any return type it is automatically called");
        }
        ~Student() {
            Console.WriteLine("This is Distructor here all value will be clearned and Memeory will be freed");
            Console.WriteLine("It does not need any return type it is automatically called");
            Console.WriteLine("It will be called at last of Code");
        }


    }
}
