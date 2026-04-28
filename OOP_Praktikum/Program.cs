using OOP_Praktikum;
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<IKujund> kujundid = new List<IKujund>();

        while (true)
        {
            Console.WriteLine("\n=== GEOOMEETRILISED KUJUNDID ===");
            Console.WriteLine("1 - Ruut");
            Console.WriteLine("2 - Ring");
            Console.WriteLine("3 - Kolmnurk (kolme küljega)");
            Console.WriteLine("4 - Ristkülik");
            Console.WriteLine("5 - Täisnurkne kolmnurk (kaatetid)");
            Console.WriteLine("0 - Välju ja näita statistikat");
            Console.Write("Vali: ");
            string valik = Console.ReadLine();
            if (valik == "0") break;

            switch (valik)
            {
                case "1":
                    Console.Write("Külje pikkus: ");
                    if (double.TryParse(Console.ReadLine(), out double k) && k > 0)
                        try { kujundid.Add(new Ruut(k)); Console.WriteLine("Lisatud"); }
                        catch (Exception e) { Console.WriteLine($"{e.Message}"); }
                    else Console.WriteLine("Vigane sisend!");
                    break;

                case "2":
                    Console.Write("Raadius: ");
                    if (double.TryParse(Console.ReadLine(), out double r) && r > 0)
                        try { kujundid.Add(new Ring(r)); Console.WriteLine("Lisatud"); }
                        catch (Exception e) { Console.WriteLine($"{e.Message}"); }
                    else Console.WriteLine("Vigane sisend!");
                    break;

                case "3": // Kolmnurk
                    Console.Write("Külg A: ");
                    bool aOk = double.TryParse(Console.ReadLine(), out double a);
                    Console.Write("Külg B: ");
                    bool bOk = double.TryParse(Console.ReadLine(), out double b);
                    Console.Write("Külg C: ");
                    bool cOk = double.TryParse(Console.ReadLine(), out double c);
                    if (aOk && bOk && cOk)
                    {
                        var kolm = new Kolmnurk(a, b, c);
                        if (kolm.Tüüp != KolmnurgaTüüp.Vigane)
                        {
                            kujundid.Add(kolm);
                            Console.WriteLine("Kolmnurk lisatud");
                        }
                        else Console.WriteLine("Selliste külgedega kolmnurk ei saa eksisteerida!");
                    }
                    else Console.WriteLine("Vigased andmed!");
                    break;

                case "4": // Ristkülik
                    Console.Write("Pikkus: ");
                    bool pOk = double.TryParse(Console.ReadLine(), out double p);
                    Console.Write("Laius: ");
                    bool lOk = double.TryParse(Console.ReadLine(), out double l);
                    if (pOk && lOk && p > 0 && l > 0)
                        try { kujundid.Add(new Ristkülik(p, l)); Console.WriteLine("Lisatud"); }
                        catch (Exception e) { Console.WriteLine($"⚠{e.Message}"); }
                    else Console.WriteLine("Vigane sisend!");
                    break;

                case "5": // Täisnurkne kolmnurk
                    Console.Write("Kaatet a: ");
                    bool kaOk = double.TryParse(Console.ReadLine(), out double ka);
                    Console.Write("Kaatet b: ");
                    bool kbOk = double.TryParse(Console.ReadLine(), out double kb);
                    if (kaOk && kbOk && ka > 0 && kb > 0)
                        try { kujundid.Add(new TäisnurkneKolmnurk(ka, kb)); Console.WriteLine("Lisatud"); }
                        catch (Exception e) { Console.WriteLine($"⚠️ {e.Message}"); }
                    else Console.WriteLine("Vigane sisend!");
                    break;

                default:
                    Console.WriteLine("Tundmatu valik.");
                    break;
            }
        }

        Console.WriteLine("\n--- KÕIK KUJUNDID ---");
        double kogupindala = 0;
        IKujund suurimKujund = null;
        double maxPindala = -1;

        foreach (var k in kujundid)
        {
            double pind = k.ArvutaPindala();
            double ymber = k.ArvutaÜmbermõõt();
            kogupindala += pind;

            if (pind > maxPindala)
            {
                maxPindala = pind;
                suurimKujund = k;
            }

            string rida = $"Tüüp: {k.GetType().Name,-18} | Pindala: {pind,8:F2} | Ümbermõõt: {ymber,8:F2}";
            if (k is Kolmnurk kolm)
                rida += $" | Liik: {kolm.Tüüp}";
            else if (k is TäisnurkneKolmnurk)
                rida += " | Täisnurkne kolmnurk (kaatetitega)";

            Console.WriteLine(rida);
        }

        if (kujundid.Count == 0)
        {
            Console.WriteLine("Ühtegi kujundit pole sisestatud.");
            return;
        }

        Console.WriteLine($"\nKogupindala: {kogupindala:F2}");
        Console.WriteLine($"Suurim kujund: {suurimKujund.GetType().Name} (pindala {maxPindala:F2})");
    }
}