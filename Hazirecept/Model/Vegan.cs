using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hazirecept.Model
{
    internal class Vegan : Husmentes
    {
        public bool nyersanyag { get; set; }

        protected Vegan()
        {

        }

        protected Vegan(bool nyersanyag)
        {
            Nyersanyag = nyersanyag;
        }

        public override string ToString()
        {
            if (Nyersvegan)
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
