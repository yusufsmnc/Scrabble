# Scrabble Oyunu

Bu proje, C# konsol uygulaması olarak geliştirilmiş bir Scrabble (Kelime Oyunu) uygulamasıdır.

## 📋 Proje Hakkında

İki oyunculu, Türkçe kelime tabanlı bir masa oyunu uygulamasıdır. Oyuncular ellerindeki harf taşlarını kullanarak tahtada kelimeler oluşturur ve puan kazanırlar.

## 🎮 Özellikler

- **İki Oyunculu Mod**: Sıra tabanlı oyun sistemi
- **Harf Torbası**: Rastgele harf çekme mekanizması
- **Puan Hesaplama**: Harf değerlerine göre otomatik puan hesaplama
- **Joker Sistem**: '*' karakteri ile joker harf kullanımı
- **Sözlük Doğrulama**: Girilen kelimelerin geçerliliğini kontrol eder
- **Renkli Konsol Arayüzü**: Kullanıcı dostu görsel geri bildirim
- **Özel Hücreler**: Harf ve kelime çarpanı içeren bonus hücreler (H2, H3, K2, K3)
- **15x15 Oyun Tahtası**: Standart Scrabble tahta boyutu

## 🛠️ Teknolojiler

- **Dil**: C# 7.3
- **Framework**: .NET Framework 4.7.2
- **Platform**: Windows Console Application

## 📁 Proje Yapısı

```
├── Program.cs           # Uygulama başlangıç noktası
├── Oyun.cs             # Ana oyun mantığı ve akış kontrolü
├── Tahta.cs            # Oyun tahtası yönetimi ve çizimi
├── TahtaHucresi.cs     # Tahta hücre yapısı
├── Oyuncu.cs           # Oyuncu bilgileri ve işlemleri
├── HarfTasi.cs         # Harf taşı sınıfı
├── Torba.cs            # Harf torbası ve dağıtım
├── Sozluk.cs           # Kelime doğrulama sistemi
├── Koordinat.cs        # Koordinat işlemleri
├── kelime-listesi.txt  # Türkçe kelime sözlüğü
└── README.md           # Proje dokümantasyonu
```

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler
- Visual Studio 2017 veya üzeri
- .NET Framework 4.7.2 veya üzeri
- Windows işletim sistemi

### Adımlar

1. **Projeyi klonlayın veya indirin**

2. **Visual Studio ile açın**
   - `sln` dosyasını Visual Studio ile açın

3. **Kelime listesi dosyasını ekleyin**
   - Proje dizinine `kelime-listesi.txt` dosyasını ekleyin
   - Her satıra bir kelime yazın (Türkçe karakterler desteklenir)

4. **Projeyi çalıştırın**
   - **F5** tuşuna basarak veya **Debug > Start Debugging** menüsünden çalıştırın

## 🎯 Nasıl Oynanır?

### Oyun Başlangıcı
1. Oyun başladığında her iki oyuncu için bilgileri girin:
   - Ad
   - Soyad
   - Yaş

2. Her oyuncuya otomatik olarak 7 harf taşı dağıtılır

### Hamle Yapma
3. Sıra gelen oyuncu, koordinatları ve kelimeyi şu formatta girer:
```
başlangıç_satır,başlangıç_sütun,bitiş_satır,bitiş_sütun,kelime
```

**Örnek Kullanım:**
```
7,7,7,11,MERHABA
```
Bu komut, 7. satır 7. sütundan başlayarak yatay olarak "MERHABA" kelimesini yerleştirir.

### Joker Kullanımı
4. Eğer kelimede joker harf (`*`) varsa:
   - Sistem hangi harfi temsil edeceğini sorar
   - İstediğiniz harfi girin
   - Joker harf 0 puan değerindedir

### Oyun Akışı
5. Her hamleden sonra:
   - Kelime geçerliliği kontrol edilir (sözlük)
   - Harfler oyuncunun elinde var mı kontrol edilir
   - Puan hesaplanır ve skorlara eklenir
   - Kullanılan harfler oyuncunun elinden çıkarılır
   - Yeni harfler torbadan çekilir
   - Tahta güncellenir

### Oyun Bitişi
6. Oyun şu durumlarda sona erer:
   - Torba boşalır VE
   - Bir oyuncunun taşları tamamen biter

## 📊 Puan Sistemi

### Harf Puanları
| Harf | Puan | Adet | Harf | Puan | Adet |
|------|------|------|------|------|------|
| A    | 1    | 12   | N    | 1    | 5    |
| B    | 3    | 2    | O    | 2    | 3    |
| C    | 4    | 2    | Ö    | 7    | 1    |
| Ç    | 4    | 2    | P    | 5    | 1    |
| D    | 3    | 2    | R    | 1    | 6    |
| E    | 1    | 8    | S    | 2    | 3    |
| F    | 7    | 1    | Ş    | 4    | 2    |
| G    | 5    | 1    | T    | 1    | 5    |
| Ğ    | 8    | 1    | U    | 2    | 3    |
| H    | 5    | 1    | Ü    | 3    | 2    |
| I    | 2    | 4    | V    | 7    | 1    |
| İ    | 1    | 7    | Y    | 3    | 2    |
| J    | 10   | 1    | Z    | 4    | 2    |
| K    | 1    | 7    | *    | 0    | 2    |
| L    | 1    | 7    | M    | 2    | 4    |

### Bonus Hücreler
- **H2**: Harf puanını 2 katına çıkarır
- **H3**: Harf puanını 3 katına çıkarır
- **K2**: Kelime puanını 2 katına çıkarır
- **K3**: Kelime puanını 3 katına çıkarır

**Not:** Bonus hücreler sadece ilk kullanımda geçerlidir.

## 🏆 Oyun Kuralları

1. **İlk Hamle**: İlk kelime mutlaka tahtanın merkez karesinden (7,7) geçmelidir

2. **Kelime Yönü**: Kelimeler sadece yatay veya dikey olarak yerleştirilebilir (çapraz yasak)

3. **Bağlantı**: İlk hamleden sonraki tüm kelimeler, tahtada var olan kelimelerle en az bir harf temas etmelidir

4. **Geçerlilik**: 
   - Girilen kelime sözlükte bulunmalıdır
   - Oyuncunun elinde kullanmak istediği harfler olmalıdır
   - Hücre boş olmalıdır (üzerine yazılamaz)

5. **Koordinat Sistemi**: 
   - Satır ve sütunlar 0-14 arasında numaralandırılmıştır
   - Koordinatlar tahta üzerinde gösterilir

## 💡 Örnek Oyun Senaryosu

```
=== Oyun Başlangıcı ===
1.Oyuncu adınızı giriniz : Mehmet
1.Oyuncu soyadınızı giriniz: Tuğlu
1.Oyuncu yaşınızı giriniz: 20

2.Oyuncu adınızı giriniz : Ahmet
2.Oyuncu soyadınızı giriniz: Yılmaz
2.Oyuncu yaşınızı giriniz: 22

=== İlk Hamle ===
Yusuf Tasları:
M:2
E:1
R:1
H:5
A:1
B:3
A:1

Sıradaki oyuncu: Mehmet

Başlangıç satırı, sütunu, bitiş satırı, sütunu ve kelimeyi aralarına virgül koyarak giriniz 
(örn: 1,2,1,6,kelime): 
7,5,7,11,MERHABA

✓ Kelime yerleştirildi!
Puan: 15

=== İkinci Hamle ===
Ahmet Tasları:
K:1
A:1
L:1
E:1
M:2
İ:1
*:0

Sıradaki oyuncu: Ahmet

Başlangıç satırı, sütunu, bitiş satırı, sütunu ve kelimeyi aralarına virgül koyarak giriniz: 
8,7,11,7,KALE

✓ Kelime yerleştirildi!
Puan: 8
```

## 🐛 Bilinen Sorunlar ve Sınırlamalar

- Kelime listesi dosyası (`kelime-listesi.txt`) proje dizininde olmalıdır
- Oyun sadece iki oyunculu moddadır
- Pas geçme veya taş değiştirme özelliği bulunmamaktadır
- Çapraz kelime kontrolü yapılmamaktadır

## 👨‍💻 Geliştirici

Yusuf Somuncu

## 📄 Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

---

**Not:** Projeyi kullanmadan önce `kelime-listesi.txt` dosyasını oluşturmayı unutmayın!
