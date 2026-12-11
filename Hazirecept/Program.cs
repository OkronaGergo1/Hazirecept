using Hazirecept.Model;
using System;
using System.Collections.Generic;
using System.IO;

namespace Hazirecept
{
    internal class Program
    {
        static List<Etel> husos = FileIO.HusosBeolvasas("husos.txt");
        static List<Etel> husmentes = FileIO.HusmentesBeolvasas("husmentes.txt");
        static void Main(string[] args)
        {
            List<Etel> etelek = new List<Etel>();

            etelek.AddRange(FileIO.HusosBeolvasas("husos.txt"));
            etelek.AddRange(FileIO.HusmentesBeolvasas("husmentes.txt"));

            Console.Write("Hány új receptet szeretne felvenni? ");
            int darab = int.Parse(Console.ReadLine());
            int tipus = 0;

            for (int i = 0; i < darab; i++)
            {
                Console.WriteLine("\n1 - Vegetáriánus");
                Console.WriteLine("2 - Vegán");
                Console.WriteLine("3 - Vörös hús");
                Console.WriteLine("4 - Fehér hús");
                Console.Write("Választás: ");

                tipus = int.Parse(Console.ReadLine());
                Console.Write("Recept neve: ");
                string nev = Console.ReadLine();
                Console.Write("Súly (g): ");
                double suly = double.Parse(Console.ReadLine());
                Console.Write("Kalóriatartalom: ");
                double kaloria = double.Parse(Console.ReadLine());
                Console.Write("Elkészítési idő (perc): ");
                int elkeszitesiIdo = int.Parse(Console.ReadLine());

                switch (tipus)
                {
                    case 1:
                        {
                            Vegetarianus uj = new Vegetarianus();
                            uj.ReceptNev = nev;
                            uj.ElkeszitesiIdo = elkeszitesiIdo;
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
                            uj.ElkeszitesiIdo = elkeszitesiIdo;
                            uj.Suly = suly;
                            uj.KaloriaTartalom = kaloria;

                            Console.Write("Tartalmaz magokat? (true/false): ");
                            uj.tartalmazMagokat = bool.Parse(Console.ReadLine());
                            Console.Write("Nyers vegán? (true/false): ");
                            uj.nyersVegan = bool.Parse(Console.ReadLine());
                            etelek.Add(uj);
                            break;
                        }
                    case 3:
                        {
                            VorosHus uj = new VorosHus();
                            uj.ReceptNev = nev;
                            uj.ElkeszitesiIdo = elkeszitesiIdo;
                            uj.Suly = suly;
                            uj.KaloriaTartalom = kaloria;

                            Console.Write("Hústípus: ");
                            uj.Hustipus = Console.ReadLine();
                            Console.Write("Csontos? (true/false): ");
                            uj.Csontos = bool.Parse(Console.ReadLine());
                            Console.Write("Fehérjetartalom: ");
                            uj.FeherjeTartalom = double.Parse(Console.ReadLine());
                            Console.Write("Köret: ");
                            uj.Koret = Console.ReadLine();

                            etelek.Add(uj);
                            break;
                        }

                    case 4:
                        {
                            FeherHus uj = new FeherHus();
                            uj.ReceptNev = nev;
                            uj.ElkeszitesiIdo = elkeszitesiIdo;
                            uj.Suly = suly;
                            uj.KaloriaTartalom = kaloria;

                            Console.Write("Hústípus: ");
                            uj.Hustipus = Console.ReadLine();
                            Console.Write("Csontos? (true/false): ");
                            uj.Csontos = bool.Parse(Console.ReadLine());
                            Console.Write("Fehérjetartalom: ");
                            uj.FeherjeTartalom = double.Parse(Console.ReadLine());
                            Console.Write("Köret: ");
                            uj.Koret = Console.ReadLine();
                            Console.Write("Szárnyas? (true/false): ");
                            uj.Szarnyas = bool.Parse(Console.ReadLine());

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

                if (etel is VorosHus)
                {
                    Console.WriteLine("Vörös húsos étel");
                }

                if (etel is FeherHus)
                {
                    Console.WriteLine("Fehér húsos étel");
                }

                if (etel is Hus hus)
                {
                    Console.WriteLine("Fehérje 100 g-os adagban: " + hus.FeherjeAdagban(100).ToString("F1") + " g");
                }

                Console.WriteLine();
            }

            Console.WriteLine($"Receptek száma: {etelek.Count}");
            Console.WriteLine($"Átlag kalóriatartalom: {AtlagKaloria(etelek):F2}");

            FileKiiras(etelek, tipus);

            Console.WriteLine("\nAz adatok kiírva a kiiras.txt fájlba.");


            Console.Write("\nKiakarod írni a recepteket? (igen/nem): ");
            if (Console.ReadLine().ToLower() == "igen")
            {
                Console.Write("Húsos vagy húsmentes recepteket szeretnél? (húsos/húsmentes): ");
                string melyik = Console.ReadLine().ToLower();
                if (melyik == "húsos")
                {
                    for (int j = 0; j < husos.Count; j++)
                    {
                        Console.WriteLine(husos[j]);
                    }
                }
                else if (melyik == "húsmentes")
                {
                    for (int k = 0; k < husmentes.Count; k++)
                    {
                        Console.WriteLine(husmentes[k]);
                    }
                }
            }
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

        static void FileKiiras(List<Etel> etelek, int tipus)
        {
            if (tipus == 3 || tipus == 4)
            {
                using (StreamWriter iro = new StreamWriter("husos.txt", true))
                {
                    foreach (Etel etel in etelek)
                    {
                        iro.WriteLine(etel.FileAdatok());
                        //iro.WriteLine(etel.FileAdatok());
                    }
                }
            }
            else
            {
                using (StreamWriter iro = new StreamWriter("husmentes.txt", true))
                {
                    foreach (Etel etel in etelek)
                    {
                        iro.WriteLine(etel.FileAdatok());
                        //iro.WriteLine(etel.ToString());
                    }
                }
            }

        }
    }
}