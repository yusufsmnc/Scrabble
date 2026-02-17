using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scrabble

{
    public class Tahta
    {

        public TahtaHucresi[,] hucreler = new TahtaHucresi[15, 15];

        public void Olustur()
        {
            for (int i = 0; i < 15; i++)
            {
                for (int j = 0; j < 15; j++)
                {
                    hucreler[i, j] = new TahtaHucresi();
                    hucreler[i, j].tas = null; // bütün hücreler başlangıçta boş
                    hucreler[i, j].carpan = 'N'; // Normal
                    hucreler[i, j].carpanPuani = 1; // Normal
                    hucreler[i, j].kullanildiMi = false; // Kullanılmadı
                }
            }
            #region özel hücreler
            hucreler[0, 2].carpan = 'K';
            hucreler[0, 2].carpanPuani = 3;
            hucreler[0, 5].carpan = 'H';
            hucreler[0, 5].carpanPuani = 2;
            hucreler[0, 9].carpan = 'H';
            hucreler[0, 9].carpanPuani = 2;
            hucreler[0, 12].carpan = 'K';
            hucreler[0, 12].carpanPuani = 3;
            hucreler[1, 1].carpan = 'H';
            hucreler[1, 1].carpanPuani = 3;
            hucreler[1, 6].carpan = 'H';
            hucreler[1, 6].carpanPuani = 2;
            hucreler[1, 8].carpan = 'H';
            hucreler[1, 8].carpanPuani = 2;
            hucreler[1, 13].carpan = 'H';
            hucreler[1, 13].carpanPuani = 3;
            hucreler[2, 0].carpan = 'K';
            hucreler[2, 0].carpanPuani = 3;
            hucreler[2, 7].carpan = 'K';
            hucreler[2, 7].carpanPuani = 2;
            hucreler[2, 14].carpan = 'K';
            hucreler[2, 14].carpanPuani = 3;
            hucreler[3, 3].carpan = 'K';
            hucreler[3, 3].carpanPuani = 2;
            hucreler[3, 11].carpan = 'K';
            hucreler[3, 11].carpanPuani = 2;
            hucreler[4, 4].carpan = 'H';
            hucreler[4, 4].carpanPuani = 3;
            hucreler[4, 10].carpan = 'H';
            hucreler[4, 10].carpanPuani = 3;
            hucreler[5, 0].carpan = 'H';
            hucreler[5, 0].carpanPuani = 2;
            hucreler[5, 5].carpan = 'H';
            hucreler[5, 5].carpanPuani = 2;
            hucreler[5, 9].carpan = 'H';
            hucreler[5, 9].carpanPuani = 2;
            hucreler[5, 14].carpan = 'H';
            hucreler[5, 14].carpanPuani = 2;
            hucreler[6, 1].carpan = 'H';
            hucreler[6, 1].carpanPuani = 2;
            hucreler[6, 6].carpan = 'H';
            hucreler[6, 6].carpanPuani = 2;
            hucreler[6, 8].carpan = 'H';
            hucreler[6, 8].carpanPuani = 2;
            hucreler[6, 13].carpan = 'H';
            hucreler[6, 13].carpanPuani = 2;
            hucreler[7, 2].carpan = 'K';
            hucreler[7, 2].carpanPuani = 2;
            hucreler[7, 13].carpan = 'K';
            hucreler[7, 13].carpanPuani = 2;
            hucreler[8, 1].carpan = 'H';
            hucreler[8, 1].carpanPuani = 2;
            hucreler[8, 6].carpan = 'H';
            hucreler[8, 6].carpanPuani = 2;
            hucreler[8, 8].carpan = 'H';
            hucreler[8, 8].carpanPuani = 2;
            hucreler[8, 13].carpan = 'H';
            hucreler[8, 13].carpanPuani = 2;
            hucreler[9, 0].carpan = 'H';
            hucreler[9, 0].carpanPuani = 2;
            hucreler[9, 5].carpan = 'H';
            hucreler[9, 5].carpanPuani = 2;
            hucreler[9, 9].carpan = 'H';
            hucreler[9, 9].carpanPuani = 2;
            hucreler[9, 14].carpan = 'H';
            hucreler[9, 14].carpanPuani = 2;
            hucreler[10, 4].carpan = 'H';
            hucreler[10, 4].carpanPuani = 3;
            hucreler[10, 10].carpan = 'H';
            hucreler[10, 10].carpanPuani = 3;
            hucreler[11, 3].carpan = 'K';
            hucreler[11, 3].carpanPuani = 2;
            hucreler[11, 11].carpan = 'K';
            hucreler[11, 11].carpanPuani = 2;
            hucreler[12, 0].carpan = 'K';
            hucreler[12, 0].carpanPuani = 3;
            hucreler[12, 7].carpan = 'K';
            hucreler[12, 7].carpanPuani = 2;
            hucreler[12, 14].carpan = 'K';
            hucreler[12, 14].carpanPuani = 3;
            hucreler[13, 1].carpan = 'H';
            hucreler[13, 1].carpanPuani = 3;
            hucreler[13, 6].carpan = 'H';
            hucreler[13, 6].carpanPuani = 2;
            hucreler[13, 9].carpan = 'H';
            hucreler[13, 9].carpanPuani = 2;
            hucreler[13, 13].carpan = 'H';
            hucreler[13, 13].carpanPuani = 3;
            hucreler[14, 2].carpan = 'K';
            hucreler[14, 2].carpanPuani = 3;
            hucreler[14, 5].carpan = 'H';
            hucreler[14, 5].carpanPuani = 2;
            hucreler[14, 9].carpan = 'H';
            hucreler[14, 9].carpanPuani = 2;
            hucreler[14, 12].carpan = 'K';
            hucreler[14, 12].carpanPuani = 3;
            #endregion
        }
        public void Ciz()
        {
            Console.Write("    "); // sutun numaralarını yazdırmak için boşluk
            for (int j = 0; j < 15; j++)
                Console.Write($" {j,2} "); // sutun numaraları için (2) iki karakterlik bir alan 
            Console.WriteLine();

            for (int i = 0; i < 15; i++) // satir döngüsü
            {
                Console.Write("   +"); // satir başında + işareti
                for (int j = 0; j < 15; j++)
                    Console.Write("---+"); // her hücre için ---+ yazdırırız
                Console.WriteLine();

                Console.Write($"{i,2} |"); // satir numaraları için iki karakterlik bir alan
                for (int j = 0; j < 15; j++) // sutun döngüsü
                {
                    if (hucreler[i, j].tas != null)
                        Console.Write($" {hucreler[i, j].tas.harf} |");
                    else if (hucreler[i, j].kullanildiMi == false && hucreler[i, j].carpan == 'H')
                        Console.Write($"H{hucreler[i, j].carpanPuani} |");
                    else if (hucreler[i, j].kullanildiMi == false && hucreler[i, j].carpan == 'K')
                        Console.Write($"K{hucreler[i, j].carpanPuani} |");
                    else
                        Console.Write("   |");
                }
                Console.WriteLine();
            }

            Console.Write("   +");  // tahtanın en altındaki + işareti
            for (int j = 0; j < 15; j++)
                Console.Write("---+"); // her hücre için ---+ yazdırırız
            Console.WriteLine();
        }

        public bool gecerliMi(Koordinat baslangic, Koordinat bitis, char[] girilenHarfler, bool ilkHamlemi)
        {
            int baslangicSatir = baslangic.satir;
            int bitisSatir = bitis.satir;
            int baslangicSutun = baslangic.sutun;
            int bitisSutun = bitis.sutun;

            if (baslangicSatir != bitisSatir && baslangicSutun != bitisSutun) // çarpraz hamle kontrolü
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Harfler yatay yada dikey yerleştirilmelidir.");
                Console.ResetColor();
                return false;
            }
            // girilen harf sayisi ve hüçre sayisi eşit mi
            int uzunluk;
            if (baslangicSatir == bitisSatir)  //yatay
            {
                if (bitisSutun > baslangicSutun)
                    uzunluk = bitisSutun - baslangicSutun + 1;
                else
                    uzunluk = baslangicSutun - bitisSutun + 1;
            }
            else                             //dikey
            {
                if (bitisSatir > baslangicSatir)
                    uzunluk = bitisSatir - baslangicSatir + 1;
                else
                    uzunluk = baslangicSatir - bitisSatir + 1;
            }
            if (girilenHarfler.Length != uzunluk)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Koordinatlar Ve Kelime Uzunluğu Eşleşmiyor.");
                Console.ResetColor();
                return false;
            }
            // hücreler dolu mu

            bool hucreDoluMu = false;
            if (baslangicSatir == bitisSatir) // yatay
            {
                int baslangicKolon, bitisKolon;
                if (baslangicSutun < bitisSutun)         // harflerin sağdan sola doğru gitmesi
                {
                    baslangicKolon = baslangicSutun;
                    bitisKolon = bitisSutun;
                }
                else
                {
                    baslangicKolon = bitisSutun;
                    bitisKolon = baslangicSutun;
                }
                for (int j = baslangicKolon; j <= bitisKolon; j++)
                {
                    if (hucreler[baslangicSatir, j].tas != null) // hücre dolu mu
                        hucreDoluMu = true;
                }
            }
            else //dikey
            {
                int baslangicSatir2, bitisSatir2;
                if (baslangicSatir < bitisSatir)
                {
                    baslangicSatir2 = baslangicSatir;
                    bitisSatir2 = bitisSatir;
                }
                else
                {
                    baslangicSatir2 = bitisSatir;
                    bitisSatir2 = baslangicSatir;
                }
                for (int j = baslangicSatir2; j <= bitisSatir2; j++)
                {
                    if (hucreler[j, baslangicSutun].tas != null) // hücre dolu mu
                        hucreDoluMu = true;
                }
            }
            if (hucreDoluMu == true)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Belirtilen Konumda Zaten Harf var");
                Console.ResetColor();
                return false;
            }
            if (ilkHamlemi == false) //ilk hamle değilse
            {
                bool temasVarMi = false;
                if (baslangicSatir == bitisSatir) //yatay
                {
                    int baslangicKolon, bitisKolon;    // soldan sağa doğru gitmesi için
                    if (baslangicSutun < bitisSutun)
                    {
                        baslangicKolon = baslangicSutun;
                        bitisKolon = bitisSutun;
                    }
                    else
                    {
                        baslangicKolon = bitisSutun;  // sağdan sola doğru gitmesi için
                        bitisKolon = baslangicSutun;
                    }
                    for (int j = baslangicKolon; j <= bitisKolon; j++)
                    {
                        if ((baslangicSatir > 0 && hucreler[baslangicSatir - 1, j].tas != null) || (baslangicSatir < 14 && hucreler[baslangicSatir + 1, j].tas != null) || (j > 0 && hucreler[baslangicSatir, j - 1].tas != null) || (j < 14 && hucreler[baslangicSatir, j + 1].tas != null))
                            temasVarMi = true; //her bir hücrenin sağ-sol-üst-alt komşusu varmı diye kontrol ederiz
                    }                          // eğer girdimiz taş 0.0 noktasında ise onun üst ve sol komşusu olmadığı için kontrol etmemize gerek yoktur
                                               // Kenarda yada köşede olan diğer taşlar içinde benzer durum geçerlidir, 0 dan ve 14 den küçük eşitsizlikler bu yüzdendir
                }
                else //dikey
                {
                    int baslangicSatir2, bitisSatir2;
                    if (baslangicSatir < bitisSatir)       // yukarıdan aşağıya doğru gitmesi için
                    {
                        baslangicSatir2 = baslangicSatir;
                        bitisSatir2 = bitisSatir;
                    }
                    else                                  // aşağıdan yukarıya doğru gitmesi için
                    {
                        baslangicSatir2 = bitisSatir;
                        bitisSatir2 = baslangicSatir;
                    }

                    for (int j = baslangicSatir2; j <= bitisSatir2; j++)
                    {
                        if ((baslangicSutun > 0 && hucreler[j, baslangicSutun - 1].tas != null) || (baslangicSutun < 14 && hucreler[j, baslangicSutun + 1].tas != null) || (j > 0 && hucreler[j - 1, baslangicSutun].tas != null) || (j < 14 && hucreler[j + 1, baslangicSutun].tas != null))
                            temasVarMi = true;
                    }
                }
                if (temasVarMi == false)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Harfler birbirine temas etmiyor.");
                    Console.ResetColor();
                    return false;
                }
            }
            return true;
        }
        public int PuanHesapla(int satir1, int sutun1, int satir2, int sutun2, char[] harfler)
        {
            int toplamPuan = 0;
            int KelimeCarpani = 1;

            int harfCarpani = 1;
            int sayac = 0;  // Girilen harflerin sayacı

            // Yatay mı dikey mi 
            bool yatay = false;
            if (satir1 == satir2)
                yatay = true;  // Yatay 

            else if (sutun1 == sutun2)
                yatay = false; // Dikey 


            Dictionary<char, int> harfPuani = new Dictionary<char, int>()
            {
            {'A', 1}, {'B', 3}, {'C', 4}, {'Ç', 4}, {'D', 3},
            {'E', 1}, {'F', 7}, {'G', 5}, {'Ğ', 8}, {'H', 5},
            {'I', 2}, {'İ', 1}, {'J', 10}, {'K', 1}, {'L',1},
            {'M', 2}, {'N', 1}, {'O', 2}, {'Ö', 7}, {'P', 5},
            {'R', 1}, {'S', 2}, {'Ş', 4}, {'T', 1}, {'U', 2},
            {'Ü', 3}, {'V', 7}, {'Y', 3}, {'Z', 4}, {'*', 0}
            };

            // yatay
            if (yatay == true)
            {
                int bas = sutun1;
                int son = sutun2;
                int artis;
                if (sutun2 > sutun1)
                    artis = 1; // Soldan sağa
                else
                    artis = -1; // Sağdan sola

                int i = bas;
                while ((artis == 1 && i <= son) || (artis == -1 && i >= son))
                {
                    char harf = harfler[sayac];  // Harf
                    int puan = 0;


                    if (harfPuani.ContainsKey(harf) == true)
                        puan = harfPuani[harf];  // Harfin puanı

                    if (hucreler[satir1, i].carpan == 'K')
                        KelimeCarpani *= hucreler[satir1, i].carpanPuani; // Kelime çarpanı

                    else if (hucreler[satir1, i].carpan == 'H')
                        harfCarpani = hucreler[satir1, i].carpanPuani; // Harf çarpanı

                    toplamPuan += puan * harfCarpani;


                    i += artis;
                    sayac++;
                }
            }
            // Eğer dikey bir yerleştirme ise
            else
            {
                int bas = satir1;
                int son = satir2;
                int artis;

                if (satir2 > satir1)
                    artis = 1; // Yukarıdan aşağıya

                else
                    artis = -1; // Aşağıdan yukarıya

                int i = bas;
                while ((artis == 1 && i <= son) || (artis == -1 && i >= son))
                {
                    char harf = harfler[sayac];
                    int puan = 0;


                    if (harfPuani.ContainsKey(harf))
                        puan = harfPuani[harf];  // Harfin puanı

                    if (hucreler[i, sutun1].carpan == 'K')
                        KelimeCarpani *= hucreler[i, sutun1].carpanPuani; // Kelime çarpanı

                    else if (hucreler[i, sutun1].carpan == 'H')
                        harfCarpani = hucreler[i, sutun1].carpanPuani; // Harf çarpanı

                    // Harf puanını ve çarpanları hesapla
                    toplamPuan += puan * harfCarpani;
                    i += artis;
                    sayac++;
                }
            }

            return toplamPuan * KelimeCarpani;
        }
        public void HucresiniGuncelle(int satir1, int sutun1, int satir2, int sutun2, char[] harfler)
        {
            // Yatay mı dikey mi 
            bool yatay = false;
            if (satir1 == satir2)
                yatay = true;  // Yatay yerleştirme
            else if (sutun1 == sutun2)
                yatay = false; // Dikey yerleştirme

            // Hücreleri güncelleme işlemi
            int sayac = 0;  // Harf sayacını takip ederiz

            // Yatay yerleştirme
            if (yatay == true)
            {
                int bas = sutun1;
                int son = sutun2;
                int artis;

                if (sutun1 < sutun2) // soldan sağa doğru yerleştirme
                    artis = 1; // artış yönü

                else // sağdan sola doğru yerleştirme
                    artis = -1; // azalış yönü

                int i = bas; // başlangıç hüçresi
                while ((artis == 1 && i <= son) || (artis == -1 && i >= son))
                {
                    char harf = harfler[sayac];
                    hucreler[satir1, i].tas = new HarfTasi(); // NULL EXCEPTİON hatasından kaçınmak için
                    hucreler[satir1, i].tas.harf = harf;
                    hucreler[satir1, i].carpan = 'N';
                    hucreler[satir1, i].carpanPuani = 1;
                    hucreler[satir1, i].kullanildiMi = true; // Kullanıldı
                    i += artis;
                    sayac++;
                }
            }
            // Dikey yerleştirme
            else
            {
                int bas = satir1;
                int son = satir2;
                int artis;

                if (satir2 > satir1)
                    artis = 1; // Yukarıdan aşağıya
                else
                    artis = -1; // Aşağıdan yukarıya

                int i = bas;
                while ((artis == 1 && i <= son) || (artis == -1 && i >= son))
                {
                    char harf = harfler[sayac];
                    hucreler[i, sutun1].tas = new HarfTasi();
                    hucreler[i, sutun1].tas.harf = harf;
                    hucreler[i, sutun1].carpan = 'N';
                    hucreler[i, sutun1].carpanPuani = 1;
                    hucreler[i, sutun1].kullanildiMi = true; // Kullanıldı
                    i += artis;
                    sayac++;
                }
            }
        }
    }
}

