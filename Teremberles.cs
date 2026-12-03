using System;
using System.Collections.Generic;
using System.Text;

namespace KonferenciaBerles
{
    public class Teremberles
    {
        public string CegNev {  get; set; }
        public string TeremTipus { get; set; }
        public int BereltOrak { get; set; }
        public int ResztvevokSzama { get; set; }
        public bool KaveSzunet { get; set; }

        public Teremberles(string sor)
        {
            string[] darabolt = sor.Split(';');
            CegNev = darabolt[0];
            TeremTipus = darabolt[1];
            BereltOrak = int.Parse(darabolt[2]);
            ResztvevokSzama = int.Parse(darabolt[3]);
            KaveSzunet = bool.Parse(darabolt[4]);
        }

        public int FizetendoOsszeg()
        {
            int dij = 12000 * BereltOrak;
            if (TeremTipus == "NAGYTEREM") dij = 25000 * BereltOrak;
            if (KaveSzunet) dij += 1800*ResztvevokSzama;
            if (BereltOrak >= 6) return (int)(dij * 0.9);
            return dij;
        }

        public override string ToString()
        {
            string kave = "Kávészünet nélkül";
            if (KaveSzunet) kave = "Kávészünettel";
            return $"{CegNev} ({TeremTipus}): {BereltOrak} óra, {ResztvevokSzama} fő [{kave}] - Fizetendő: {FizetendoOsszeg()} Ft";
        }
    }
}
