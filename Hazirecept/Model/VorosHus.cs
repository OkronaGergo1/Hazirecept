using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hazirecept.Model
{
    internal class VorosHus : Hus
    {
        public string Tipus { get; set; }

        public VorosHus()
        {

        }
        public VorosHus(string tipus)
        {
            Tipus = tipus;
            Hustipus = "Vörös hús";
        }

        public VorosHus(string receptNev, DateTime elkeszitesiIdo, double suly, double kaloriaTartalom, string hustipus, bool csontos, double feherjeTartalom, string koret, string tipus) 
            : base(receptNev, elkeszitesiIdo, suly, kaloriaTartalom, hustipus, csontos, feherjeTartalom, koret)
        {
            Tipus = tipus;
        }

        public override string ToString()
        {
            return $"{base.ToString()}, Hústípus: {Tipus}";
        }
    }
}
