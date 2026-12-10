using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hazirecept.Model
{
    public abstract class Husmentes : Etel
    {
        public bool tartalmazMagokat { get; set; }
        public string osszetevok { get; set; }

        protected Husmentes()
        {

        }

        protected Husmentes(string receptNev, DateTime elkeszitesiIdo, double suly, double kaloriaTartalom, bool TartalmazMagokat, string Osszetevok)
            : base(receptNev, elkeszitesiIdo, suly, kaloriaTartalom)
        {
            tartalmazMagokat = TartalmazMagokat;
            osszetevok = Osszetevok;
        }

        public override string ToString()
        {
            if (tartalmazMagokat)
            {
                return $"{base.ToString()} - Magokat tartalmaz";
            }
            else
            {
                return $"{base.ToString()} - Magokat nem tartalmaz magokat";
            }
        }
    }
}
