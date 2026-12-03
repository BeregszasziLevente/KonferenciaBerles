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

List<Teremberles> Kave = berlesek.Where(x => x.KaveSzunet).ToList();
Console.WriteLine($"Kávészünetes bérlések száma: {Kave.LongCount()} db");

Console.WriteLine("\nNAGYTEREM bérlések");
List<Teremberles> nagyterem = berlesek.Where(x => x.TeremTipus == "NAGYTEREM").ToList();
foreach (var sor in nagyterem)
{
    Console.WriteLine($"{sor.CegNev} ({sor.ResztvevokSzama})");
}

Console.WriteLine("\nEldöntés");
if(berlesek.Any(x=>x.FizetendoOsszeg()>300000)) Console.WriteLine("Volt 300 000 Ft feletti bérlés: Igen");
else Console.WriteLine("Volt 300 000 Ft feletti bérlés: Nem");

Console.WriteLine("\nTop 3 legnagyobb létszámú rendezvény:");
List<Teremberles> top3 = berlesek.OrderByDescending(x => x.ResztvevokSzama).Take(3).ToList();
int szam = 1;
foreach (var sor in top3)
{
    Console.WriteLine($"{szam}. {sor.CegNev} - {sor.ResztvevokSzama} fő");
}