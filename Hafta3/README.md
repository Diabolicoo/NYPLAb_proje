# Ev Cihaz Yönetimi (NYP Laboratuvar Projesi)

C# dili ve Nesne Yönelimli Programlama (OOP) prensipleri kullanılarak geliştirilen konsol tabanlı akıllı ev cihazı yönetim uygulamasıdır.

## Proje Yapısı (Hafta 3)

```text
Hafta3/
├── Hafta3.csproj
├── Program.cs
├── README.md
├── Interfaces/
│   ├── IAyarlanabilir.cs
│   └── IBildirimServisi.cs
├── Models/
│   ├── Cihaz.cs
│   ├── Lamba.cs
│   ├── Klima.cs
│   └── GuvenlikSistemi.cs
├── Managers/
│   └── CihazYoneticisi.cs
└── Services/
    └── KonsolBildirimServisi.cs
```

## Özellikler

- **Cihaz Listeleme:** Sistemdeki tüm cihazları kimlik, ad, tür, açık/kapalı durumu ve cihaz türüne özgü ayarlarıyla listeler.
- **Yeni Cihaz Ekleme:** Benzersiz kimlikle yeni **Lamba**, **Klima** veya **Güvenlik Sistemi** ekler (tüm cihazlar kapalı başlar).
- **Cihaz Açma / Kapatma:** Kimlik numarasına göre cihazı açar veya kapatır; mevcut parlaklık/sıcaklık ayarı korunur.
- **Cihaz Ayarlama:** Yalnızca `IAyarlanabilir` arayüzüne sahip ve açık olan cihazların ayarlarını günceller (`Lamba: 1-100`, `Klima: 16-30 °C`).
- **Bildirim Sistemi:** Başarılı ekleme, açma, kapatma ve ayarlama işlemlerinden sonra `IBildirimServisi` üzerinden bildirim gönderilir.

---

## Hafta 3 Tasarım Soruları

### 1. CihazYoneticisi neden oluşturuldu?
İlk iki haftada `Program` sınıfı hem kullanıcı menüsünü hem de cihaz listesi üzerindeki tüm işlemleri (ekleme, arama, açma, kapatma, ayarlama) tek başına yapıyordu. `CihazYoneticisi` sınıfı oluşturularak menü/kullanıcı etkileşimi ile iş mantığı birbirinden ayrıldı. Böylece `Program` yalnızca menüyü yönetir, cihaz yönetimi sorumluluğu ise tek bir sınıfta toplanır.

### 2. CihazYoneticisi neden doğrudan KonsolBildirimServisi'ne bağlı değildir?
Doğrudan `KonsolBildirimServisi` sınıfına bağlı olsaydı, ileride bildirim yöntemi SMS veya e-posta olarak değiştirilmek istendiğinde `CihazYoneticisi` kodunun da değiştirilmesi gerekirdi. `IBildirimServisi` arayüzüne bağlı kalarak yeni bildirim sınıfları eklendiğinde `CihazYoneticisi` hiç değiştirilmeden çalışmaya devam edebilir.

### 3. Bildirim servisi neden constructor üzerinden verilmektedir?
Bağımlılığı sınıf içinde `new KonsolBildirimServisi()` şeklinde üretmek yerine dışarıdan constructor ile vermek (**Dependency Injection**), `CihazYoneticisi` sınıfını somut bildirim sınıfından bağımsız hale getirir. Böylece programın başlangıcında (veya test sırasında) istenen `IBildirimServisi` implementasyonu kolayca sisteme takılabilir.

### 4. Kullanılan SOLID prensipleri nelerdir? Kullanım amaçları:
- **Single Responsibility Principle (Tek Sorumluluk Prensibi - SRP):** Her sınıf tek bir işten sorumludur. `Program` menüyü, `CihazYoneticisi` cihaz işlemlerini, `KonsolBildirimServisi` bildirim yazdırmayı, `Lamba`/`Klima`/`GuvenlikSistemi` ise yalnızca kendi durum ve davranışlarını yönetir.
- **Open/Closed Principle (Açık/Kapalı Prensibi - OCP):** Sistem gelişime açık, değişime kapalıdır. İleride `SmsBildirimServisi` veya yeni bir `Cihaz` alt sınıfı eklendiğinde `CihazYoneticisi` içindeki bildirim mekanizmasını değiştirmek gerekmez.
- **Liskov Substitution Principle (Liskov Yerine Geçme Prensibi - LSP):** `Lamba`, `Klima` ve `GuvenlikSistemi` sınıfları temel `Cihaz` sınıfının yerine sorunsuzca geçebilir ve ortak `List<Cihaz>` listesi içinde tutarlı biçimde yönetilebilir.
- **Interface Segregation Principle (Arayüz Ayrımı Prensibi - ISP):** Ayarlama yeteneği `IAyarlanabilir` arayüzüne ayrılmıştır. Ayarlanabilir olmayan `GuvenlikSistemi` bu arayüzü uygulamaya zorlanmaz; ayrıca bildirim davranışı da ayrı bir `IBildirimServisi` arayüzünde tanımlanmıştır.
- **Dependency Inversion Principle (Bağımlılığın Tersine Çevrilmesi Prensibi - DIP):** Üst seviye `CihazYoneticisi` sınıfı, alt seviye somut `KonsolBildirimServisi` sınıfına değil, soyut `IBildirimServisi` arayüzüne bağlıdır.

---

## Kurulum ve Çalıştırma

```bash
cd Hafta3
dotnet run
```
