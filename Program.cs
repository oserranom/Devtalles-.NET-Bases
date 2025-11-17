// See https://aka.ms/new-console-template for more information

using Bases.Fundamentals;

class Program
{
    static async Task Main()
    {
        // var laptop = new Product("Laptop", 1200);
        // System.Console.WriteLine(laptop.GetDescription());

        // var soporte = new ServiceProduct("Soporte técnico", 300, 30);
        // System.Console.WriteLine(soporte.GetDescription());

        // var productDto = ProductAdapter.ToDto(laptop);
        // System.Console.WriteLine($"{productDto.Name} - {productDto.Price}  - {productDto.Code}");

        //Inyección de dependencias:
        // ILabelService labelService = new LabelService();
        // var manager = new ProductManager(labelService);

        // var monitor = new Product("Monitor", 100);
        // var installation = new ServiceProduct("Instalación de monitor", 20, 30); 

        // manager.PrintLabel(monitor);
        // manager.PrintLabel(installation); 

        //Async methods
        var firstProduct = await new ProductRepository().GetProduct(1); 
        System.Console.WriteLine($"{firstProduct.Name} - {firstProduct.Price}");
    }
}