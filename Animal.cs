namespace exam3;

public abstract class Animal
{
    private string Name;

    public Animal(string name)
    {
        Name = name;
    }

    public abstract void Greets();
}
