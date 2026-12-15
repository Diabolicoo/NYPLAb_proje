# Akıllı Ev Cihaz Yönetimi Sistemi (NYP Laboratuvar Projesi — Final Sürüm)

## Projenin Amacı
Ev ortamındaki akıllı cihazların (lamba, klima, güvenlik sistemi) tek bir merkezden yönetilmesini, toplu otomasyon senaryolarının çalıştırılmasını, yapılan işlemlerin kullanıcıya bildirilmesini ve kalıcı olarak bir metin dosyasına (`islem_gecmisi.txt`) kaydedilmesini sağlayan konsol tabanlı C# uygulamasıdır.

## Temel Özellikler
- **Cihaz Yönetimi:** Yeni cihaz ekleme (benzersiz kimlik kontrolü ile), cihazları listeleme, açma ve kapatma işlemleri.
- **Cihaza Özel Ayarlar:** Yalnızca açık ve ayarlanabilir cihazlar için parlaklık (`Lamba: 1–100`) ve hedef sıcaklık (`Klima: 16–30 °C`) ayarlama; geçersiz girişlerde mevcut değerin korunması.
- **Bildirim Sistemi:** Başarılı ekleme, açma, kapatma, ayarlama ve senaryo çalıştırma işlemleri sonrasında `IBildirimServisi` üzerinden anlık bildirim gönderimi.
- **Otomasyon Senaryoları:**
  - **Evden Çıkış Senaryosu:** Bütün lambaları ve klimaları kapatır, güvenlik sistemini açar.
  - **Gece Senaryosu:** Bütün lambaları kapatır, klimayı açıp `21 °C` hedef sıcaklığa ayarlar ve güvenlik sistemini açar.
- **Kalıcı İşlem Geçmişi:** Önemli işlemler `DosyaKayitServisi` aracılığıyla `islem_gecmisi.txt` dosyasının sonuna eklenir ve program yeniden başlatılsa dahi geçmiş görüntülenebilir.
- **Hata Toleransı:** Olmayan cihaz kimliği, tekrar eden kimlik, geçersiz aralık/menü/senaryo seçimi, metin girişi veya henüz oluşturulmamış geçmiş dosyası gibi durumlarda program çökmeden kullanıcıyı bilgilendirir.

## Kullanılan OOP Kavramları
- **Soyutlama (Abstraction):** Ortak cihaz özellikleri ve davranışları `abstract class Cihaz` içinde tanımlanmıştır.
- **Kalıtım (Inheritance):** `Lamba`, `Klima` ve `GuvenlikSistemi` sınıfları `Cihaz` temel sınıfından türetilmiştir.
- **Kapsülleme (Encapsulation):** `Kimlik`, `Ad`, `AcikMi`, `Parlaklik` ve `HedefSicaklik` özellikleri `private set` ile korunarak yalnızca kontrollü metotlar üzerinden değiştirilir.
- **Arayüzler (Interfaces) ve Çok Biçimlilik (Polymorphism):** `IAyarlanabilir`, `IBildirimServisi` ve `ISenaryo` arayüzleri sayesinde farklı cihazlar, bildirim yöntemleri ve senaryolar tek tip referans üzerinden çok biçimli olarak çalıştırılır.

## Kullanılan SOLID Prensipleri
- **Single Responsibility Principle (Tek Sorumluluk - SRP):** `Program` menü etkileşimini, `CihazYoneticisi` cihaz ve senaryo akışını, `KonsolBildirimServisi` bildirim yazdırmayı, `DosyaKayitServisi` dosya okuma/yazmayı, cihaz sınıfları ise yalnızca kendi durumlarını yönetir.
- **Open/Closed Principle (Açık/Kapalı - OCP):** Yeni bir otomasyon senaryosu (`ISenaryo`), bildirim kanalı (`IBildirimServisi`) veya cihaz türü eklendiğinde `CihazYoneticisi` kodunu değiştirmek gerekmez.
- **Liskov Substitution Principle (Liskov Yerine Geçme - LSP):** `Lamba`, `Klima` ve `GuvenlikSistemi` nesneleri `Cihaz` taban sınıfı yerine sorunsuzca kullanılabilir.
- **Interface Segregation Principle (Arayüz Ayrımı - ISP):** Ayarlama davranışı `IAyarlanabilir` arayüzüne ayrılmıştır; ayarlanabilir olmayan `GuvenlikSistemi` bu arayüzü uygulamaya zorlanmaz.
- **Dependency Inversion Principle (Bağımlılığın Tersine Çevrilmesi - DIP):** `CihazYoneticisi`, somut bildirim sınıfına değil soyut `IBildirimServisi` arayüzüne bağımlıdır ve bağımlılık constructor üzerinden enjekte edilir.

## Proje Klasör Yapısı (Hafta 4)

```text
Hafta4/
├── Hafta4.csproj
├── Program.cs
├── README.md
├── Interfaces/
│   ├── IAyarlanabilir.cs
│   ├── IBildirimServisi.cs
│   └── ISenaryo.cs
├── Models/
│   ├── Cihaz.cs
│   ├── Lamba.cs
│   ├── Klima.cs
│   └── GuvenlikSistemi.cs
├── Scenarios/
│   ├── EvdenCikisSenaryosu.cs
│   └── GeceSenaryosu.cs
├── Managers/
│   └── CihazYoneticisi.cs
└── Services/
    ├── KonsolBildirimServisi.cs
    └── DosyaKayitServisi.cs
```

## Kurulum ve Çalıştırma

1. Depoyu bilgisayarınıza klonlayın veya indirin.
2. `Hafta4` klasörüne girip projeyi çalıştırın (veya `Hafta4.csproj` dosyasını Visual Studio ile açıp `F5` tuşuna basın):

```bash
cd Hafta4
dotnet run
```
