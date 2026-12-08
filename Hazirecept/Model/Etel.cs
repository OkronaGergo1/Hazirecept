using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hazirecept.Model
{
    public abstract class Etel
    {

        public string ReceptNev { get; set; }
        public DateTime ElkeszitesiIdo { get; set; }
        public double Suly { get; set; }
        public double KaloriaTartalom { get; set; }

        protected Etel()
        {
            
        }

        protected Etel(string receptNev, DateTime elkeszitesiIdo, double suly, double kaloriaTartalom)
        {
            ReceptNev = receptNev;
            ElkeszitesiIdo = elkeszitesiIdo;
            Suly = suly;
            KaloriaTartalom = kaloriaTartalom;
        }

        public override string ToString()
        {
            return $"Név: {Nev}, Elkészítési idő: {ElkeszitesiIdo}, Súly: {Suly} g, Kalória tartalom: {KaloriaTartalom} kcal";
        }

        public virtual string KaloriaInfo()
        {
            if (KaloriaTartalom > 500)
            {
                return "Ez az étel magas kalóriatartalmú.";
            }
            else
            {
                return "Ez az étel alacsony kalóriatartalmú.";
            }
        }
    }
}
