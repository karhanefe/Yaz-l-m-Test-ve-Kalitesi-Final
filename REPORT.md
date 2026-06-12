# Yazılım Test Süreci Raporu — ECommerceApp

**Proje:** ECommerceApp — .NET 8.0 E-Ticaret Uygulaması  
**Rapor Tarihi:** 12 Haziran 2026  
**Kullanılan Test Çerçevesi:** NUnit 4.5.1  
**Test Adaptörü:** NUnit3TestAdapter 6.2.0  

---

## 1. Test Özeti (Test Summary)

| Metrik | Değer |
|--------|-------|
| **Toplam Test Sayısı** | 20 |
| **Başarılı (Passed)** | ✅ 14 |
| **Başarısız (Failed)** | ❌ 6 |
| **Test Süresi** | ~0.62 saniye |
| **Derleme Durumu** | Başarılı (0 Hata, 1 Uyarı) |

```
dotnet test komutu çıktısı:
  Toplam test sayısı: 20
       Geçti: 14
       Başarısız: 6
  Toplam süre: 0,6235 Saniye
```

---

## 2. Başarısız Testler ve Teknik Açıklamalar (Failed Tests)

Aşağıdaki 6 test, kasıtlı olarak yerleştirilen 3 bug'ı sınır değer analizleriyle yakalamaktadır.

### 2.1. BB03 — `BB03_AddProduct_StockExactlyZero_ShouldThrowException_BUG`

| Alan | Değer |
|------|-------|
| **Test Türü** | Black-Box Test |
| **İlgili Bug** | Stok Bug'ı |
| **Kullanılan Teknik** | BVA — Sınır Değer: `Stock = 0` |
| **Beklenen Sonuç** | `InvalidOperationException` fırlatılmalı |
| **Gerçek Sonuç** | Exception fırlatılmadı (`null` döndü) |

**Teknik Açıklama:**  
`Cart.cs` içindeki `AddProduct` metodunda stok kontrolü `if (product.Stock < 0)` olarak yazılmıştır. Doğru davranış `product.Stock <= 0` şeklinde olmalıdır. Stok tam sıfır olduğunda, bug'lı kod bu kontrolü geçirmekte ve ürünün sepete eklenmesine izin vermektedir. İkincil stok kontrolü `currentQuantity > product.Stock` ise `0 > 0 = false` olduğundan yine geçilmektedir.

---

### 2.2. IT04 — `IT04_AddProductWithZeroStock_ShouldNotAllowAddToCart_BUG`

| Alan | Değer |
|------|-------|
| **Test Türü** | Integration Test |
| **İlgili Bug** | Stok Bug'ı |
| **Kullanılan Teknik** | BVA — Sınır Değer: `Stock = 0` (Entegrasyon Bağlamı) |
| **Beklenen Sonuç** | `InvalidOperationException` fırlatılmalı |
| **Gerçek Sonuç** | Exception fırlatılmadı (`null` döndü) |

**Teknik Açıklama:**  
Stok=0 olan bir ürünün sepete eklenmesi entegrasyon düzeyinde de test edilmiştir. `Cart` + `OrderService` bileşenlerinin birlikte çalışmasında, stok=0 ürün geçilirse `OrderService.CreateOrder()` çağrısında stok negatife düşebilir. Bug, bu testi de başarısız kılmaktadır.

---

### 2.3. DS01 — `DS01_ApplyDiscount_HundredPercentRate_ShouldReturnZero_BUG`

| Alan | Değer |
|------|-------|
| **Test Türü** | White-Box (Unit) Test |
| **İlgili Bug** | İndirim Bug'ı |
| **Kullanılan Teknik** | BVA — Sınır Değer: `rate = 100` |
| **Beklenen Sonuç** | `100 × (1 - 100/100) = 0m` |
| **Gerçek Sonuç** | `50m` (Sabit %50 indirim uygulandı) |

**Teknik Açıklama:**  
`DiscountService.ApplyDiscount(price, discountRate)` metodunda `discountRate` parametresi tamamen görmezden gelinmektedir. Metot içinde `decimal fixedBugRate = 50m;` tanımlanmış ve her koşulda bu sabit oran kullanılmaktadır. `rate = 100` ile çağrıldığında beklenen sonuç `0` iken `50` döner.

---

### 2.4. GB03 — `GB03_DiscountService_ApplyTenPercent_ShouldReturn90_BUG`

| Alan | Değer |
|------|-------|
| **Test Türü** | Gray-Box Test |
| **İlgili Bug** | İndirim Bug'ı |
| **Kullanılan Teknik** | BVA — `rate = 10` (%50'den uzak sınır) |
| **Beklenen Sonuç** | `100 × (1 - 10/100) = 90m` |
| **Gerçek Sonuç** | `50m` (Sabit %50 indirim) |

**Teknik Açıklama:**  
Kullanıcı %10 indirim talep etmektedir. Parametre `discountRate = 10` olarak geçirilmesine rağmen, metot sabit `50m` oranını kullandığından sonuç `90` yerine `50` döner. Gray-Box yaklaşımıyla hem iç değişken (`fixedBugRate`) bilgisi hem de çıktı sonucu doğrulanmaktadır.

---

### 2.5. GB04 — `GB04_DiscountService_ApplyZeroPercent_PriceShouldNotChange_BUG`

| Alan | Değer |
|------|-------|
| **Test Türü** | Gray-Box Test |
| **İlgili Bug** | İndirim Bug'ı |
| **Kullanılan Teknik** | BVA — `rate = 0` (en düşük sınır değer) |
| **Beklenen Sonuç** | `200 × (1 - 0/100) = 200m` |
| **Gerçek Sonuç** | `100m` (Sabit %50 indirim) |

**Teknik Açıklama:**  
`rate = 0` ile çağrıldığında indirim uygulanmamalı ve fiyat değişmemelidir. Ancak `fixedBugRate = 50m` kullanıldığından `200 × 0.5 = 100` döner. Bu BVA'nın en düşük sınır değerini (0) test eden kritik bir senaryodur.

---

### 2.6. IT03 — `IT03_HasMinimumOrderAmount_TotalAboveMinimum_ShouldReturnTrue_BUG`

| Alan | Değer |
|------|-------|
| **Test Türü** | Integration Test |
| **İlgili Bug** | Minimum Sipariş Bug'ı |
| **Kullanılan Teknik** | BVA — `total = 200`, `minAmount = 100` (sınır üstü) |
| **Beklenen Sonuç** | `true` (200 >= 100 koşulu sağlandı) |
| **Gerçek Sonuç** | `false` (Operatör tersliği nedeniyle) |

**Teknik Açıklama:**  
`OrderService.HasMinimumOrderAmount(total)` metodunda `return total < _minimumOrderAmount;` yazılmıştır. Doğru mantık `total >= _minimumOrderAmount` olmalıdır. Operatör `<` ile `>=` yer değiştirdiğinden, sipariş tutarı minimum tutarı karşıladığında metot `false`, karşılamadığında `true` döner. `total=200, min=100` için `200 < 100 = false` döner.

---

## 3. Test Stratejisinin Uygulanması (STLC Süreci)

### 3.1. Requirement Analysis (Gereksinim Analizi)

Bu aşamada projenin e-ticaret senaryosu incelenerek aşağıdaki işlevsel gereksinimler belirlendi:

- **UR-01:** Ürünler belirli bir stok miktarıyla oluşturulabilmeli; negatif stok/fiyat kabul edilmemelidir.
- **UR-02:** Sepete yalnızca stoktaki ürünler eklenebilir; stok=0 olan ürünler sepete eklenemez.
- **UR-03:** Sepet toplam fiyatı, ürün fiyatlarının miktarlarla çarpımlarının toplamıdır.
- **UR-04:** Sipariş oluşturulabilmesi için sepet boş olmamalıdır.
- **UR-05:** İndirim, kullanıcının belirttiği oran üzerinden hesaplanmalıdır (%0–%100 arası).
- **UR-06:** Minimum sipariş tutarı belirlenmişse, sepet toplamı bu tutarı karşılamalıdır.

### 3.2. Test Plan (Test Planı)

Test planı kapsamında aşağıdaki kararlar alınmıştır:

| Plan Kalemi | Karar |
|-------------|-------|
| **Test Ortamı** | .NET 8.0, NUnit 4.5.1, Windows 10+ |
| **Test Seviyeleri** | Unit Test, Integration Test |
| **Test Türleri** | White-Box, Black-Box, Gray-Box |
| **Teknikler** | Equivalence Partitioning (EP), Boundary Value Analysis (BVA) |
| **Giriş Kriteri** | Kaynak kod derlenebilir durumda |
| **Çıkış Kriteri** | Tüm testler çalıştırılmış, sonuçlar raporlanmış |
| **Kasıtlı Bug Sayısı** | 3 Bug → 6 Failed Test |

### 3.3. Test Design (Test Tasarımı)

Test tasarımında **Equivalence Partitioning (EP)** ve **Boundary Value Analysis (BVA)** teknikleri birlikte kullanılmıştır:

#### Equivalence Partitioning Sınıfları

| Parametre | Geçerli Sınıf | Geçersiz Sınıf |
|-----------|--------------|----------------|
| `Product.Stock` | `> 0` | `< 0` (exception), `= 0` (sınır/bug) |
| `Product.Price` | `>= 0` | `< 0` (exception) |
| `Product.Name` | Boş olmayan string | `""` veya `null` (exception) |
| `DiscountRate` | `0 <= rate <= 100` | `< 0` veya `> 100` (exception) |
| `MinOrderAmount` | `total >= min` | `total < min` (sipariş reddedilmeli) |
| `Quantity` | `> 0` | `<= 0` (exception) |

#### Boundary Value Analysis Değerleri

| Sınır | Değer | Test Kodu | Sonuç |
|-------|-------|-----------|-------|
| Stok min sınır | `Stock = 0` | BB03, IT04 | ❌ FAIL (Bug) |
| Stok geçerli min | `Stock = 1` | — | ✅ |
| Fiyat min sınır | `Price = 0` | — | ✅ |
| Fiyat sınır altı | `Price = -0.01` | BB02 (ProductWhiteBox) | ✅ |
| İndirim min sınır | `Rate = 0` | GB04 | ❌ FAIL (Bug) |
| İndirim maks sınır | `Rate = 100` | DS01 | ❌ FAIL (Bug) |
| İndirim sınır altı | `Rate = -1` | DS02 | ✅ |
| Min sipariş üstü | `total = 200, min = 100` | IT03 | ❌ FAIL (Bug) |
| Miktar min sınır | `qty = 0` | WB (dallar) | ✅ |

### 3.4. Test Execution (Test Yürütme)

Testler `dotnet test --verbosity normal` komutuyla çalıştırılmıştır:

```bash
cd ECommerceApp-main
dotnet test --verbosity normal
```

**İkinci çalıştırma sonucu (nihai):**
```
NUnit3TestExecutor discovered 20 of 20 NUnit test cases
Toplam test sayısı: 20
     Geçti: 14
     Başarısız: 6
Toplam süre: 0,6235 Saniye
```

### 3.5. Test Result (Test Sonuçları)

Tüm 20 test çalıştırılmış; **14'ü başarılı, 6'sı başarısız** sonuçlanmıştır. Başarısız olan 6 test tam olarak yerleştirilen 3 kasıtlı bug'ı BVA sınır değerlerinde yakalamıştır. Derleme hatası yoktur; yalnızca CS8618 nullable uyarısı mevcuttur (hata niteliğinde değildir).

---

## 4. Hata Kavramları — Teori ve Örnekler

### 4.1. Error (Hata)

**Tanım:** Bir insanın (yazılım geliştirici, analist) yaptığı yanlış eylem ya da karar. Error, sonunda kodda bir defect/fault üretir.

**Bu Sistemden Örnek:**  
Geliştirici, `DiscountService.ApplyDiscount()` metodunu yazarken `discountRate` parametresini kullanmayı unutmuş ve yerine sabit `50` değerini koymuştur. Bu bir **geliştirici hatası (error)**'dır. Zihinsel bir yanılgıdır.

---

### 4.2. Fault / Defect / Bug (Kusur)

**Tanım:** Error'ın kaynak koda yansıması. Çalıştırılmadan önce statik olarak kodda var olan yanlış ifade ya da mantık.

**Bu Sistemden Örnekler:**

| Bug No | Dosya | Kusurlu Satır | Açıklama |
|--------|-------|--------------|----------|
| Bug-1 | `DiscountService.cs:L25` | `decimal fixedBugRate = 50m;` | Parametre yerine sabit değer |
| Bug-2 | `Cart.cs:L17` | `if (product.Stock < 0)` | `<=` yerine `<` kullanımı |
| Bug-3 | `OrderService.cs:L33` | `return total < _minimumOrderAmount;` | `>=` yerine `<` kullanımı |

---

### 4.3. Failure (Başarısızlık)

**Tanım:** Çalışma zamanında sistemin beklenen davranıştan sapması. Failure, genellikle bir fault tetiklendiğinde ortaya çıkar.

**Bu Sistemden Örnek:**  
`BB03_AddProduct_StockExactlyZero_ShouldThrowException_BUG` testi çalıştırıldığında, `AddProduct(product, 1)` çağrısı `InvalidOperationException` fırlatmak yerine sessizce geçer. Test motoru `Expected: <InvalidOperationException> But was: null` hata mesajını üretir. Bu bir **failure**'dır.

---

### 4.4. Defect (Kusur Raporu)

**Tanım:** Tespit edilen bir fault'un hata izleme sistemine kayıt edilmesi. Hem fault'un kendisine hem de raporlanmış haline "defect" denir.

**Bu Sistemden Örnek:**  
`IT03_HasMinimumOrderAmount_TotalAboveMinimum_ShouldReturnTrue_BUG` testi, `OrderService.HasMinimumOrderAmount(200m)` çağrısının `false` döndürdüğünü raporlar. Bu test sonucu bir defect kaydına (ör. JIRA ticket) dönüşecek ve geliştirici `return total >= _minimumOrderAmount;` olarak düzeltecektir.

---

## 5. Test Stratejileri

### 5.1. Agile Testing (Çevik Test)

Agile Testing, yazılım geliştirme sürecine entegre edilmiş, sürekli ve döngüsel bir test yaklaşımıdır. Testler, geliştirme sprint'leriyle eş zamanlı yazılır ve her değişiklikte otomatik olarak çalıştırılır (CI/CD entegrasyonu). Bu projede:

- Her yeni Core özelliği eklendikten hemen sonra ilgili unit testler yazılmıştır.
- `DiscountService` ve `OrderService` geliştirildikten sonra testleri hemen oluşturulmuştur.
- `dotnet test` komutu, geliştirme döngüsünün her adımında geri bildirim sağlamıştır.

### 5.2. Risk-Based Testing (Risk Tabanlı Test)

Risk-Based Testing, test kaynaklarını en kritik ve en yüksek hata riskine sahip bileşenlere odaklayan bir stratejidir. Risk; olasılık (hata çıkma ihtimali) × etki (hatanın maliyeti) olarak hesaplanır.

Bu projede risk önceliklendirmesi şu şekilde yapılmıştır:

| Bileşen | Risk Seviyesi | Öncelik | Gerekçe |
|---------|--------------|---------|---------|
| `DiscountService.ApplyDiscount` | **YÜKSEK** | 🔴 1 | Yanlış hesaplama → Gelir kaybı |
| `Cart.AddProduct` (Stok=0) | **YÜKSEK** | 🔴 2 | Stok tutarsızlığı → Müşteri memnuniyetsizliği |
| `OrderService.HasMinimumOrderAmount` | **ORTA** | 🟡 3 | Yanlış sipariş kabulü → Operasyonel kayıp |
| `Product` validasyonları | **DÜŞÜK** | 🟢 4 | Temel doğrulama, UI katmanında da kontrol ediliyor |

### 5.3. Regression Testing (Regresyon Testi)

Regresyon testi, mevcut işlevselliğin yeni değişiklikler sonrasında bozulmadığını doğrulayan testlerdir. Bu projede:

- `OrderService` sınıfına `minimumOrderAmount` özelliği eklendikten sonra, mevcut `CreateOrder` testleri (IT01, IT02) regresyon kontrolü olarak tekrar çalıştırılmıştır.
- `Cart.cs`'ye yapılan stok kontrolü değişikliği sonrasında tüm sepet testleri regresyon testi olarak uygulanmıştır.
- `dotnet test` komutunun her çalıştırılması, otomatik bir regresyon testi döngüsü oluşturmaktadır.

---

## 6. Tespit Edilen Bug Listesi (Boundary Value Analysis Bulguları)

| # | Bug Adı | İlgili Dosya | Kusurlu Kod | Doğru Kod | Tespit Eden Test(ler) | Etki |
|---|---------|--------------|-------------|-----------|----------------------|------|
| B-1 | **İndirim Bug'ı** | `DiscountService.cs` | `decimal fixedBugRate = 50m;` | `discountRate / 100m` kullanılmalı | DS01, GB03, GB04 | Yanlış fiyat hesabı; müşteri her zaman %50 indirim alır |
| B-2 | **Stok Bug'ı** | `Cart.cs` | `if (product.Stock < 0)` | `if (product.Stock <= 0)` olmalı | BB03, IT04 | Stok=0 ürünler sepete eklenebilir; stok negatife düşer |
| B-3 | **Minimum Sipariş Bug'ı** | `OrderService.cs` | `return total < _minimumOrderAmount;` | `return total >= _minimumOrderAmount;` olmalı | IT03 | Minimum tutarı karşılayan siparişler reddedilir |

---

## 7. Test Dosyası Yapısı

```
ECommerceApp-main/
├── Core/
│   ├── Cart.cs              ← Stok Bug'ı (B-2)
│   ├── DiscountService.cs   ← İndirim Bug'ı (B-1)
│   ├── OrderService.cs      ← Minimum Sipariş Bug'ı (B-3)
│   └── Product.cs           ← Hatasız (doğrulama katmanı)
│
└── Tests/
    ├── UnitTests/
    │   ├── CartBlackBoxTests.cs     (4 test: BB01–BB04  │ 3P + 1F)
    │   ├── CartWhiteBoxTests.cs     (3 test: WB01–WB03  │ 3P + 0F)
    │   ├── GrayBoxTests.cs          (4 test: GB01–GB04  │ 2P + 2F)
    │   ├── DiscountServiceTests.cs  (3 test: DS01–DS03  │ 2P + 1F)
    │   └── ProductWhiteBoxTests.cs  (2 test             │ 2P + 0F)
    └── IntegrationTests/
        └── OrderIntegrationTests.cs (4 test: IT01–IT04  │ 2P + 2F)
```

**Toplam: 20 Test | ✅ 14 Passed | ❌ 6 Failed**

---

## 8. Sonuç

Bu proje kapsamında:

1. `Core` katmanına **DiscountService** (indirim hesaplama) ve **minimum sipariş tutarı kontrolü** özellikleri eklenmiştir.
2. Ödev gereksinimlerine uygun olarak 3 kasıtlı bug yerleştirilmiştir: İndirim Bug'ı, Stok Bug'ı ve Minimum Sipariş Bug'ı.
3. **20 test case** yazılmıştır: White-Box (Unit), Black-Box, Gray-Box ve Integration Test türleri arasında dengeli dağılım sağlanmıştır.
4. Tüm test tasarımlarında **Equivalence Partitioning** ve **Boundary Value Analysis** (0, 1, sınır, negatif, stok üstü değerler) teknikleri uygulanmıştır.
5. `dotnet test` çalıştırıldığında **tam olarak 14 test başarılı, 6 test başarısız** sonuç vermiştir. Bu 6 başarısız test, yerleştirilen 3 bug'ı BVA sınır değerlerinde yakalamaktadır.

> **Not:** Başarısız testler, sistemdeki hataları doğrulamak amacıyla bilerek tasarlanmıştır. Production ortamında bu bug'ların düzeltilmesi gerekmektedir.
