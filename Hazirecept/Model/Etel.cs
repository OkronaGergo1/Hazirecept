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
    }
}
