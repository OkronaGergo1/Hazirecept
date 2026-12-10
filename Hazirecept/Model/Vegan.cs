using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hazirecept.Model
{
    internal class Vegan : Husmentes
    {
        public bool nyersVegan { get; set; }

        public Vegan()
        {

        }

        public Vegan(string receptNev, DateTime elkeszitesiIdo, double suly, double kaloriaTartalom, bool tartalmazMagokat, bool NyersVegan)
            : base(receptNev, elkeszitesiIdo, suly, kaloriaTartalom, tartalmazMagokat)
        {
            nyersVegan = NyersVegan;
        }

        public string Kategoria()
        {
            return nyersVegan ? "Nyers vegán" : "Vegán";
        }

        public override string Adatok()
        {
            return base.Adatok() + ", kategória: " + Kategoria();
        }
    }
}
