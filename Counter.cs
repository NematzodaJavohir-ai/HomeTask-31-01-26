using System;

namespace _Hometask_31_01_26;

public class Counter
{
  private int _value;
  public Counter(int initialvalue)
    {
        if (initialvalue < 0)
        {
            _value=0;
        }
        else
        {
            _value=initialvalue;
        }
    }
    public void Decrement()
    {
        if (_value > 0)
        {
            _value-=1;
        }
    }
    public void Reset()
    {
        _value = 0;
    }
    public void PrintValue()
    {
        Console.WriteLine(_value);
    }
}
