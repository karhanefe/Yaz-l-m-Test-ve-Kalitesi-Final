# ECommerceApp - Test Automation Project

Bu proje, C# ve .NET 8 kullanılarak basit bir e-ticaret uygulaması geliştirmek ve NUnit kütüphanesi yardımıyla yazılım testlerini (White Box, Black Box, Gray Box, Integration) yazmak amacıyla oluşturulmuştur.

## Özellikler
- **Product:** Id, İsim, Fiyat ve Stok özelliklerini içeren, negatif sayı kontrollerini ve boş değer validasyonlarını yapan sınıf.
- **Cart:** Ürün ekleme/çıkarma, aynı ürün eklenince miktarı artırma, toplam fiyat bulma gibi metodlara sahip sepet nesnesi.
- **OrderService:** Sepeti kontrol eden, stok miktarını düşen ve sepeti temizleyerek siparişi tamamlayan servis nesnesi.

## Kurulum ve Çalıştırma

Projeyi çalıştırmak ve test etmek için sisteminizde [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) yüklü olması gerekmektedir.

1. Repoyu bilgisayarınıza klonlayın veya indirin:
   ```bash
   git clone <repo-url>
   ```
2. Proje dizinine (ECommerceApp klasörüne) gidin:
   ```bash
   cd ECommerceApp
   ```
3. Uygulamayı konsol üzerinde test etmek ve temel senaryoyu görmek için şu komutu çalıştırın:
   ```bash
   dotnet run
   ```
   Bu komut `Program.cs` içerisindeki Demo kullanım kodlarını çalıştıracaktır.

## Testlerin Çalıştırılması

Projede yazılmış olan testleri NUnit aracılığıyla koşturmak için proje kök dizinindeyken terminalden şu komutu kullanın:
```bash
dotnet test
```

**Not:** Testlerin tam dökümü, türleri ve sonuçları için `REPORT.md` dosyasını inceleyebilirsiniz. Toplam 17 test mevcuttur. Testlerden iki tanesi ödev isterleri doğrultusunda "nasıl ve neden fail olduklarını raporlamak" amacıyla **bilinçli olarak fail (başarısız)** olacak şekilde yazılmıştır. Kalan testlerin tamamı başarıyla geçmektedir.
