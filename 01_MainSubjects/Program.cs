// Temem Kavramlar Kısmı!

using System;
// System kütüphanesini projeye dahil eder (Console gibi şeyleri kullanmak için şart)

namespace _01_MainSubjects
    // Projenin isim alanı(namespace). Kodları gruplamak için kullanılır.
{
    internal class Program
        // Program adında bir sınıf tanımlanıyor. 
    {
        static void Main(string[] args)
            // Programın başladığı ana metod (entry point)
        {
            /*
             Bir kod bloğunu gruplamak için #region ve #endregion kullanırız.
             
             Konsola Yazı Yazdırma komutu 2 Tanedir:
                - Console.Write("Merhaba Dünya");
                - Console.WriteLine("Merhaba Dünya");

            !!! Write, aynı satırda kalır. WriteLine ise, bir alt satıra iner.

            C yazdığımızda karşımıza çıkan öneri listesi'ne biz IntelliSense diyoruz.
             */

            /*
                Değişkenler: Veriler üzerinde işlemler yapabilmemizi sağlayan geçici ram'de tutulan yazılım değerleridir. CamelCase şeklinde yazılır.


                CamelCase: Değişken veya metot isimlerinde kelimelerin bitişik yazılıp, heryeni kelimenin ilk harfinin büyük yazılmasıdır.
                    * adSoyad, kullaniciAdi, toplamFiyat
                Nasıl Yazılır? -> Değişken_türü Değişken_adı();
             */

            #region Başlangıç
                Console.Write("Merhaba Dünya12");
                Console.Read();
            #endregion

            #region YemekKategorisi

                Console.WriteLine("***** Yemek Kategorileri *****");
                Console.WriteLine();
                Console.WriteLine("1- Çorbalar");
                Console.WriteLine("2- Ana Yemekler");
                Console.WriteLine("3- Soğuk Başlangıçlar");
                Console.WriteLine("4- Salatalar");
                Console.WriteLine("5- Tatlılar");
                Console.WriteLine("6- İçecekler");
                Console.WriteLine();
                Console.WriteLine("***** Yemek Kategorileri *****");

                Console.Read();
            #endregion

            //// Değişkenler: Veriler üzerinde işlemler yapabilmemizi sağlayan geçici ramde
            //// tutulan yazılım değerleridir. CamelCase şeklinde yazılır!. 
            //// CamelCase: Değişken veya metot isimlerinde kelimelerin bitişik yazılıp, her yeni kelimenin ilk
            //// harfinin büyük yazılmasıdır. Örneğin: adSoyad, kullaniciAdi, toplamFiyat
            //// Nasıl Yazılır? -> Değişken_türü Değişken_adı();

            #region StringDeğişkenler

                string customerName;
                customerName = "Murat";
                Console.WriteLine(customerName);

                string customerSurname;
                string customerPhone;
                string customerEmail, district, city;

                customerName = "Ali";
                customerSurname = "Çınar";
                customerPhone = "+90 500 400 30 20";
                customerEmail = "deneme@gmail.com";
                district = "Kadıköy";
                city = "İstanbul";

                Console.WriteLine("**** Rezervasyon Kartı ****");
                Console.WriteLine();
                Console.WriteLine("--------------------------------------");
                Console.WriteLine("Müşteri: " + customerName + " " + customerSurname);
                Console.WriteLine("İletişim: " + customerPhone);
                Console.WriteLine("Email Adresi: " + customerEmail);
                Console.WriteLine($"Adres: {district} / {city}");
                Console.WriteLine("--------------------------------------");

                customerName = "Ayşegül";
                Console.WriteLine(customerName);


            #endregion


            #region IntDeğişkenler

            // Int: Sayısal türündeki değişkenlerdir.

            int number = 24;
            Console.WriteLine(number);

            int hamburgerPrice = 300;
            int cokePrice = 60;
            int waterPrice = 20;
            int friesPrice = 100;
            int pizzaPrice = 250;
            int lemonadePrice = 50;

            Console.WriteLine("**** Restoran Menü Fiyatı ****");
            Console.WriteLine();
            Console.WriteLine($"----Hamburger Fiyatı: {hamburgerPrice} TL");
            Console.WriteLine($"----Pizza Fiyatı: {pizzaPrice} TL");
            Console.WriteLine($"----Kızartma Fiyatı: {friesPrice} TL");
            Console.WriteLine($"----Su Fiyatı: {waterPrice} TL");
            Console.WriteLine($"----Kola Fiyatı: {cokePrice} TL");
            Console.WriteLine($"----Limonata Fiyatı: {lemonadePrice} TL");
            Console.WriteLine();
            Console.WriteLine("**** Restoran Menü Fiyatı ****");


            Console.WriteLine();
            int hamburgerCount;
            int cokeCount;
            int waterCount;
            int friesCount;
            int pizzaCount;
            int lemonadeCount;

            int totalHamburgerPrice = 0;
            int totalCokePrice = 0;
            int totalWaterPrice = 0;
            int totalFriesPrice = 0;
            int totalPizzaPrice = 0;
            int totalLemonadePrice = 0;

            hamburgerCount = 3;
            cokeCount = 3;
            waterCount = 3;
            friesCount = 1;
            pizzaCount = 0;
            lemonadeCount = 0;

            totalHamburgerPrice = hamburgerCount * hamburgerPrice;
            totalCokePrice = cokeCount * cokePrice;
            totalWaterPrice = waterCount * waterPrice;
            totalFriesPrice = friesCount * friesPrice;
            totalPizzaPrice = pizzaCount * pizzaPrice;
            totalLemonadePrice = lemonadeCount * lemonadePrice;

            Console.WriteLine("------------------------------------");
            Console.WriteLine();
            Console.WriteLine("Hamburger Tutarı: " + totalHamburgerPrice + "TL");
            Console.WriteLine("Pizza Tutarı: " + totalPizzaPrice + "TL");
            Console.WriteLine("Kızartma Tutarı: " + totalFriesPrice + "TL");
            Console.WriteLine("Su Tutarı: " + totalWaterPrice + "TL");
            Console.WriteLine("Kola Tutarı: " + totalCokePrice + "TL");
            Console.WriteLine("Limonata Tutarı: " + totalLemonadePrice + "TL");

            int totalPrice = totalCokePrice + totalWaterPrice + totalFriesPrice + totalHamburgerPrice + totalLemonadePrice + totalPizzaPrice;
            Console.WriteLine("Toplam Ödenecek Tutar: " + totalPrice + " TL");

            Console.Read();

            #endregion

        }
    }
}