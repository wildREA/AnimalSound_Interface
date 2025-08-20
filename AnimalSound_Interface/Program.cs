namespace AnimalSound_Interface
{
    public interface IAnimal
    {
        string MakeSound();
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            IAnimal dog = new Dog();
            IAnimal cat = new Cat();
            IAnimal cow = new Cow();
            Console.WriteLine($"Dog: {dog.MakeSound()}");
            Console.WriteLine($"Cat: {cat.MakeSound()}");
            Console.WriteLine($"Cow: {cow.MakeSound()}");
        }
    }
}
