using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hazirecept.Model
{
    internal class Vegetarianus : Husmentes
    {
        public bool TartalmazTojast { get; set; }
        public bool TartalmazTejet { get; set; }

        public Vegetarianus()
        {

        }

        public Vegetarianus(string receptNev, DateTime elkeszitesiIdo, double suly, double kaloriaTartalom, bool tartalmazMagokat, string osszetevok, bool tartalmazTojast, bool tartalmazTejet)
            : base(receptNev, elkeszitesiIdo, suly, kaloriaTartalom, tartalmazMagokat, osszetevok)
        {
            TartalmazTojast = tartalmazTojast;
            TartalmazTejet = tartalmazTejet;
        }

        public override string ToString()
        {
            if (TartalmazTojast && TartalmazTejet)
            {
                return $"{base.ToString()} - Ez egy tojás- és tejet tartalmazó vegetáriánus étel";
            }
            else if (TartalmazTojast)
            {
                return $"{base.ToString()} - Ez egy tojást tartalmazó vegetáriánus étel";
            }
            else if (TartalmazTejet)
            {
                return $"{base.ToString()} - Ez egy tejet tartalmazó vegetáriánus étel";
            }
            else
            {
                return $"{base.ToString()} - Nem tartalmaz sem tojást, sem tejet";
            }
        }
    }
}
