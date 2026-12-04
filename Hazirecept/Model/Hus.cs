using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hazirecept.Model
{
    public abstract class Hus : Etel
    {

        public string Hustipus { get; set; }
        public Boolean Csontos { get; set; }
        public double FeherjeTartalom { get; set; }
        public string Koret { get; set; }

        protected Hus()
        {
            
        }

        protected Hus(string hustipus, bool csontos, double feherjeTartalom, string koret)
        {
            Hustipus = hustipus;
            Csontos = csontos;
            FeherjeTartalom = feherjeTartalom;
            Koret = koret;
        }

        //public override void EtelInfo()
        //{
            
        //}
    }
}
