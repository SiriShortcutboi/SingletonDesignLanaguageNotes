using System;
using System.Data.Common;

public class Program
{
	public static void Main()
	{
        //Design Patterns - Organize!!! 
        //Singleton - only one instance of the class
        //Manager, gamemanager, logger, email system, Main
        // 
    
    var animal = AnimalFactory.GetAnimal("dog");
    animal.Speak();

	}
}

public class AnimalFactory
{
    public interface IAnimal GetAnimal (string species) 
    // is this part backwards and without a :colon: ???
    {
        if(species == "dog")
        {
            return new Dog();
        }
        else if (species == "cat")
        {
            return new Cat();
        }

        throw new ArgumentException("Invalid type");
    }

}
public interface IAnimal
{
    public void Speak();
}
public class Dog: IAnimal
{
    public void Speak() => Console.WriteLine("woof");

    //public void Speak() //this is a more^ fleshed out way to write this same expression bodied method
    //{
    //    Console.Writeline("Woof");
    //}
}
public class Cat : IAnimal
{
    public void Speak() => Console.WriteLine("meow");
}
