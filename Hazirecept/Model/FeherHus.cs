using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hazirecept.Model
{
    internal class FeherHus : Hus
    {
        public Boolean Szarnyas { get; set; }

        public FeherHus()
        {
            
        }

        public FeherHus(bool szarnyas)
        {
            Szarnyas = szarnyas;
        }
    }
}
