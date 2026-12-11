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

        public virtual string Adatok()
        {
            return AlapAdatok();
        }

        public virtual string FileAdatok()
        {
            return FileAlapAdatok();
        }

        // Védett segédmetódus: csak az Etel és a leszármazottai használhatják.
        protected string AlapAdatok()
        {
            return string.Format(ReceptNev + " Elkészítési ideje: " + ElkeszitesiIdo + ", súlya: " + Suly + ", kalóriatartalma: " + KaloriaTartalom);
        }

        protected string FileAlapAdatok()
        {
            return string.Format(ReceptNev + ";" + ElkeszitesiIdo + ";" + Suly + ";" + KaloriaTartalom);
        }
    }
}
