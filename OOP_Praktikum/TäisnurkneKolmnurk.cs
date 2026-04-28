using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Praktikum
{
    public class TäisnurkneKolmnurk : IKujund
    {
        public double KaatetA { get; private set; }
        public double KaatetB { get; private set; }
        public double Hüpotenuus { get; private set; }

        public TäisnurkneKolmnurk(double a, double b)
        {
            if (a <= 0 || b <= 0)
                throw new ArgumentException("Kaatetid peavad olema positiivsed.");
            KaatetA = a;
            KaatetB = b;
            Hüpotenuus = Math.Sqrt(a * a + b * b);
        }

        public double ArvutaPindala() => (KaatetA * KaatetB) / 2;
        public double ArvutaÜmbermõõt() => KaatetA + KaatetB + Hüpotenuus;
    }
}
