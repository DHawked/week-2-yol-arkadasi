using System;

namespace YolArkadasi
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== YOL ARKADAŞI - TATİL UYGULAMASI ===");
            Console.WriteLine("Hoş geldiniz! 3 günlük tatil planınız için size yardımcı olacağız.\n");

            bool devamEt = true;

            while (devamEt)
            {
                try
                {
                    // Lokasyon seçimi
                    string lokasyon = LokasyonSecimi();
                    
                    // Kişi sayısı alma
                    int kisiSayisi = KisiSayisiAlma();
                    
                    // Lokasyon bilgilerini göster
                    LokasyonBilgileriniGoster(lokasyon);
                    
                    // Ulaşım seçimi
                    string ulasimSecimi = UlasimSecimi();
                    
                    // Toplam fiyat hesaplama ve göster
                    ToplamFiyatHesaplaVeGoster(lokasyon, kisiSayisi, ulasimSecimi);
                    
                    // Başka tatil planlamak isteyip istemediğini sor
                    devamEt = BaskaTatilPlanlamak();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Bir hata oluştu: {ex.Message}");
                }
            }

            Console.WriteLine("\nİyi günler! Tatil planınızı gerçekleştirmenizi dileriz!");
            Console.WriteLine("Çıkmak için bir tuşa basın...");
            Console.ReadKey();
        }

        static string LokasyonSecimi()
        {
            string lokasyon;
            bool gecerliLokasyon = false;

            do
            {
                Console.WriteLine("Mevcut lokasyonlarımız:");
                Console.WriteLine("1 - Bodrum (Paket başlangıç fiyatı: 4000 TL)");
                Console.WriteLine("2 - Marmaris (Paket başlangıç fiyatı: 3000 TL)");
                Console.WriteLine("3 - Çeşme (Paket başlangıç fiyatı: 5000 TL)");
                Console.Write("\nGitmek istediğiniz lokasyonu yazınız: ");
                
                lokasyon = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(lokasyon))
                {
                    Console.WriteLine("Hata: Lokasyon adı boş olamaz!");
                    continue;
                }

                // Büyük-küçük harf duyarlılığını ortadan kaldır
                lokasyon = lokasyon.ToLower();

                if (lokasyon == "bodrum" || lokasyon == "marmaris" || lokasyon == "çeşme" || lokasyon == "cesme")
                {
                    gecerliLokasyon = true;
                    // Lokasyon adını düzgün formatta geri döndür
                    switch (lokasyon)
                    {
                        case "bodrum":
                            return "Bodrum";
                        case "marmaris":
                            return "Marmaris";
                        case "çeşme":
                        case "cesme":
                            return "Çeşme";
                    }
                }
                else
                {
                    Console.WriteLine("Hata: Geçersiz lokasyon seçimi!");
                    Console.WriteLine("Lütfen sadece şu lokasyonlardan birini seçiniz: Bodrum, Marmaris, Çeşme");
                }
            } while (!gecerliLokasyon);

            return lokasyon;
        }

        static int KisiSayisiAlma()
        {
            int kisiSayisi;
            bool gecerliSayi = false;

            do
            {
                Console.Write("\nKaç kişi için tatil planlamak istiyorsunuz? ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out kisiSayisi) && kisiSayisi > 0)
                {
                    gecerliSayi = true;
                }
                else
                {
                    Console.WriteLine("Hata: Lütfen geçerli bir kişi sayısı giriniz (pozitif tam sayı)!");
                }
            } while (!gecerliSayi);

            return kisiSayisi;
        }

        static void LokasyonBilgileriniGoster(string lokasyon)
        {
            Console.WriteLine($"\n=== {lokasyon.ToUpper()} TATİL BİLGİLERİ ===");
            
            switch (lokasyon)
            {
                case "Bodrum":
                    Console.WriteLine("Bodrum'da yapabilecekleriniz:");
                    Console.WriteLine("- Bodrum Kalesi ve Sualtı Arkeoloji Müzesi ziyareti");
                    Console.WriteLine("- Bodrum Marina'da yat turu");
                    Console.WriteLine("- Gündoğan ve Bitez plajlarında deniz keyfi");
                    Console.WriteLine("- Bodrum çarşısında alışveriş");
                    Console.WriteLine("- Gece hayatı ve eğlence mekanları");
                    break;
                case "Marmaris":
                    Console.WriteLine("Marmaris'te yapabilecekleriniz:");
                    Console.WriteLine("- Marmaris Kalesi ve Arkeoloji Müzesi");
                    Console.WriteLine("- İçmeler ve Turunç plajları");
                    Console.WriteLine("- Dalyan Kaunos antik kenti turu");
                    Console.WriteLine("- Marmaris çarşısında alışveriş");
                    Console.WriteLine("- Tekne turları ve su sporları");
                    break;
                case "Çeşme":
                    Console.WriteLine("Çeşme'de yapabilecekleriniz:");
                    Console.WriteLine("- Çeşme Kalesi ve müze ziyareti");
                    Console.WriteLine("- Altınkum ve Ilıca plajları");
                    Console.WriteLine("- Alaçatı rüzgar sörfü");
                    Console.WriteLine("- Çeşme çarşısında alışveriş");
                    Console.WriteLine("- Termal kaplıcalar");
                    break;
            }
        }

        static string UlasimSecimi()
        {
            string secim;
            bool gecerliSecim = false;

            do
            {
                Console.WriteLine("\n=== ULAŞIM SEÇENEKLERİ ===");
                Console.WriteLine("1 - Kara yolu (Kişi başı ulaşım tutarı gidiş-dönüş: 1500 TL)");
                Console.WriteLine("2 - Hava yolu (Kişi başı ulaşım tutarı gidiş-dönüş: 4000 TL)");
                Console.Write("\nLütfen yukarıdaki seçeneklerden bir tanesini seçiniz (1 veya 2): ");
                
                secim = Console.ReadLine()?.Trim();

                if (secim == "1" || secim == "2")
                {
                    gecerliSecim = true;
                }
                else
                {
                    Console.WriteLine("Hata: Geçersiz seçim! Lütfen sadece '1' veya '2' giriniz.");
                }
            } while (!gecerliSecim);

            return secim;
        }

        static void ToplamFiyatHesaplaVeGoster(string lokasyon, int kisiSayisi, string ulasimSecimi)
        {
            Console.WriteLine("\n=== FİYAT HESAPLAMA ===");
            
            // Lokasyon paket fiyatı
            int paketFiyati = 0;
            switch (lokasyon)
            {
                case "Bodrum":
                    paketFiyati = 4000;
                    break;
                case "Marmaris":
                    paketFiyati = 3000;
                    break;
                case "Çeşme":
                    paketFiyati = 5000;
                    break;
            }

            // Ulaşım fiyatı
            int ulasimFiyati = ulasimSecimi == "1" ? 1500 : 4000;
            string ulasimTuru = ulasimSecimi == "1" ? "Kara yolu" : "Hava yolu";

            // Toplam hesaplama
            int toplamPaketFiyati = paketFiyati * kisiSayisi;
            int toplamUlasimFiyati = ulasimFiyati * kisiSayisi;
            int genelToplam = toplamPaketFiyati + toplamUlasimFiyati;

            // Fiyat detaylarını göster
            Console.WriteLine($"Lokasyon: {lokasyon}");
            Console.WriteLine($"Kişi sayısı: {kisiSayisi}");
            Console.WriteLine($"Ulaşım türü: {ulasimTuru}");
            Console.WriteLine($"Paket fiyatı (kişi başı): {paketFiyati:N0} TL");
            Console.WriteLine($"Ulaşım fiyatı (kişi başı): {ulasimFiyati:N0} TL");
            Console.WriteLine($"Toplam paket fiyatı: {toplamPaketFiyati:N0} TL");
            Console.WriteLine($"Toplam ulaşım fiyatı: {toplamUlasimFiyati:N0} TL");
            Console.WriteLine($"GENEL TOPLAM: {genelToplam:N0} TL");
        }

        static bool BaskaTatilPlanlamak()
        {
            string cevap;
            bool gecerliCevap = false;

            do
            {
                Console.Write("\nBaşka bir tatil planlamak ister misiniz? (E/H): ");
                cevap = Console.ReadLine()?.Trim().ToUpper();

                if (cevap == "E" || cevap == "EVET")
                {
                    Console.WriteLine("\n" + new string('=', 50));
                    return true;
                }
                else if (cevap == "H" || cevap == "HAYIR")
                {
                    return false;
                }
                else
                {
                    Console.WriteLine("Hata: Lütfen 'E' (Evet) veya 'H' (Hayır) giriniz.");
                }
            } while (!gecerliCevap);

            return false;
        }
    }
}
