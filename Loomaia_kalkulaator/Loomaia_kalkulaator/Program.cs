namespace Loomaia_kalkulaator
{
    class Program
    {
        static List<ILoom> loomad = new List<ILoom>();
        const string FAIL = "loomad.txt";

        static void Main()
        {
            LaadiFailed();

            while (true)
            {
                Console.WriteLine("\nLOOMAAIA TOIDUKALKULAATOR");
                Console.WriteLine("1 - Lisa Lõvi");
                Console.WriteLine("2 - Lisa Elevant");
                Console.WriteLine("3 - Lisa Ahv");
                Console.WriteLine("4 - Kuva statistika ");
                Console.WriteLine("5 - Lase loomad häälitseda");
                Console.WriteLine("6 - Piletikalkulaator");
                Console.WriteLine("0 - Salvesta ja kuva kokkuvõte");
                Console.Write("Valik: ");

                string valik = Console.ReadLine();

                switch (valik)
                {
                    case "1": LisaLovi(); break;
                    case "2": LisaElevant(); break;
                    case "3": LisaAhv(); break;
                    case "4": KuvaStatistika(); break;
                    case "5": LaseHaalitseda(); break;
                    case "6": PiletikalkulaatorMenu(); break;
                    case "0":
                        SalvestaFailed();
                        KuvaKokkuvote();
                        return;
                    default:
                        Console.WriteLine("Tundmatu valik!");
                        break;
                }
            }
        }

        static void LisaLovi()
        {
            double kaal = KysiDouble("Sisesta lõvi kaal (kg): ");
            int kogus = KysiInt("Mitu lõvi? ");
            loomad.Add(new Lovi(kaal, kogus));
            Console.WriteLine("Lõvi lisatud!");
        }

        static void LisaElevant()
        {
            double kaal = KysiDouble("Elevandi kaal (kg): ");
            double kihvad = KysiDouble("Kihvade pikkus (m): ");
            int kogus = KysiInt("Mitu elevanti? ");
            loomad.Add(new Elevant(kaal, kihvad, kogus));
            Console.WriteLine("Elevant lisatud!");
        }

        static void LisaAhv()
        {
            int banaane = KysiInt("Banaane päevas: ");
            int kogus = KysiInt("Mitu ahvi? ");
            loomad.Add(new Ahv(banaane, kogus));
            Console.WriteLine("Ahv lisatud!");
        }

        static void KuvaStatistika()
        {
            if (!loomad.Any())
            {
                Console.WriteLine("Loomaaias pole veel ühtegi looma!");
                return;
            }
            var suurim = loomad.OrderByDescending(l => l.ArvutaToiduvajadus()).First();
            var vaikseim = loomad.OrderBy(l => l.ArvutaToiduvajadus()).First();
            double keskmine = loomad.Average(l => l.ArvutaToiduvajadus());

            Console.WriteLine("\n--- STATISTIKA ---");
            Console.Write("Suurim söödik: "); suurim.KuvaInfo();
            Console.Write("Väikseim söödik: "); vaikseim.KuvaInfo();
            Console.WriteLine($"Keskmine toidukulu: {keskmine:F2} kg/päev");
        }

        static void LaseHaalitseda()
        {
            bool leidis = false;
            foreach (var loom in loomad)
            {
                if (loom is IHaalitsev h) { h.TeeHaalt(); leidis = true; }
            }
            if (!leidis) Console.WriteLine("Keegi ei häälitse.");
        }

        static void PiletikalkulaatorMenu()
        {
            double kogukulu = loomad.Sum(l => l.ArvutaToiduvajadus());
            double hind = KysiDouble("Pileti hind (€): ");
            if (hind <= 0) { Console.WriteLine("Vigane hind."); return; }
            double kgHind = 3.50; 
            double toiduKulu = kogukulu * kgHind;
            int pileteid = (int)Math.Ceiling(toiduKulu / hind);
            Console.WriteLine($"Päevane toidukulu: {toiduKulu:F2} €");
            Console.WriteLine($"Katmiseks vaja müüa: {pileteid} piletit");
        }

        static void KuvaKokkuvote()
        {
            Console.WriteLine("\nLÕPPARUANNE");
            double kokku = 0, liha = 0, taimne = 0;
            foreach (var loom in loomad)
            {
                loom.KuvaInfo();
                double v = loom.ArvutaToiduvajadus();
                kokku += v;
                if (loom.ToiduTuup == "Liha") liha += v; else taimne += v;
            }
            Console.WriteLine("\nKOGU LOOMAAIA PÄEVANE TOIDUVAJADUS ON: " +
                              $"{kokku:F2} kg.");
            Console.WriteLine($"  Liha kokku:   {liha:F2} kg");
            Console.WriteLine($"  Taimne kokku: {taimne:F2} kg");
        }

        static double KysiDouble(string küsimus)
        {
            double tulemus;
            do
            {
                Console.Write(küsimus);
            } while (!double.TryParse(Console.ReadLine(), out tulemus));
            return tulemus;
        }

        static int KysiInt(string küsimus)
        {
            int tulemus;
            do
            {
                Console.Write(küsimus);
            } while (!int.TryParse(Console.ReadLine(), out tulemus) || tulemus < 1);
            return tulemus;
        }

        static void SalvestaFailed()
        {
            var read = loomad.Select(l =>
            {
                if (l is Lovi lv) return $"Lovi;{lv.Kaal};{lv.Kogus}";
                if (l is Elevant el) return $"Elevant;{el.Kaal};{el.KihvadePikkus};{el.Kogus}";
                if (l is Ahv ah) return $"Ahv;{ah.BanaanideArvPaevas};{ah.Kogus}";
                return "";
            });
            File.WriteAllLines(FAIL, read);
            Console.WriteLine("Andmed salvestatud faili loomad.txt");
        }

        static void LaadiFailed()
        {
            if (!File.Exists(FAIL)) return;
            foreach (var rida in File.ReadAllLines(FAIL))
            {
                var osad = rida.Split(';');
                if (osad[0] == "Lovi" && osad.Length >= 3)
                    loomad.Add(new Lovi(double.Parse(osad[1]), int.Parse(osad[2])));
                else if (osad[0] == "Elevant" && osad.Length >= 4)
                    loomad.Add(new Elevant(double.Parse(osad[1]), double.Parse(osad[2]), int.Parse(osad[3])));
                else if (osad[0] == "Ahv" && osad.Length >= 3)
                    loomad.Add(new Ahv(int.Parse(osad[1]), int.Parse(osad[2])));
            }
            Console.WriteLine($"Laaditi {loomad.Count} looma failist.");
        }
    }
}
