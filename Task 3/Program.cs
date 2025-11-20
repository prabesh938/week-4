using System;

class Program
{
    static void Main(string[] args)
    {
        ParameterDemo demo = new ParameterDemo();

        int value = 5;
        demo.Increase(ref value);
        Console.WriteLine("Value after Increase: " + value);

        string myName;
        demo.GetFullName(out myName);
        Console.WriteLine("Full Name: " + myName);

        int sum = demo.SumAll(5, 10, 15, 20);
        Console.WriteLine("Sum of All Numbers: " + sum);
    }
}