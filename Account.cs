using System;

namespace _Hometask_31_01_26;

public class Account
{
    private string _name {get; set;}
   public decimal _balance{get; private set;}
   public Account( string name ,decimal balance)
    {
        _name=name;
        _balance=balance;
    }
   public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            _balance+=amount;
        }
        else
        {
            Console.WriteLine("Suma ne dolzhe bit polozhitelnim");
        }
    }
    public void GetMoney(decimal amount)
    {
        if (_balance > amount)
        {
            _balance-=amount;

        }
        else
        {
            Console.WriteLine("Nedastatocno sredstv");
        }
    }
    public override string ToString()
    {
        return $"{_name} Balance :{_balance}";
    }
}
