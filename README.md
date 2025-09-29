## 🌐 Northwind MVC Web Uygulaması

[![Build](https://github.com/Enesduger/MVC_Northwind_View/actions/workflows/dotnet.yml/badge.svg)](https://github.com/Enesduger/MVC_Northwind_View/actions/workflows/dotnet.yml)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)
![License](https://img.shields.io/badge/license-MIT-green)

Bu depo, Northwind veritabanı üzerinde çalışan ASP.NET Core MVC tabanlı bir örnek uygulamadır. Kategori, Ürün, Tedarikçi, Müşteri ve Sipariş tabloları için CRUD işlemlerini, Bootstrap ile responsive arayüzü ve EF Core ile veri erişimi örneklerini içerir.

---

### Özellikler
- **CRUD**: `Categories`, `Products`, `Suppliers`, `Customers`, `Orders`
- **Bağımlı seçimler**: Ürün/Sipariş formlarında kategori, tedarikçi, taşıyıcı gibi ilişkili alanlar
- **Bootstrap 5 arayüz**: Modern ve responsive tasarım
- **Model Doğrulama**: Sunucu tarafı validasyon ve hata gösterimi
- **Entity Framework Core**: SQL Server üzerinde veri erişimi
- **Hata Yönetimi**: Null/referans kısıtları için kullanıcı dostu mesajlar

---

### Teknolojiler
- ASP.NET Core MVC (Target Framework: `net8.0`)
- C#
- Entity Framework Core (SQL Server)
- SQL Server / Northwind DB
- Bootstrap 5

---

### Kurulum ve Çalıştırma
1) Depoyu klonlayın:
```bash
git clone https://github.com/Enesduger/MVC_Northwind_View.git
cd MVC_Northwind_View
```
2) `appsettings.json` içinde bağlantı dizesini ayarlayın:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=Northwind;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```
3) IDE ile çalıştırın veya komut satırından başlatın:
```bash
dotnet restore
dotnet build
dotnet run --project MVC_Northwind_View/MVC_Northwind_View.csproj
```
4) Varsayılan rota: `Categories/Index`

Not: Northwind şemasını kurmak için `MVC_Northwind_View/Data/NorthwindDB.sql` dosyasını kullanabilirsiniz.

---

### Ekran Görüntüleri

Kategoriler

![Categories Index](screenshots/Categories-Index.png)

Müşteriler

![Customers Index](screenshots/Customers-Index.png)

Tedarikçiler

![Suppliers Index](screenshots/Suppliers-Index.png)

Ürünler

![Products Index](screenshots/Products-Index.png)

Siparişler

![Orders Index](screenshots/Orders-Index.png)
![Sipariş Oluşturma](screenshots/Create-Orders.png)
![Sipariş Güncelleme](screenshots/Update-Orders.png)
![Sipariş Silme](screenshots/Delete-Orders.png)

---

### Proje Yapısı (özet)
- `Controllers/` — MVC denetleyicileri (Categories, Products, Suppliers, Customers, Orders)
- `Models/` — EF Core varlıkları ve view modelleri
- `Views/` — Razor görünümleri ve layout
- `wwwroot/` — Statik dosyalar (css, js, lib)
- `Data/NorthwindDB.sql` — Örnek veritabanı betiği

---

### Geliştirme
- .NET 8 SDK önerilir
- Visual Studio 2022 veya VS Code + C# eklentisiyle geliştirilebilir
- Kod üretimi için `Microsoft.VisualStudio.Web.CodeGeneration.Design` paketi kullanılmıştır

---

### Lisans
Bu proje, depodaki `LICENSE.txt` kapsamındadır.

---

### Bağlantılar
- Repo: `https://github.com/Enesduger/MVC_Northwind_View`