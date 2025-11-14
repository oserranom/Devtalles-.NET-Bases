using Bases.Fundamentals;

public class ProductAdapter
{
    public static ProductDto ToDto(Product product)
    {
        return new ProductDto
        {
            Name = product.Name ?? "Sin nombre",
            Price = product.Price,
            Code = $"P-{product.Id}-{product.UniqueCode.ToString().Substring(0, 8)}"
        };
    } 
}


//Esta clase funciona como un adaptador (patrón adapter) a la clase Product DTO para comicar la cass Program con la class ProductDto