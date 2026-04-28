using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Praktikum
{
    public class Ruut : IKujund
    {
        public double Külg { get; set; }

        public Ruut(double külg)
        {
            Külg = külg;
        }

        public double ArvutaPindala()
        {
            return Külg * Külg;
        }

        public double ArvutaÜmbermõõt()
        {
            return 4 * Külg;
        }
    }
}