using WellnessSzalloda;

string[] sorok = File.ReadAllLines("foglalasok.txt");
List<Foglalas> soroklista = new List<Foglalas>();

foreach(string sor in sorok)
{
    soroklista.Add(sor);
}
Console.WriteLine("Adatok beolvasása a foglalasok.txt fájlból...");
Console.WriteLine("Rögzített szállodai foglalások:");
foreach(Foglalas kiir in soroklista)
{
    Console.WriteLine(kiir);
}
Console.WriteLine("Összesített statisztika:");
Console.WriteLine($"Szálloda teljes bevétele: {} Ft");
