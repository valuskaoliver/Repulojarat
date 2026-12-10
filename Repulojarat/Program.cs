using Repulojarat;

List<Jarat> jaratok = new List<Jarat>();

if (File.Exists("jaratok.txt"))
{
    foreach(string sor in File.ReadAllLines("jaratok.txt"))
    {
        if (!string.IsNullOrWhiteSpace(sor))
        {
            Jarat jarat = new Jarat(sor);
            jaratok.Add(jarat);
            Console.WriteLine(jarat);
        }
    }
}
int osszUtas = jaratok.Sum(j => j.EladottJegyek);
double atlagAr = jaratok.Average(j => j.Jegyar);
int legrovidebb = jaratok.Min(j => j.TavolsagKm);
int legdragabb = jaratok.Max(j => j.Jegyar);
int Wizzdb = jaratok.Count(j => j.Legitarsasag == "Wizz Air");
bool vanHosszu = jaratok.Any(j => j.TavolsagKm > 3000);

Console.WriteLine($"Összes utas száma: {osszUtas}");
Console.WriteLine($"Átlagos jegyár: {atlagAr}");
Console.WriteLine($"Legrövidebb repülési távolság: {legrovidebb}");
Console.WriteLine($"Legmagasabb jegyár: {legdragabb}");
Console.WriteLine($"Wizz Air járatok száma:{Wizzdb}");
Console.WriteLine($"Van 3000 km-nél távolabbi járat? {(vanHosszu ? "Igen" : "Nem")}");

Console.WriteLine("Kérem adja meg a légitársaság nevét:");
string keresettLegitarsasag = Console.ReadLine();

bool talalat = false;
foreach (var jarat in jaratok)
{
    if (jarat.LegitarsasagEgyezik(keresettLegitarsasag))
    {
        Console.WriteLine($"{jarat} Teljes jegybevétel: {jarat.OsszesBevetel():N0} Ft");
        talalat = true;
    }
}
if (!talalat)
{
    Console.WriteLine("Nem található ilyen légitársaság.");
}
List<string> fapadosJaratok = new List<string>();

foreach (var jarat in jaratok)
{
    if (jarat.Jegyar < 30000)
    {
        fapadosJaratok.Add(jarat.ToString());
    }
}

File.WriteAllLines("fapados_jaratok.txt", fapadosJaratok);

Console.WriteLine($"Sikeresen elmentve {fapadosJaratok.Count} db 30000 FT alatti járat a 'fapados_jaratok.txt' fájlba.");