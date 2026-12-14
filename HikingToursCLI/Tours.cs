using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;


class Tours
{
    public string Nev { get; set; }
    public string Hegyseg { get; set; }
    public DateTime Datum { get; set; }
    public double Tav_km { get; set; }
    public int Szint_m { get; set; }
    public int Letszam { get; set; }
    public string Vezeto { get; set; }

    public Tours(string line)
    {
        string[] List = line.Split(',');
        Nev = List[0];
        Hegyseg = List[1];
        Datum = DateTime.Parse(List[2], CultureInfo.InvariantCulture);
        Tav_km = double.Parse(List[3], CultureInfo.InvariantCulture);
        Szint_m = int.Parse(List[4]);
        Letszam = int.Parse(List[5]);
        Vezeto = List[6];
    }

    public override string ToString()
    {
        return $"{Nev} ({Hegyseg}), {Datum:yyyy.MM.dd}, {Tav_km:0.0}km, {Szint_m}m, {Letszam}fő, {Vezeto}";
    }

}


