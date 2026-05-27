using System;
using System.Collections.Generic;
using System.Text;

namespace Loomaia_kalkulaator
{
    public class Elevant : ILoom
    {
        public double Kaal { get; private set; }
        public double KihvadePikkus { get; private set; }
        public int Kogus { get; private set; }
        public string ToiduTuup => "Taimne";

        public Elevant(double kaal, double kihvad, int kogus = 1)
        {
            Kaal = kaal > 0 ? kaal : 2000;
            KihvadePikkus = kihvad >= 0 ? kihvad : 0;
            Kogus = kogus > 0 ? kogus : 1;
        }

        public double ArvutaToiduvajadus() => ((Kaal * 0.10) + (KihvadePikkus * 20)) * Kogus;

        public void KuvaInfo()
        {
            Console.WriteLine($" Elevant | Kaal: {Kaal} kg | Kihvad: {KihvadePikkus} m  " + $"Kogus: {Kogus} | Toit: {ToiduTuup} | Vajadus: {ArvutaToiduvajadus():F2} kg");
        }
    }
}
