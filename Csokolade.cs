using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Csokik
{
    public class Csokolade
    {
        /* 
        Nev (string)
        Kategoria (string)
        Iz (string)
        Tomeg (int)
        Ar (double)
        Alkoholos (bool)
        Vegan (bool)
        */


        public string Nev { get; set; }
        public string Ketegoria { get; set; }
        public string Iz { get; set; }
        public int Tomeg { get; set; }
        public double Ar { get; set; }
        public bool Alkoholos { get; set; }
        public bool Vegan { get; set; }

        public Csokolade(string nev, string ketegoria, string iz, int tomeg, double ar, bool alkoholos, bool vegan)
        {
            Nev = nev;
            Ketegoria = ketegoria;
            Iz = iz;
            Tomeg = tomeg;
            Ar = ar;
            Alkoholos = alkoholos;
            Vegan = vegan;
        }
        public override string ToString()
        {
            return $"{Ketegoria} - {Ar.ToString()} EUR";
        }
        public static List<Csokolade> Szurt = new List<Csokolade>();
    }
}
