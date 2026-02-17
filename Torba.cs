using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scrabble
{
    public class Torba
    {
        public List<HarfTasi> taslar = new List<HarfTasi>();
        Random rasgele = new Random();

        public void Doldur()
        {
            char[] harfler = new char[] { 'A', 'B', 'C', 'Ç', 'D', 'E', 'F', 'G', 'Ğ', 'H', 'I', 'İ', 'J', 'K', 'L', 'M', 'N', 'O', 'Ö', 'P', 'R', 'S', 'Ş', 'T', 'U', 'Ü', 'V', 'Y', 'Z', '*' };
            int[] sayilari = new int[] { 12, 2, 2, 2, 2, 8, 1, 1, 1, 1, 4, 7, 1, 7, 7, 4, 5, 3, 1, 1, 6, 3, 2, 5, 3, 2, 1, 2, 2, 2 };
            int[] puanlar = new int[] { 1, 3, 4, 4, 3, 1, 7, 5, 8, 5, 2, 1, 10, 1, 1, 2, 1, 2, 7, 5, 1, 2, 4, 1, 2, 3, 7, 3, 4, 0 };

            for (int i = 0; i < harfler.Length; i++)
            {
                for (int j = 0; j < sayilari[i]; j++)     // her bir harf için sayilari[i] kadar döngü
                {
                    HarfTasi harfTasi = new HarfTasi();
                    harfTasi.ata(harfler[i], puanlar[i]);
                    taslar.Add(harfTasi);
                }
            }
        }
        public void Karistir()
        {
            int n = taslar.Count;
            while (n > 1) //fisher - yates karıştırma algoritması torbadaki taşları karıştırıyoruz, listenin sonuna hep karıştırılan taşı atarız
            {
                int k = rasgele.Next(n);
                HarfTasi temp = taslar[k];
                taslar[k] = taslar[n - 1];
                taslar[n - 1] = temp;
                n--;
            }
        }
        public HarfTasi HarfCek()
        {
            if (bosMu() == true)
            {
                return null;
            }
            int index = rasgele.Next(taslar.Count);
            HarfTasi secilen = taslar[index];
            taslar.RemoveAt(index);
            return secilen;
        }
        public bool bosMu()
        {
            if (taslar.Count == 0)
                return true;
            else
                return false;
        }
    }
}
