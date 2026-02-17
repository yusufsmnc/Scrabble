using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scrabble

{
    public class Oyuncu
    {
        public string ad;
        public string soyad;
        public int yas;
        public int skor;
        public List<HarfTasi> taslar = new List<HarfTasi>();

        public void BilgileriniGir(string isim, string soyisim, int y)
        {
            ad = isim;
            soyad = soyisim;
            yas = y;
            skor = 0;
        }
        public void taslari()
        {
            Console.WriteLine($"{ad} Tasları:");
            foreach (HarfTasi tas in taslar)
            {
                if (tas != null)
                    Console.WriteLine($"{tas.harf}:{tas.puan}");
            }
        }
        public void TaslariTamamla(Torba torba)
        {
            while (taslar.Count < 7 && !torba.bosMu())
            {
                HarfTasi t = torba.HarfCek();
                if (t != null)
                    taslar.Add(t);
            }
        }
        public void girilenHarfleriCikar(char[] harfler)
        {
            foreach (char h in harfler)
            {
                for (int i = 0; i < taslar.Count; i++)
                {
                    if (taslar[i].harf == h)
                        taslar.RemoveAt(i);
                }
            }
        }
        public bool girilenHarflereSahipMi(char[] girilenHarfler)
        {
            foreach (char harf in girilenHarfler)
            {
                bool bulundu = false;
                foreach (HarfTasi tas in taslar)
                {
                    if (tas != null && tas.harf == harf)
                        bulundu = true; // Harf oyuncunun taşlarında bulunuyorsa

                }
                if (bulundu == false)
                {
                    return false; // Eğer bir harf bulunamazsa false döner
                }
            }
            return true; // Tüm harfler geçerli
        }
        public bool TaslarBittiMi()
        {
            foreach (HarfTasi tas in taslar)
            {
                if (tas != null) // Eğer en az bir taş varsa
                    return false; // Taşlar bitmemiştir
            }
            return true; // Tüm taşlar null ise taşlar bitmiştir
        }
        public void PuaniniGuncelle(int eklenenPuan)
        {
            skor += eklenenPuan; // Mevcut skora eklenen puanı ekle
        }
    }
}
