public class Person
{
    private string hemlighet;

    public void SättHemlighet(string text)
    {
        hemlighet = text;
    }

    public void VisaHemlighet()
    {
        Console.WriteLine(hemlighet);
    }
}
