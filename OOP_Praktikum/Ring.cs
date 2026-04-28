using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Praktikum
{
    public class Ring : IKujund
    {
        public double Raadius { get; set; }

        public Ring(double raadius)
        {
            Raadius = raadius;
        }

        public double ArvutaPindala()
        {
            return Math.PI * Raadius * Raadius;
        }

        public double ArvutaÜmbermõõt()
        {
            return 2 * Math.PI * Raadius;
        }
    }
}