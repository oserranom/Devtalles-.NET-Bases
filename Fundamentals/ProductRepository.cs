using Bases.Fundamentals;

public class ProductRepository
{
    //Aquí simulamos una consulta a una BBDD o un llamado a API
    public async Task<Product> GetProduct(int id)
    {   
        System.Console.WriteLine("Buscando producto...");
        await Task.Delay(1500);
        return new Product("Producto simulado", 500); 
    }
}