using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Praktikum
{
    public enum KolmnurgaTüüp
    {
        Vigane,
        Võrdkülgne,
        Võrdhaarne,
        Erikülgne
    }

    public class Kolmnurk : IKujund
    {
        public double A { get; private set; }
        public double B { get; private set; }
        public double C { get; private set; }
        public KolmnurgaTüüp Tüüp { get; private set; }

        public Kolmnurk(double a, double b, double c)
        {
            // Valideerimine: kolmnurga ebavõrdsus
            if (a + b > c && a + c > b && b + c > a)
            {
                A = a;
                B = b;
                C = c;
                MääraTüüp();
            }
            else
            {
                Console.WriteLine("⚠️ Viga: Selliste külgedega kolmnurka ei saa matemaatiliselt eksisteerida!");
                Tüüp = KolmnurgaTüüp.Vigane;
                // A, B, C jäävad 0 (vaikimisi)
            }
        }

        private void MääraTüüp()
        {
            if (A == B && B == C)
                Tüüp = KolmnurgaTüüp.Võrdkülgne;
            else if (A == B || B == C || A == C)
                Tüüp = KolmnurgaTüüp.Võrdhaarne;
            else
                Tüüp = KolmnurgaTüüp.Erikülgne;
        }

        public double ArvutaÜmbermõõt()
        {
            return A + B + C;
        }

        public double ArvutaPindala()
        {
            if (Tüüp == KolmnurgaTüüp.Vigane) return 0;

            double s = ArvutaÜmbermõõt() / 2;
            return Math.Sqrt(s * (s - A) * (s - B) * (s - C));
        }
    }
}