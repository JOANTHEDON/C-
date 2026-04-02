// See https://aka.ms/new-console-template for more information
int a=10, b=30, c=30;
if (a > b && a > c) {
    Console.WriteLine("Greater Number is " + a);
} else if (b > a && b > c)
    Console.WriteLine("Greater Number is " + b);
else if (c > b && c > a)
    Console.WriteLine("Greater Number is " + c);
else
    Console.WriteLine("All Number are Same " + c);