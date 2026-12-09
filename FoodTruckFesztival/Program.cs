using FoodTruckFesztival;
List<Kiallito> kocsi = new List<Kiallito>();
foreach (var sor in File.ReadAllLines("kiallitok.txt").Skip(1))
{
    kocsi.Add(new Kiallito(sor));
}
