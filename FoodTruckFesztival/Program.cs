using FoodTruckFesztival;
using System.Reflection.Emit;
List<Kiallito> kocsi = new List<Kiallito>();
foreach (var sor in File.ReadAllLines("kiallitok.txt").Skip(1))
{
    kocsi.Add(new Kiallito(sor));
}
Console.WriteLine("Rögzített kiállítók:");
foreach (var sor in kocsi)
{
    Console.WriteLine(sor);
}
Console.WriteLine("\nÖsszesített statisztika:");
Console.WriteLine($"Fesztivál teljes bevétele: {kocsi.Sum(a=>a.FizetendoOsszeg())} Ft");
Console.WriteLine($"Legkisebb alapterület: {kocsi.Min(a=>a.AlapTeruletNm)} nm, legnagyobb alapterület: {kocsi.Max(a => a.AlapTeruletNm)} nm");
Console.WriteLine($"Átlagos alapterület: {kocsi.Average(a=>a.AlapTeruletNm):f1} nm");
var leg = kocsi.MaxBy(a => a.FizetendoOsszeg());
Console.WriteLine($"Legtöbbet fizető kiállító: {leg.FurgonNev} ({leg.FizetendoOsszeg()} Ft)");
Console.WriteLine($"Áramigényes kiállítók száma: {kocsi.Count(a=>a.Aramigeny)} db");
Console.WriteLine("\nHAMBURGER kategóriájú kiállítók:");
foreach (var sor in kocsi.Where(a=>a.Kategoria=="HAMBURGER"))
{
    Console.WriteLine($"{sor.FurgonNev} ({sor.FoglaltNapok} nap)");
}
Console.WriteLine("\nEldöntés:");
Console.WriteLine($"Volt 140 000 Ft feletti helypénz: {(kocsi.Max(a=>a.FizetendoOsszeg()>=140000) ? "igen" : "nem")}");
Console.WriteLine("\nTop 3 legnagyobb alapterületű kiállító:");
int i = 0;
var top3 = kocsi.OrderByDescending(a => a.AlapTeruletNm).Take(3);
foreach (var sor in top3)
{
    i++;
    Console.WriteLine($"{i}. {sor.FurgonNev} - {sor.AlapTeruletNm} nm");
}
