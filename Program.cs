// See https://aka.ms/new-console-template for more information

using Bases.Fundamentals;

class Program
{
    static void Main()
    {
        var laptop = new Product("Laptop", 1200);
        System.Console.WriteLine(laptop.GetDescription());

        var soporte = new ServiceProduct("Soporte técnico", 300, 30);
        System.Console.WriteLine(soporte.GetDescription());
    }
}