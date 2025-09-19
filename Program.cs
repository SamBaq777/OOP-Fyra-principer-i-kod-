using System;

class Program
{
    static void Main(string[] args)
    {
        Bil samimsBil = new Bil();
        samimsBil.märke = "Bmw";
        samimsBil.färg = "Blå";
        Console.WriteLine(samimsBil.märke + " " + samimsBil.färg);

        Hund minHund = new Hund();
        minHund.Ljud();

        Person jag = new Person();
        jag.SättHemlighet("Jag gillar kod.");
        jag.VisaHemlighet();

        Swish betalning = new Swish();
        betalning.Betala();
    }
}
