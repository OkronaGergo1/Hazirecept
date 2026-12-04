using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hazirecept.Model
{
    public abstract class Etel
    {

        public string Nev { get; set; }
        public DateTime ElkeszitesiIdo { get; set; }
        public double Suly { get; set; }
        public double KaloriaTartalom { get; set; }

        protected Etel()
        {
            
        }

        protected Etel(string nev, DateTime elkeszitesiIdo, double suly, double kaloriaTartalom)
        {
            Nev = nev;
            ElkeszitesiIdo = elkeszitesiIdo;
            Suly = suly;
            KaloriaTartalom = kaloriaTartalom;
        }

        //public abstract void EtelInfo();
    }
}
