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

        public Vegan(string receptNev, DateTime elkeszitesiIdo, double suly, double kaloriaTartalom, bool tartalmazMagokat, string osszetevok, bool NyersVegan)
            : base(receptNev, elkeszitesiIdo, suly, kaloriaTartalom, tartalmazMagokat, osszetevok)
        {
            nyersVegan = NyersVegan;
        }

        public override string ToString()
        {
            if (nyersVegan)
            {
                return $"{base.ToString()} - Ez egy nyers vegán étel";
            }
            else
            {
                return $"{base.ToString()} - Ez nem egy nyers vegán étel";
            }
        }
    }
}
