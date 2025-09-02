using System;

namespace PackageDeliveryApp
{
    class ShippingCalculator
    {
        static void Main(string[] args)
        {
            // Kullanıcıyı karşılama mesajı
            Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

            // Paket ağırlığını kullanıcıdan al
            Console.Write("Enter package weight: ");
            if (!float.TryParse(Console.ReadLine(), out float packageWeight))
            {
                // Eğer sayı girilmezse hata mesajı göster ve programı sonlandır
                Console.WriteLine("Input error. Weight must be a number.");
                return;
            }

            // Eğer ağırlık 50'den büyükse, kabul edilmez
            if (packageWeight > 50)
            {
                Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
                return;
            }

            // Paket genişliğini al
            Console.Write("Enter package width: ");
            if (!float.TryParse(Console.ReadLine(), out float width))
            {
                Console.WriteLine("Invalid width."); // Geçersiz giriş
                return;
            }

            // Paket yüksekliğini al
            Console.Write("Enter package height: ");
            if (!float.TryParse(Console.ReadLine(), out float height))
            {
                Console.WriteLine("Invalid height.");
                return;
            }

            // Paket uzunluğunu al
            Console.Write("Enter package length: ");
            if (!float.TryParse(Console.ReadLine(), out float length))
            {
                Console.WriteLine("Invalid length.");
                return;
            }

            // Tüm boyutların toplamını hesapla
            float dimensionSum = width + height + length;

            // Eğer boyutlar toplamı 50'den büyükse, paket çok büyüktür
            if (dimensionSum > 50)
            {
                Console.WriteLine("Package too big to be shipped via Package Express.");
                return;
            }

            // Hacmi hesapla (genişlik * yükseklik * uzunluk)
            float volume = width * height * length;

            // Tahmini maliyeti hesapla (hacim * ağırlık) / 100
            float costEstimate = (volume * packageWeight) / 100;

            // Sonucu iki ondalıklı dolar formatında göster
            Console.WriteLine($"Your estimated total for shipping this package is: ${costEstimate:0.00}");

            // Kullanıcıya teşekkür mesajı göster
            Console.WriteLine("Thank you!");
        }
    }
}
