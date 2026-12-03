using KonferenciaBerles;
using System.IO;

List<Teremberles> berlesek = new List<Teremberles>();
Console.WriteLine("Rögzített terembérlések:");
foreach (var sor in File.ReadAllLines("berlesek.txt").Skip(1))
{
    Teremberles peldany = new Teremberles(sor);
    berlesek.Add(peldany);
    Console.WriteLine(peldany);
}

Console.WriteLine("\nÖsszesített statisztika:");
Console.WriteLine($"Konferenciaközpont teljes bevétele: {berlesek.Sum(x=>x.FizetendoOsszeg())} Ft");
Console.WriteLine($"Legrövidebb bérlés: {berlesek.Min(x=>x.BereltOrak)} óra, leghosszabb bérlés: {berlesek.Max(x => x.BereltOrak)} óra");
Console.WriteLine($"Átlagos résztvevői létszám: {Math.Round(berlesek.Average(x=>x.ResztvevokSzama),1)} fő");
Console.WriteLine($"Legtöbbet fizető cég: {berlesek.MaxBy(x => x.FizetendoOsszeg()).CegNev} ({berlesek.Max(x => x.FizetendoOsszeg())} Ft)");