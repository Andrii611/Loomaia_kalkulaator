using System;
using System.Collections.Generic;
using System.Text;

namespace Loomaia_kalkulaator
{
    public class Ahv : ILoom, IHaalitsev
    {
        public int BanaanideArvPaevas { get; private set; }
        public int Kogus { get; private set; }
        public string ToiduTuup => "Taimne";

        public Ahv(int banaane, int kogus = 1)
        {
            BanaanideArvPaevas = banaane >= 0 ? banaane : 0;
            Kogus = kogus > 0 ? kogus : 1;
        }

        public double ArvutaToiduvajadus() => BanaanideArvPaevas * 0.2 * Kogus;

        public void KuvaInfo()
        {
            Console.WriteLine($" Ahv / Banaane/päevas: {BanaanideArvPaevas} Kogus: {Kogus} " + $"Toit: {ToiduTuup} | Vajadus: {ArvutaToiduvajadus():F2} kg");
        }

        public void TeeHaalt() => Console.WriteLine("KILJUB: UUU AAA UUU!");
    }
}
