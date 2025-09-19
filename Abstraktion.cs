public abstract class Betalning
{
    public abstract void Betala();
}

public class Swish : Betalning
{
    public override void Betala()
    {
        Console.WriteLine("Betalar med Swish.");
    }
}
