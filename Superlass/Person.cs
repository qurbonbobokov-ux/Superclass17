using System;

namespace Superlass;

public class Person
{
    private string Name{get;set;} =" ";
    private string Address{get;set;}= " ";


    public Person(string name,string address)
    {
        Name=name;
        Address=address;
    }
    public string GetName()
    {
        return Name;
    }
    public string GetAddress()
    {
        return Address;
    }
    public void SetAddress(string address)
    {
        Address=address;
    }
    public override string ToString()
    {
        return $"{Name}({Address})";
    }
}
