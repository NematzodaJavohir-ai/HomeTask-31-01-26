using System;

namespace _Hometask_31_01_26;

public class Product
{
  public string? name;
  public double price;
  public int quantity;
  public Product(string name,double price, int q)
    {
        this.name=name;
        this.price=price;
        quantity=q;
    }
    public void GetInfo()
    {
        Console.WriteLine($"{name}:  price: {price} quantity: {quantity}");
    }
}
