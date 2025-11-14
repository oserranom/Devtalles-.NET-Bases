namespace Bases.Fundamentals;

public class Product : IProduct
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public decimal Price { get; set; }
    public bool IsAvaliable {get; set;}
    public DateTime CreatedAt {get; set;}
    public Guid UniqueCode {get; set;}

    public Product (string name, decimal price)
    {
        Name = name;
        Price = price;
        CreatedAt = DateTime.Now;
        UniqueCode = Guid.NewGuid();
    }

    public void ApplyDiscount (decimal percentage)
    {
        var discountAmount = Price * (percentage/100);
        Price -= discountAmount; 
    }

    public virtual string GetDescription()
    {
        return $"{Name} - {Price:C}";
    }

}

class ServiceProduct : Product
{
    public int DurationDays {get; set;}

    //con base() llamamos al constructo super
    public ServiceProduct(string name, decimal price, int duration) : base(name, price)
    {
        DurationDays = duration;
    }

    public override string GetDescription()
    {
        return $"{base.GetDescription()} - Duración: {DurationDays}";
    }
}