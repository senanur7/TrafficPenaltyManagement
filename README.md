# Trafik Cezası Yönetim ve Onay Modülü

Bu proje, araçlara ait trafik cezalarının kaydedilmesi, belirli kullanıcı rolleri tarafından onaylanması veya reddedilmesi ve bütün süreç hareketlerinin takip edilmesi amacıyla geliştirilmiştir.

Proje, Junior .NET Developer case çalışması kapsamında hazırlanmıştır.

## Kullanılan Teknolojiler

- .NET 9
- ASP.NET Core MVC
- Entity Framework Core 9
- SQL Server / SQL Server LocalDB
- Razor Views
- Bootstrap 5
- HTML5
- CSS3
- JavaScript
- Cookie Authentication
- PBKDF2 parola özetleme
- LINQ
- Git

## Özellikler

### Araç Yönetimi

- Araç ekleme
- Araç listeleme
- Plaka, araç tipi, marka ve model bilgileri
- Araç düzenleme
- Araç silme
- Plaka, marka ve model ile arama
- Araç tipi ve aktiflik durumuna göre filtreleme
- Sayfalama
- Trafik cezası bulunan aracın silinmesinin engellenmesi
- Soft delete desteği

Desteklenen araç tipleri:

- Binek
- Çekici
- Dorse
- Kiralık Araç

### Trafik Cezası Yönetimi

- Trafik cezası oluşturma
- Trafik cezalarını listeleme
- Ceza numarası, plaka veya sürücü ile arama
- Araç, durum ve tarih aralığına göre filtreleme
- Yeni ve reddedilmiş ceza kayıtlarını düzenleme
- Yalnızca uygun durumdaki ceza kayıtlarını silme
- Ceza detaylarını görüntüleme
- Sayfalama
- Tamamlanan kayıtların değiştirilmesinin ve silinmesinin engellenmesi

### Onay Süreci

Uygulanan onay akışı:

```text
Yeni
  → Yönetici Onayı Bekliyor
  → Finans Onayı Bekliyor
  → Tamamlandı
```

- Operatör yeni ceza oluşturabilir ve onaya gönderebilir.
- Yönetici yalnızca yönetici onayı bekleyen kayıtlarda işlem yapabilir.
- Finans kullanıcısı yalnızca finans onayı bekleyen kayıtlarda işlem yapabilir.
- Admin bütün aşamalarda işlem yapabilir.
- Yetkili kullanıcı cezayı onaylayabilir veya reddedebilir.
- Ret nedeni zorunludur ve en az 5 karakter olmalıdır.
- Reddedilen kayıt operatör tarafından düzenlenip tekrar onaya gönderilebilir.
- Tamamlanan kayıt değiştirilemez ve silinemez.
- Yönetici ve finans kullanıcıları kendilerine ait bekleyen kayıtları **Onayımdakiler** ekranında görüntüleyebilir.

### Onay Geçmişi

Her işlem için aşağıdaki bilgiler kaydedilir:

- İşlemi gerçekleştiren kullanıcı
- Kullanıcı rolü
- İşlem tarihi
- İşlem tipi
- Açıklama veya ret nedeni
- Önceki durum
- Yeni durum

### Kimlik Doğrulama

- Cookie tabanlı kullanıcı oturumu
- Rol tabanlı yetkilendirme
- PBKDF2 ile özetlenmiş parolalar
- Giriş ve çıkış işlemleri
- Yetkisiz erişim sayfası

### Genel Bakış

- Toplam ceza sayısı
- Onaya gönderilmemiş ceza sayısı
- Onay bekleyen ceza sayısı
- Tamamlanan ceza sayısı
- Reddedilen ceza sayısı
- Kayıtlı araç sayısı
- Toplam ceza tutarı
- Tamamlanan ceza tutarı
- Son trafik cezaları
- Onay süreci özeti

## Kullanıcı Rolleri

| Rol | Açıklama |
|---|---|
| Operatör | Araç ve ceza kayıtlarını oluşturur, düzenler ve onaya gönderir. |
| Yönetici | Yönetici onayı aşamasındaki kayıtları onaylar veya reddeder. |
| Finans | Finans onayı aşamasındaki kayıtları onaylar veya reddeder. |
| Admin | Bütün aşamalarda işlem yapabilir. |

## Demo Kullanıcıları

| Rol | Kullanıcı adı | Şifre |
|---|---|---|
| Operatör | `operator` | `Operator123!` |
| Yönetici | `yonetici` | `Yonetici123!` |
| Finans | `finans` | `Finans123!` |
| Admin | `admin` | `Admin123!` |

> Demo kullanıcıları yalnızca geliştirme ve değerlendirme amacıyla oluşturulmuştur.

## Kurulum

### Gereksinimler

Projeyi çalıştırabilmek için aşağıdaki araçlar gereklidir:

- Visual Studio 2022
- .NET 9 SDK
- SQL Server Express LocalDB veya SQL Server
- Entity Framework Core araçları

### Projeyi Klonlama

```bash
git clone REPOSITORY_ADRESI
cd TrafficPenaltyManagement
```

Repository adresi oluşturulduktan sonra `REPOSITORY_ADRESI` bölümü güncellenmelidir.

### Veritabanı Bağlantısı

`TrafficPenaltyManagement/appsettings.json` dosyasındaki bağlantı cümlesini kendi SQL Server ortamınıza göre düzenleyin.

LocalDB örneği:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=TrafficPenaltyManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

### Paketleri Yükleme

Solution klasöründe aşağıdaki komutu çalıştırın:

```bash
dotnet restore
```

### Veritabanını Oluşturma

Visual Studio içerisinde:

1. `Tools → NuGet Package Manager → Package Manager Console` bölümünü açın.
2. Default project olarak `TrafficPenaltyManagement` projesini seçin.
3. Aşağıdaki komutu çalıştırın:

```powershell
Update-Database
```

Komut satırı kullanmak için:

```bash
dotnet ef database update --project TrafficPenaltyManagement/TrafficPenaltyManagement.csproj
```

Migration uygulandığında veritabanı tabloları ve demo kullanıcıları otomatik olarak oluşturulur.

### Uygulamayı Çalıştırma

Visual Studio içerisinde yeşil `https` çalıştırma düğmesine basabilirsiniz.

Komut satırı kullanmak için:

```bash
dotnet run --project TrafficPenaltyManagement/TrafficPenaltyManagement.csproj
```

Terminalde gösterilen `https://localhost:...` adresini tarayıcıda açın.

## Proje Yapısı

```text
TrafficPenaltyManagement
├── BLL
│   ├── Abstract
│   ├── Concrete
│   └── Exceptions
├── Controllers
├── Data
│   ├── Configurations
│   └── Seed
├── DTOs
├── Filters
├── Migrations
├── Models
│   ├── Common
│   ├── Entities
│   ├── Enums
│   └── ViewModels
├── Repository
│   ├── Abstract
│   └── Concrete
├── Services
│   ├── Abstract
│   ├── Concrete
│   └── Mapping
├── Views
└── wwwroot
```

## Teknik Kararlar

### Reddedilen Kayıt

Reddedilen ceza kaydı operatör tarafından düzenlenebilir. Kayıt tekrar onaya gönderildiğinde ret nedeni temizlenir ve süreç yönetici onayı aşamasından yeniden başlar. Yapılan güncelleme ve yeniden gönderme işlemleri onay geçmişine eklenir.

### Tamamlanan Kayıt

Tamamlanan trafik cezası değiştirilemez ve silinemez. Bu kural yalnızca kullanıcı arayüzünde değil, servis katmanında da kontrol edilir.

### Araç Silme

Trafik cezası bulunan araç silinemez. Kullanım dışı araçlar pasif hâle getirilebilir. Uygun araç silme işlemleri soft delete yöntemiyle gerçekleştirilir.

### Hata Yönetimi

İş kuralı ve yetki hataları merkezi bir action filter ile yakalanır. Kullanıcıya teknik hata ayrıntıları yerine anlaşılır mesajlar gösterilir.

### Güvenlik

Parolalar düz metin olarak saklanmaz. PBKDF2 algoritması kullanılarak özetlenir. Form işlemlerinde anti-forgery token kullanılır ve rol kontrolleri sunucu tarafında gerçekleştirilir.

## Test Edilen Temel Senaryolar

- Araç oluşturma, düzenleme, filtreleme ve silme
- Trafik cezası oluşturma ve onaya gönderme
- Yönetici onayı
- Finans onayı
- Tamamlanan kaydın değiştirilememesi
- Zorunlu ret nedeni
- Reddedilen kaydın düzenlenip tekrar gönderilmesi
- Kullanıcı rollerine göre menü ve işlem yetkileri
- Giriş ve çıkış işlemleri

## Geliştirici

Senanur Arslan