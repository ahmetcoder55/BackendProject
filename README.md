# BackendProject - .NET 10 N-Tier Architecture Web API

Bu proje Clean Architecture (Temiz Mimari) kurallarını benimseyen, asenkron yapıda ve tam güvenli bir RESTful Web API projesidir.

---

## 🏗️ Mimari Yapı (N-Tier Architecture)

Proje, gevşek bağlılık (Loose Coupling) ve yüksek sürdürülebilirlik sağlamak amacıyla çift taraflı Unit of Work ve Repository tasarım desenleri kullanılarak katmanlara ayrılmıştır.
Ayriyeten bağımlılıkları en aza indirmek için Dependency Injection Tasarım deseni uygulanmıştır.
Başlıca Katmanlar:

* **BackendProject.API:** Dış dünyaya açılan kapımız. Controller yapılarını, endpoint tanımlamalarını ve API konfigürasyonlarını barındırır.
* **BackendProject.Business:** İş mantığının (Business Logic) döndüğü, servislerin ve doğrulama süreçlerinin yer aldığı katmandır.
* **BackendProject.DataAccess:** Veritabanı bağlamının (`AppDbContext`), repository beton sınıflarının ve Entity Framework Core (PostgreSQL) yapılandırmalarının bulunduğu katmandır.
* **BackendProject.Entities:** Veritabanı tablolarına karşılık gelen saf C# sınıflarının (Modellerin) yer aldığı katman.


Önemli Uyarı!

## 🛡️ .csproj ve Siber Güvenlik Özeti

.NET 10 Preview kullandığımız için projedeki ana OpenAPI paketi arka planda eski ve güvenlik açığı (çökertme riski) olan bir alt paket getiriyordu. 

Bu siber riskten kurtulmak için `.csproj` dosyamıza el ile şu satırı ekledik:
`<PackageReference Include="Microsoft.OpenApi" Version="2.7.5" />`

**Peki bu ne işe yaradı?**
Sistemi kandırıp o eski, hatalı paketi çöpe attırdık ve yerine Microsoft'un o açığı tamamen kapattığı en güvenli ve güncel sürümü entegre ettik. Böylece terminaldeki o can sıkıcı sarı uyarılar tamamen kayboldu ve kodumuz siber açıdan kaya gibi sağlam oldu.