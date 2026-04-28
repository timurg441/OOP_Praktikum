using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Praktikum
{
    public class Ristkülik : IKujund
    {
        public double Pikkus { get; set; }
        public double Laius { get; set; }

        public Ristkülik(double pikkus, double laius)
        {
            Pikkus = pikkus;
            Laius = laius;
        }

        public double ArvutaPindala()
        {
            return Pikkus * Laius;
        }

        public double ArvutaÜmbermõõt()
        {
            return 2 * (Pikkus + Laius);
        }
    }
}