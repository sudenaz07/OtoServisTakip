using System;

namespace OtoServisTakip
{
    public abstract class Arac
    {
        public string Plaka { get; set; }
        public string Ariza { get; set; }
        public DateTime GirisZamani { get; set; }

        public Arac(string plaka, string ariza)
        {
            Plaka = plaka.ToUpper().Trim();
            Ariza = ariza.Trim();
            GirisZamani = DateTime.Now;
        }

        public abstract string AracTuru { get; }
        public abstract decimal BakimUcretiHesapla();

        public override string ToString()
        {
            return $"[{AracTuru}] {Plaka} - {Ariza} ({BakimUcretiHesapla():C0})";
        }
    }

    public class Otomobil : Arac
    {
        public Otomobil(string plaka, string ariza) : base(plaka, ariza) { }
        public override string AracTuru => "Otomobil";
        public override decimal BakimUcretiHesapla() => 1500m;
    }

    public class Motosiklet : Arac
    {
        public Motosiklet(string plaka, string ariza) : base(plaka, ariza) { }
        public override string AracTuru => "Motosiklet";
        public override decimal BakimUcretiHesapla() => 850m;
    }

    public class TicariArac : Arac
    {
        public TicariArac(string plaka, string ariza) : base(plaka, ariza) { }
        public override string AracTuru => "Ticari Araç";
        public override decimal BakimUcretiHesapla() => 2750m;
    }
}
