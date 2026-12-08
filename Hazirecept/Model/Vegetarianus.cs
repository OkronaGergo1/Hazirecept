using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hazirecept.Model
{
    internal class Vegetarianus : Husmentes
    {
        public bool tartalazTojast { get; set; }
        public bool tartalazTejet { get; set; }

        protected Vegetarianus()
        {

        }

        protected Vegetarianus(bool tartalazTojast, bool tartalazTejet)
        {
            TartalazTojast = tartalazTojast;
            TartalazTejet = tartalazTejet;
        }

        public override string ToString()
        {
            if (TartalmazTojast && TartalmazTejet)
            {
                return $"{base.ToString()} - Ez egy tojás- és tejet tartalmazó vegetáriánus étel";
            }
            else if (TartalmazTojast)
            {
                return $"{base.ToString()} - Ez egy tojás-tartalmazó vegetáriánus étel";
            }
            else if (TartalmazTejet)
            {
                return $"{base.ToString()} - Ez egy tejet tartalmazó vegetáriánus étel";
            }
            else
            {
                return $"{base.ToString()} - Ez nem tartalmaz se tojást, se tejet";
            }
        }
    }
}
