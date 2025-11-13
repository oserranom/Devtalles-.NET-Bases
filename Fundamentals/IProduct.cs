namespace Bases.Fundamentals;

public interface IProduct
{
    void ApplyDiscount(decimal percentage);
    string GetDescription();
}
//Con esta interface forzamos un contrato con los métodos que debe tener la class Program; 