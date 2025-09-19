public class Djur
{
    public virtual void Ljud()
    {
        Console.WriteLine("Djur gör ljud.");
    }
}

public class Hund : Djur
{
    public override void Ljud()
    {
        Console.WriteLine("Voff!");
    }
}
