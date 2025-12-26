using System;

namespace Task1;

public class Person
{
    private string _name {get;set;} = "";

    private string _adress {get;set;} = "";

    public Person(string name, string adress)
    {
        _name = name;
        _adress = adress;
    }

    public string GetName()
    {
        return _name;
    }

    public string GetAdress()
    {
        return _adress;
    }

    public void SetAdress(string adress)
    {
        _adress = adress;
    }

    public override string ToString()
    {
        return $"{_name}({_adress})";
    }
}
