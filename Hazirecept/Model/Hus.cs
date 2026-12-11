using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hazirecept.Model
{
    public abstract class Hus : Etel
    {

        public string Hustipus { get; set; }
        public Boolean Csontos { get; set; }
        public double FeherjeTartalom { get; set; }
        public string Koret { get; set; }

        protected Hus()
        {
            
        }

        protected Hus(string receptNev, DateTime elkeszitesiIdo, double suly, double kaloriaTartalom, string hustipus, bool csontos, double feherjeTartalom, string koret)
            : base(receptNev, elkeszitesiIdo, suly, kaloriaTartalom)
        {
            Hustipus = hustipus;
            Csontos = csontos;
            FeherjeTartalom = feherjeTartalom;
            Koret = koret;
        }

        //public override string ToString()
        //{
        //    return $"{base.ToString()}, Hústípus: {Hustipus}, Csontos: {Csontos}, Fehérje tartalom: {FeherjeTartalom} g, Köret: {Koret}";
        //}

        //public virtual string csontosInfo()
        //{
        //    if (Csontos)
        //    {
        //        return "Ez a hús csontos.";
        //    }
        //    else
        //    {
        //        return "Ez a hús nem csontos.";
        //    }
        //}

        //protected string FeherjeInfo()
        //{
        //    if (FeherjeTartalom > 20)
        //    {
        //        return "Ez a hús magas fehérjetartalmú.";
        //    }
        //    else
        //    {
        //        return "Ez a hús alacsony fehérjetartalmú.";
        //    }
        //}
        public double FeherjeAdagban(double adagSulyGrammban)
        {
            if (Suly <= 0)
                return 0;

            return FeherjeTartalom * adagSulyGrammban / Suly;
        }

        public override string Adatok()
        {
            if (Csontos)
            {
                return string.Format("Hús típusa: " + Hustipus + ", csontos" + ", Fehérje tartalma: " + FeherjeTartalom + " g, köret: " + Koret);
            }
            else
            {
                return string.Format("Hús típusa: " + Hustipus + ", nem csontos" + ", Fehérje tartalma: " + FeherjeTartalom + " g, köret: " + Koret);
            }
        }
        public override string FileAdatok()
        {
            if (Csontos)
            {
                return string.Format(Hustipus + ";csontos;" + FeherjeTartalom + ";" + Koret);
            }
            else
            {
                return string.Format(Hustipus + ";nem csontos;" + FeherjeTartalom + ";" + Koret);
            }
        }
    }
}
