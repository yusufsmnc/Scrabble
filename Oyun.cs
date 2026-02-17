using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Scrabble
{
    public class GirdiBilgisi  // Kullanıcının girdiği bilgileri tutan sınıf
    {
        public int satir1;
        public int sutun1;
        public int satir2;
        public int sutun2;
        public char[] harfler;
        public char[] harflerJokerDegis;
    }
    public class Oyun
    {
        public Tahta tahta = new Tahta();
        public Torba torba = new Torba();
        public List<Oyuncu> oyuncular = new List<Oyuncu>();
        public int OyuncuIndex;
        public bool ilkHamle = true;
        public Sozluk sozluk = new Sozluk();
        public void Baslat()
        {
            OyuncuBilgileriniAl();
            tahta.Olustur();
            tahta.Ciz();
            torba.Doldur();
            sozluk.olustur();
            OyuncularaTasDagit();

            OyuncuIndex = 0;
            ilkHamle = true;
            Oynat();
        }
        public GirdiBilgisi GirilenKoordinatVeHarfler()
        {
            GirdiBilgisi bilgi = new GirdiBilgisi();

            Console.WriteLine("Başlangıç satırı, sütunu, bitiş satırı, sütunu ve kelimeyi aralarına virgül koyarak giriniz (örn: 1,2,1,6,kelime): ");
            string[] input = Console.ReadLine().Split(',');
            bilgi.satir1 = int.Parse(input[0]);
            bilgi.sutun1 = int.Parse(input[1]);
            bilgi.satir2 = int.Parse(input[2]);
            bilgi.sutun2 = int.Parse(input[3]);
            string girilenKelime = input[4].ToUpper();
            bilgi.harfler = girilenKelime.ToCharArray();
            bilgi.harflerJokerDegis = girilenKelime.ToCharArray(); // Joker harfleri değiştirmek için kullanılacak

            for (int i = 0; i < bilgi.harfler.Length; i++)
            {
                if (bilgi.harfler[i] == '*')
                {
                    Console.Write($"Joker yerine kullanmak istediğiniz harfi giriniz -->  ");
                    char secim = Char.Parse(Console.ReadLine().ToUpper());
                    bilgi.harflerJokerDegis[i] = secim; // Joker harfi değiştirilir    
                }
            }
            return bilgi;
        }
        public bool GirilenInputGecerliMi(GirdiBilgisi girdi, Oyuncu oyuncu, bool ilhamle)
        {
            string girilenKelimejokerli = new string(girdi.harflerJokerDegis); // Joker harfleri değiştirilmiş kelime
            Koordinat basla = new Koordinat();
            basla.ata(girdi.satir1, girdi.sutun1);
            Koordinat bitir = new Koordinat();
            bitir.ata(girdi.satir2, girdi.sutun2);
            bool hamlegecersiz = false;

            // Hatalar tahtanın en üst satırının üzerinde gösterilir, koordinatların ve kelimeyi girdiğimiz kısmın hemen altında.

            if (tahta.gecerliMi(basla, bitir, girdi.harfler, ilhamle) == false)
            {
                hamlegecersiz = true;
            }
            if (oyuncu.girilenHarflereSahipMi(girdi.harfler) == false)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Bu harfler elinizde yok.");
                Console.ResetColor();
                hamlegecersiz = true;
            }
            if (sozluk.KelimeVarMi(girilenKelimejokerli) == false)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Bu kelime sözlükte yok.");
                Console.ResetColor();
                hamlegecersiz = true;
            }
            return hamlegecersiz;
        }
        public bool OyunBittiMi()
        {
            if (torba.bosMu() == true)
            {
                foreach (Oyuncu o in oyuncular)
                {
                    if (o.TaslarBittiMi() == true)
                        return true; // Eğer bir oyuncunun taşları bitti ise oyun bitmiştir
                }
            }
            return false;
        }

        public void OyuncuBilgileriniAl()
        {
            for (int i = 0; i < 2; i++)
            {
                string ad, soyad;
                int yas;
                Oyuncu o = new Oyuncu();
                Console.Write($"{i + 1}.Oyuncu adınızı giriniz : ");
                ad = Console.ReadLine();
                Console.Write($"{i + 1}.Oyuncu soyadınızı giriniz: ");
                soyad = Console.ReadLine();
                Console.Write($"{i + 1}.Oyuncu yaşınızı giriniz: ");
                yas = int.Parse(Console.ReadLine());
                Console.WriteLine();
                o.BilgileriniGir(ad, soyad, yas);
                o.taslar = new List<HarfTasi>();
                o.skor = 0;
                oyuncular.Add(o);
            }
        }

        public void OyuncularaTasDagit()
        {
            foreach (Oyuncu o in oyuncular)
            {
                while (o.taslar.Count < 7 && torba.bosMu() == false)
                {
                    HarfTasi t = torba.HarfCek();
                    if (t != null)
                        o.taslar.Add(t);
                }
            }
        }
        public void taslariYazdir()
        {
            foreach (Oyuncu oyuncu in oyuncular)
            {
                Console.WriteLine();
                Console.WriteLine($"{oyuncu.ad} Tasları:");
                foreach (HarfTasi tas in oyuncu.taslar)
                {
                    if (tas != null)
                        Console.WriteLine($"{tas.harf}:{tas.puan}");
                }
                Console.WriteLine();
            }
        }
        public void skorlarıYazdir()
        {
            Console.WriteLine("------------------");
            Console.WriteLine("Puanlar:");
            foreach (Oyuncu oyuncu in oyuncular)
            {
                Console.Write($"{oyuncu.ad}:{oyuncu.skor}---");
            }
            Console.WriteLine();
            Console.WriteLine("------------------");
        }

        public void Oynat()
        {
            while (OyunBittiMi() == false)
            {
                taslariYazdir();
                skorlarıYazdir();
                Oyuncu o = oyuncular[OyuncuIndex];
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nSıradaki oyuncu: {o.ad} ");
                Console.ResetColor();

                GirdiBilgisi girdi = GirilenKoordinatVeHarfler();
                //GirilenKoordinatVeHarfler().satir1 yazmak yerine girdi diye eleman tanımladım.

                string girilenKelimejokerli = new string(girdi.harflerJokerDegis); // Joker harfleri değiştirilmiş kelime

                //alttaki methodlarda parametre olarak kullanmak için değişkeni <GirilenKoordinatVeHarfler();> metodunun dışında tanımladım.

                if (GirilenInputGecerliMi(girdi, o, ilkHamle) == true)
                {
                    OyuncuIndex++;
                    if (OyuncuIndex >= oyuncular.Count) // Eğer son oyuncuya geldiysek, sırayı başa al
                        OyuncuIndex = 0;
                }
                else
                {
                    // Puanı hesapla ve oyuncuya ekle
                    int puan = tahta.PuanHesapla(girdi.satir1, girdi.sutun1, girdi.satir2, girdi.sutun2, girdi.harfler);
                    o.skor += puan;

                    // Tahtaya harfleri yerleştir
                    tahta.HucresiniGuncelle(girdi.satir1, girdi.sutun1, girdi.satir2, girdi.sutun2, girdi.harflerJokerDegis);

                    // Oyuncunun elinden harfleri çıkar
                    o.girilenHarfleriCikar(girdi.harfler);

                    // Yeni taşları ekle
                    o.TaslariTamamla(torba);

                    ilkHamle = false; // İlk hamle tamamlandı, artık ilk hamle değil
                    OyuncuIndex++;
                    if (OyuncuIndex >= oyuncular.Count) // Eğer son oyuncuya geldiysek, sırayı başa al
                        OyuncuIndex = 0;
                }
                tahta.Ciz();
            }

            Console.WriteLine("\nOyun bitti!");
        }
    }
}
