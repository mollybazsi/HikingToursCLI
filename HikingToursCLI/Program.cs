

const String Filepath = "..\\..\\..\\data\\tours.csv";

List<Tours> List = [];
using StreamReader reader = new(Filepath);
_ = reader.ReadLine();
while (!reader.EndOfStream) List.Add(new(reader.ReadLine()!));

Console.WriteLine($" Túrák száma: {List.Count()} db");
Console.WriteLine(" ");

var f2 = List.Sum(c => c.Letszam);
Console.WriteLine($" Összes résztvevő: {f2} fő");
Console.WriteLine(" ");

var f3 = List.OrderByDescending(c => c.Tav_km).ToList();
Console.WriteLine($" A leghosszabb túra: \n" +
    $"{f3[0].Nev} ({f3[0].Hegyseg}), {f3[0].Datum:yyyy.MM.dd}, {f3[0].Tav_km:0.0} km, {f3[0].Szint_m} m szint,W {f3[0].Letszam} fő, túravezető: {f3[0].Vezeto}");
Console.WriteLine(" ");

var f4 = List.Average(c => c.Tav_km);
Console.WriteLine($" Az átlagos táv: {f4:0.00} km");
Console.WriteLine(" ");

var f5 = List.Any(c => c.Letszam > 30);
if (f5)
{
    Console.WriteLine("Van olyan túra amelyen 30 főnél többen vettek részt");
}
else
{
    Console.WriteLine(" Nem volt olyan túra, amelyen 30 főnél többen vettek részt.");
}
Console.WriteLine(" ");

var f6 = List.Where(c => c.Tav_km <= 10).ToList();

foreach (var x in f6)
{
    Console.WriteLine($"{x.Hegyseg}: {x.Tav_km}");
}
Console.WriteLine(" ");

var f7 = List.GroupBy(c => c.Hegyseg).OrderByDescending(c => c.Count());

foreach (var x in f7)
{
    Console.WriteLine($"{x.Key}: {x.Count()} db");
}
Console.WriteLine(" ");

var f8 = List.GroupBy(c => c.Hegyseg).OrderByDescending(c => c.Sum(c => c.Letszam));

foreach (var x in f8)
{
    Console.WriteLine($"{x.Key}: {x.Sum(c => c.Letszam)} db");
}
Console.WriteLine(" ");

var f9 = List.GroupBy(c => c.Vezeto).OrderBy(c => c.Key);

foreach (var x in f9)
{
    var y = x.MaxBy(c => c.Tav_km);

    Console.WriteLine($"{x.Key} {y.Nev} ({y.Tav_km:0.0} km)");
}


