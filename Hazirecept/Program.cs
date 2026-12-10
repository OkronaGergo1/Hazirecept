using Hazirecept.Model;
using System;
using System.Collections.Generic;
using System.IO;

namespace Hazirecept
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Etel> etelek = new List<Etel>();

            etelek.AddRange(FileIO.HusosBeolvasas("husos.txt"));

            Console.Write("Hány új receptet szeretne felvenni? ");
            int darab = int.Parse(Console.ReadLine());

            for (int i = 0; i < darab; i++)
            {
                Console.WriteLine("\n1 - Vegetáriánus");
                Console.WriteLine("2 - Vegán");
                Console.Write("Választás: ");

                int tipus = int.Parse(Console.ReadLine());
                Console.Write("Recept neve: ");
                string nev = Console.ReadLine();
                Console.Write("Súly (g): ");
                double suly = double.Parse(Console.ReadLine());
                Console.Write("Kalóriatartalom: ");
                double kaloria = double.Parse(Console.ReadLine());

                switch (tipus)
                {
                    case 1:
                        {
                            Vegetarianus uj = new Vegetarianus();
                            uj.ReceptNev = nev;
                            uj.ElkeszitesiIdo = DateTime.Now;
                            uj.Suly = suly;
                            uj.KaloriaTartalom = kaloria;

                            Console.Write("Tartalmaz magokat? (true/false): ");
                            uj.tartalmazMagokat = bool.Parse(Console.ReadLine());
                            Console.Write("Tartalmaz tojást? (true/false): ");
                            uj.TartalmazTojast = bool.Parse(Console.ReadLine());
                            Console.Write("Tartalmaz tejet? (true/false): ");
                            uj.TartalmazTejet = bool.Parse(Console.ReadLine());
                            etelek.Add(uj);
                            break;
                        }

                    case 2:
                        {
                            Vegan uj = new Vegan();
                            uj.ReceptNev = nev;
                            uj.ElkeszitesiIdo = DateTime.Now;
                            uj.Suly = suly;
                            uj.KaloriaTartalom = kaloria;

                            Console.Write("Tartalmaz magokat? (true/false): ");
                            uj.tartalmazMagokat = bool.Parse(Console.ReadLine());
                            Console.Write("Nyers vegán? (true/false): ");
                            uj.nyersVegan = bool.Parse(Console.ReadLine());
                            etelek.Add(uj);
                            break;
                        }
                }
            }

            Console.WriteLine("\nReceptek adatai:\n");

            foreach (Etel etel in etelek)
            {
                Console.WriteLine(etel.Adatok());
                Console.WriteLine(etel.ToString());

                if (etel is Vegetarianus)
                {
                    Console.WriteLine("Vegetáriánus étel");
                }

                if (etel is Vegan vegan)
                {
                    Console.WriteLine("Vegán étel");
                    Console.WriteLine("Kategória: " + vegan.Kategoria());
                }

                Console.WriteLine();
            }

            Console.WriteLine($"Receptek száma: {etelek.Count}");
            Console.WriteLine($"Átlag kalóriatartalom: {AtlagKaloria(etelek):F2}");

            FileKiiras(etelek);

            Console.WriteLine("\nAz adatok kiírva a kiiras.txt fájlba.");
        }

        static double AtlagKaloria(List<Etel> etelek)
        {
            if (etelek.Count == 0)
            {
                return 0;
            }

            double osszeg = 0;

            for (int i = 0; i < etelek.Count; i++)
            {
                osszeg += etelek[i].KaloriaTartalom;
            }

            return osszeg / etelek.Count;
        }

        static void FileKiiras(List<Etel> etelek)
        {
            using (StreamWriter iro = new StreamWriter("kiiras.txt"))
            {
                foreach (Etel etel in etelek)
                {
                    iro.WriteLine(etel.Adatok());
                    iro.WriteLine(etel.ToString());
                    iro.WriteLine();
                }
            }
        }
    }
}