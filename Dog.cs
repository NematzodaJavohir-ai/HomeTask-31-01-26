using System;

namespace _Hometask_31_01_26;

public class Dog
{
 private string? _name;
 private string? _breed;
 private int _age;

 public Dog(string name,string breed,int age)
    {
        _name=name;
        _breed=breed;
        _age=age;
    }
    public void GetInFO()
    {
        Console.WriteLine($"Name--{_name}");
        Console.WriteLine($"Breed--{_breed}");
        Console.WriteLine($"Age--{_age}");
    }
}
