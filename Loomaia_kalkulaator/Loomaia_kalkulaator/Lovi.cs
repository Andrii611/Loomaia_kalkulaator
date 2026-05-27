using System;
using System.Collections.Generic;
using System.Text;

namespace Loomaia_kalkulaator
{
    public class Lovi : ILoom, IHaalitsev
    {
        public double Kaal { get; private set; }
        public int Kogus { get; private set; }
        public string ToiduTuup => "Liha";

        public Lovi(double kaal, int kogus = 1)
        {
            if (kaal > 0 && kaal < 400)
                Kaal = kaal;
            else
            {
                Console.WriteLine("Vigane kaal! Määran vaikeväärtuseks 150 kg.");
                Kaal = 150;
            }
            Kogus = kogus > 0 ? kogus : 1;
        }

        public double ArvutaToiduvajadus() => Kaal * 0.05 * Kogus;

        public void KuvaInfo()
        {
            Console.WriteLine($" Lõvi | Kaal: {Kaal} kg | Kogus: {Kogus} | " + $"Toit: {ToiduTuup} | Päevane vajadus: {ArvutaToiduvajadus():F2} kg");
        }

        public void TeeHaalt() => Console.WriteLine("ROOGIB: RRRRR!");
    }
}
