using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hazirecept.Model
{
    internal class FileIO
    {
        public static void HusosBeolvasas(string path)
        {
            List<Etel> adatok = new List<Etel>();

            try
            {
                StreamReader olvas = new StreamReader(path);
                olvas.ReadLine();
                while (!olvas.EndOfStream)
                {
                    string sor = olvas.ReadLine();
                    string[] adat = sor.Split(';');
                    Etel beszed = new Etel();
                    beszed.Kezdet = DateTime.ParseExact(adat[0], "yy.MM.dd-HH:mm:ss", CultureInfo.InvariantCulture);
                    beszed.Veg = DateTime.ParseExact(adat[1], "yy.MM.dd-HH:mm:ss", CultureInfo.InvariantCulture);
                    beszed.Kezdemenyezo = adat[2];
                    beszed.Fogado = adat[3];
                    adatok.Add(beszed);
                }
                olvas.Close();
            }
            catch (IOException)
            {

            }

            return adatok;
        }
    }
}
