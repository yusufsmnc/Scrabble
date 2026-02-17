using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Scrabble
{
    public class Sozluk
    {
        List<string> kelimeler = new List<string>();
        public void olustur()
        {
            string[] satirlar = File.ReadAllLines("kelime-listesi.txt");
            foreach (string satir in satirlar)
            {
                kelimeler.Add(satir.Trim().ToUpper()); // Trim boşlukları siler
            }
        }
        public bool KelimeVarMi(string kelime)
        {
            if (kelimeler.Contains(kelime.ToUpper()) == true)
                return true;

            else
                return false;
        }
    }
}
