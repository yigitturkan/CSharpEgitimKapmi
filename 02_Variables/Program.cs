// Değişkenler Kısmı!

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region DoubleDeğişkenler
            ////double number; // Double Sayılar: Hassas ondalıklı sayıları tutar (Örn: 3.14, 10.5).

            ////number = 4.85;

            ////Console.WriteLine(number);
            ////Console.Read();

            //Console.WriteLine("***** Fiyat Listesi *****");
            //Console.WriteLine();

            //double applePrice, orangePrice, strawberryPrice, potatoPrice, tomatoPrice;

            //applePrice = 14.85;
            //orangePrice = 20.95;
            //strawberryPrice = 45;
            //potatoPrice = 9.74;
            //tomatoPrice = 6.88;

            //Console.WriteLine($"Elma Birim Fiyatı: {applePrice} Tl");
            //Console.WriteLine($"Portakal Birim Fiyatı: {orangePrice} Tl");
            //Console.WriteLine($"Çilek Birim Fiyatı: {strawberryPrice} Tl");
            //Console.WriteLine($"Patates Birim Fiyatı: {potatoPrice} Tl");
            //Console.WriteLine($"Domates Birim Fiyatı: {tomatoPrice} Tl");
            //Console.WriteLine();
            //Console.WriteLine("----------------------------------------------");
            //Console.WriteLine();

            //double appleGram, orangeGram, strawberryGram, potatoGram, tomatoGram;

            //appleGram = 1.245;
            //orangeGram = 2.650;
            //strawberryGram = 0.750;
            //potatoGram = 4.859;
            //tomatoGram = 3.745;

            //double appleTotalPrice = appleGram * applePrice;
            //double orangeTotalPrice = orangeGram * orangePrice;
            //double strawberryTotalPrice = strawberryGram * strawberryPrice;
            //double potatoTotalPrice = potatoGram * potatoPrice;
            //double tomatoTotalPrice = tomatoGram * tomatoPrice;

            //Console.WriteLine($"Alınan Ürün: Elma - Birim Fiyat: {applePrice} - Gramaj: {appleGram} - Toplam Tutar: {appleTotalPrice}");
            //Console.WriteLine($"Alınan Ürün: Portakal - Birim Fiyat: {orangePrice} - Gramaj: {orangeGram} - Toplam Tutar: {orangeTotalPrice}");
            //Console.WriteLine($"Alınan Ürün: Çilek - Birim Fiyat: {strawberryPrice} - Gramaj: {strawberryGram} - Toplam Tutar: {strawberryTotalPrice}");
            //Console.WriteLine($"Alınan Ürün: Patates - Birim Fiyat: {potatoPrice} - Gramaj: {potatoGram} - Toplam Tutar: {potatoTotalPrice}");
            //Console.WriteLine($"Alınan Ürün: Domates - Birim Fiyat: {tomatoPrice} - Gramaj: {tomatoGram} - Toplam Tutar: {tomatoTotalPrice}");

            //Console.WriteLine();
            //Console.WriteLine();

            //double shoppingTotalPrice = appleTotalPrice + orangeTotalPrice + tomatoTotalPrice + strawberryTotalPrice + potatoTotalPrice;

            //Console.WriteLine("---------------------------------------");
            //Console.WriteLine("Ödenecek Toplam Tutar: " + shoppingTotalPrice + " TL");

            //Console.Read();
            #endregion

            #region CharDeğişkenler

            // Char: Tek bir karakter tutar ve tek tırnak içinde yazılır (Örn: 'A', '?').

            //char symbol;
            //symbol = 'a';

            //Console.WriteLine(symbol);

            #endregion

            #region Klavyeden Veri Girişleri String Değişkenler

            //Console.WriteLine("***** CSharp Hava Yolları Yolcu Bilgisi *****");
            //Console.WriteLine();

            //string passengerName, passengerSurname, passengerDistrict, passengerCity, passengerAge, passengerIdentityNumber;

            //Console.Write("Yolcu Adını Giriniz: ");
            //passengerName = Console.ReadLine();

            //Console.Write("Yolcu Soyadını Giriniz: ");
            //passengerSurname = Console.ReadLine();

            //Console.Write("İlçe Bilgisi Giriniz: ");
            //passengerDistrict = Console.ReadLine();

            //Console.Write("Şehir Bilgisi Giriniz: ");
            //passengerCity = Console.ReadLine();

            //Console.Write("Yolcu Yaşını Giriniz: ");
            //passengerAge = Console.ReadLine();

            //Console.Write("Yolcu TC Kimlik Numarasını Giriniz: ");
            //passengerIdentityNumber = Console.ReadLine();

            //Console.WriteLine("---------------------------");
            //Console.WriteLine();
            //Console.WriteLine("Yolcu Bilgileri Aşağıdaki Gibidir: ");

            //Console.WriteLine($"Adı ve Soyadı: {passengerName} {passengerSurname}");
            //Console.WriteLine($"Yaşı: {passengerAge}");
            //Console.WriteLine($"TC Kimlik Numarası {passengerIdentityNumber}");
            //Console.WriteLine($"İstikamet: {passengerDistrict} / {passengerCity}");

            #endregion

            #region Klavyeden Tam Sayı Girişleri ve Dönüşümler

            //ABC12D

            //int shoesPrice, computerPrice, chairPrice, tvPrice;
            //shoesPrice = 1000;
            //computerPrice = 20000;
            //chairPrice = 5000;
            //tvPrice = 12000;

            //int shoesCount, computerCount, chairCount, tvCount;

            //Console.Write("Lütfen aldığınız ayakkabı sayısını giriniz: ");
            //shoesCount = int.Parse(Console.ReadLine());

            //Console.Write("Lütfen aldığınız bilgisayar sayısını giriniz: ");
            //computerCount = int.Parse(Console.ReadLine());

            //Console.Write("Lütfen aldığınız sandalye sayısını giriniz: ");
            //chairCount = int.Parse(Console.ReadLine());

            //Console.Write("Lütfen aldığınız televizyon sayısını giriniz: ");
            //tvCount = int.Parse(Console.ReadLine());

            //int totalPrice = shoesCount * shoesPrice + computerCount * computerPrice + chairCount * chairPrice + tvCount * tvPrice;

            //Console.WriteLine();
            //Console.WriteLine("Toplam Ödemeniz Gereken Tutar: " +  totalPrice);

            #endregion

            #region Klavyeden Ondalıklı Sayı İşlemleri

            //double exam1, exam2, exam3, result;

            //Console.Write("Lütfen 1.Sınav notunu giriniz: ");
            //exam1 = double.Parse(Console.ReadLine());

            //Console.Write("Lütfen 2.Sınav notunu giriniz: ");
            //exam2 = double.Parse(Console.ReadLine());

            //Console.Write("Lütfen 3.Sınav notunu giriniz: ");
            //exam3 = double.Parse(Console.ReadLine());

            //result = (exam1 + exam2 + exam3) / 3;

            //Console.WriteLine();
            //Console.WriteLine("Sınav Ortalamanız: " + result);

            #endregion

            #region Klavyeden Karakter Girişleri

            char gender;
            Console.Write("Lütfen cinsiyet seçiniz: ");
            gender = char.Parse(Console.ReadLine());

            Console.WriteLine("Seçtiğiniz Cinsiyet: " + gender);

            #endregion
        }
    }
}
