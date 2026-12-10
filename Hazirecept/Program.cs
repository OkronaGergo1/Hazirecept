using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hazirecept.Model;
using System.IO;

namespace Hazirecept
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Etel> etelek = new List<Etel>();
            etelek = FileIO.HusmentesBeolvasas("husmentes.txt");

            Console.WriteLine("Receptek adatai:");

            foreach (Etel etel in etelek)
            {
                Console.WriteLine(etel.Adatok());

                if (etel is Vegetarianus)
                {
                    Console.WriteLine("Vegetáriánus étel");
                }

                if (etel is Vegan)
                {
                    Console.WriteLine("Vegán étel");
                }
                
                Console.WriteLine();
            }

            Console.WriteLine($"Receptek száma: {etelek.Count}");
            Console.WriteLine($"Átlag kalóriatartalom: {AtlagKaloria(etelek):F2}");
            
            FileKiiras(etelek);
        }

        static double AtlagKaloria(List<Etel> etelek)
        {
            if (etelek.Count == 0)
            {
                return 0;
            }

            double kaloriaOsszeg = 0;
            for (int i = 0; i < etelek.Count; i++)
            {
                kaloriaOsszeg += etelek[i].KaloriaTartalom;
            }

            return kaloriaOsszeg / etelek.Count;
        }

        static void FileKiiras(List<Etel> etelek)
        {
            StreamWriter iro = new StreamWriter("kiiras.txt");
            foreach (Etel etel in etelek)
            {
                iro.WriteLine(etel.Adatok());
            }

            iro.Close();
        }
    }
}
