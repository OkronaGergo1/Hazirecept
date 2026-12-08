using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hazirecept.Model
{
    public abstract class Husmentes : Etel
    {
        public bool tartalmazaMagokat { get; set; }
        public string osszetevok { get; set; }

        protected Husmentes()
        {

        }

        protected Husmentes(bool tartalmazaMagokat, string osszetevok)
        {
            TartalmazaMagokat = tartalmazaMagokat;
            Osszetevok = osszetevok;
        }

        public override string ToString()
        {
            if (TartalmazMagokat)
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
