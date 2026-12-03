using KonferenciaBerles;
using System.IO;

List<Teremberles> berlesek = new List<Teremberles>();

foreach (var sor in File.ReadAllLines("berlesek.txt").Skip(1))
{
    Teremberles peldany = new Teremberles(sor);
    berlesek.Add(peldany);
}