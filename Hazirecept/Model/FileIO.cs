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
        public static List<Etel> HusosBeolvasas(string path)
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

                    if (adat[0] == "VorosHus")
                    {
                        VorosHus beszed = new VorosHus();

                        beszed.ReceptNev = adat[1];
                        beszed.ElkeszitesiIdo = DateTime.ParseExact(adat[2], "yy.MM.dd-HH:mm:ss", CultureInfo.InvariantCulture);
                        beszed.Suly = double.Parse(adat[3], CultureInfo.InvariantCulture);
                        beszed.KaloriaTartalom = double.Parse(adat[4], CultureInfo.InvariantCulture);
                        beszed.Hustipus = adat[5];
                        beszed.Csontos = bool.Parse(adat[6]);
                        beszed.FeherjeTartalom = double.Parse(adat[7], CultureInfo.InvariantCulture);
                        beszed.Koret = adat[8];
                        beszed.Tipus = adat[9];

                        adatok.Add(beszed);
                    }
                    else if (adat[0] == "FeherHus")
                    {
                        FeherHus beszed = new FeherHus();

                        beszed.ReceptNev = adat[1];
                        beszed.ElkeszitesiIdo = DateTime.ParseExact(adat[2], "yy.MM.dd-HH:mm:ss", CultureInfo.InvariantCulture);
                        beszed.Suly = double.Parse(adat[3], CultureInfo.InvariantCulture);
                        beszed.KaloriaTartalom = double.Parse(adat[4], CultureInfo.InvariantCulture);
                        beszed.Hustipus = adat[5];
                        beszed.Csontos = bool.Parse(adat[6]);
                        beszed.FeherjeTartalom = double.Parse(adat[7], CultureInfo.InvariantCulture);
                        beszed.Koret = adat[8];
                        beszed.Szarnyas = bool.Parse(adat[9]);

                        adatok.Add(beszed);
                    }
                }

                olvas.Close();
            }
            catch (IOException)
            {

            }

            return adatok;
        }

        public static List<Etel> HusmentesBeolvasas(string path)
        {
            List<Etel> veganAdatok = new List<Etel>();

            try
            {
                StreamReader olvas = new StreamReader(path);
                olvas.ReadLine();

                while (!olvas.EndOfStream)
                {
                    string sor = olvas.ReadLine();
                    string[] adat = sor.Split(';');

                    if (adat[0] == "Vegetarianus")
                    {
                        Vegetarianus beszed = new Vegetarianus();

                        beszed.ReceptNev = adat[1];
                        beszed.ElkeszitesiIdo = DateTime.ParseExact(adat[2], "yy.MM.dd-HH:mm:ss", CultureInfo.InvariantCulture);
                        beszed.Suly = double.Parse(adat[3], CultureInfo.InvariantCulture);
                        beszed.KaloriaTartalom = double.Parse(adat[4], CultureInfo.InvariantCulture);

                        veganAdatok.Add(beszed);
                    }
                    else if (adat[0] == "Vegan")
                    {
                        Vegan beszed = new Vegan();

                        beszed.ReceptNev = adat[1];
                        beszed.ElkeszitesiIdo = DateTime.ParseExact(adat[2], "yy.MM.dd-HH:mm:ss", CultureInfo.InvariantCulture);
                        beszed.Suly = double.Parse(adat[3], CultureInfo.InvariantCulture);
                        beszed.KaloriaTartalom = double.Parse(adat[4], CultureInfo.InvariantCulture);

                        veganAdatok.Add(beszed);
                    }
                }

                olvas.Close();
            }
            catch (IOException)
            {

            }

            return veganAdatok;
        }
    }
}
