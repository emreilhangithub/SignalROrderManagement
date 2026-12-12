# 🍽️ SignalR Restaurant – QR Kodlu Restoran Sipariş Yönetim Sistemi

ASP.NET Core 6 ve ASP.NET Core Web API teknolojileri kullanılarak geliştirilen, restoranların sipariş, masa, rezervasyon ve yönetim süreçlerini dijitalleştirmeyi amaçlayan web tabanlı bir restoran yönetim sistemidir.

Proje, katmanlı mimari (N-Tier Architecture) yaklaşımıyla tasarlanmış olup sürdürülebilir, modüler ve yönetilebilir bir yazılım yapısı hedeflenerek geliştirilmiştir. Backend tarafında oluşturulan Web API servisleri, müşteri ve yönetim arayüzlerinde tüketilerek uygulamanın farklı katmanları arasında veri iletişimi sağlanmıştır.

SignalR teknolojisi sayesinde anlık bildirim, mesajlaşma, sepet işlemleri, masa doluluk durumları ve dashboard istatistikleri gibi gerçek zamanlı işlemler gerçekleştirilmiştir. Ayrıca QR kod, rezervasyon, e-posta gönderimi ve kullanıcı yönetimi gibi özelliklerle restoran operasyonlarının dijital ortamda yönetilmesi hedeflenmiştir.

Proje geliştirme sürecinde SOLID prensipleri, nesne yönelimli programlama ve sürdürülebilir kod geliştirme yaklaşımları gözetilmiştir.

# 📸 Proje Kapağı

<p align="center"><img src="Images/Linkedin/01-linkedinkapak.png" alt="SignalR Restaurant" width="100%"></p>

# 📸 Proje Görselleri

<details open>
<summary>🖥️ Müşteri Arayüzü</summary>

| **Ana Sayfa** | **Kampanyalar** |
|---|---|
| <img src="Images/DefaultUI/anasayfa.png" width="420"> |<img src="Images/DefaultUI/kampanyalar.png" width="420"> |

| **Menü** | **Masa Seçimi** |
|---|---|
|<img src="Images/DefaultUI/menu.png" width="420"> | <img src="Images/DefaultUI/masasecimiyapilmadi.png" width="420"> |

| **Masa Seçimi Sonrası** | **Sepet** |
|---|---|
| <img src="Images/DefaultUI/masasecimiyapildi.png" width="420"> | <img src="Images/DefaultUI/sepet.png" width="420"> |

| **İletişim** | **Referanslar** |
|---|---|
| <img src="Images/DefaultUI/iletisim.png" width="420"> | <img src="Images/DefaultUI/referanslar.png" width="420"> |

| **Rezervasyon** | **Öne Çıkan Ürünler** |
|---|---|
| <img src="Images/DefaultUI/rezervasyon.png" width="420"> | <img src="Images/DefaultUI/onecikanlar.png" width="420"> |

<p align="center"><img src="Images/DefaultUI/anlikmesajlasma.png" width="700" alt="Anlık mesajlaşma"></p>
</details>

<details open>
<summary>⚙️ Yönetim Paneli</summary>

| Admin Giriş | Dashboard |
|---|---|
| <img src="Images/AdminUI/giris.png" width="420"> | <img src="Images/AdminUI/anasayfa.png" width="420"> |

| Masa QR Listesi | Masa QR Kod Oluşturma |
|---|---|
| <img src="Images/AdminUI/qrcodelistesi.png" width="420"> | <img src="Images/AdminUI/qrcodeolusturma.png" width="420"> |

| Sipariş Listesi | Sipariş Detayları |
|---|---|
| <img src="Images/AdminUI/siparisler.png" width="420"> | <img src="Images/AdminUI/siparisdetay.png" width="420"> |

| Sipariş Ekleme | Sipariş Güncelleme |
|---|---|
| <img src="Images/AdminUI/siparisekleme.png" width="420"> | <img src="Images/AdminUI/siparisguncelleme.png" width="420"> |

| İndirimler | İstatistikler |
|---|---|
| <img src="Images/AdminUI/indirimkuponu.png" width="420"> | <img src="Images/AdminUI/istatistik.png" width="420"> |

| Durumlar | Bildirimler |
|---|---|
| <img src="Images/AdminUI/durumlar.png" width="420"> | <img src="Images/AdminUI/bildirim.png" width="420"> |
</details>

<details open>
<summary>🏗️ Proje Mimarisi ve Veritabanı</summary>

| API Katmanı | Katmanlı Mimari | SQL Veritabanı |
|---|---|---|
| <img src="Images/api.png" width="280"> | <img src="Images/katmanlar.png" width="280"> | <img src="Images/sql.png" width="280"> |
</details>

---

# 🚀 Proje Özellikleri

## ⚙️ Yönetim Paneli

- Kategori ekleme, silme, güncelleme ve listeleme
- Ürün yönetimi ve kategoriye göre ürün işlemleri
- Hakkımızda, iletişim, indirim ve slider yönetimi
- Öne çıkan ürünlerin yönetimi
- Rezervasyonların görüntülenmesi ve yönetimi
- Gelen mesajların yönetimi
- Restoran masa yönetimi
- Bildirim yönetimi
- Gerçek zamanlı dashboard istatistikleri
- Anlık bağlı istemci sayılarının görüntülenmesi

## 🖥️ Müşteri Arayüzü

- Dinamik ana sayfa
- Kategorilere göre ürün listeleme
- Ürünleri sepete ekleme ve sepet işlemleri
- Masa seçimine göre sipariş akışı
- QR kod ile masa bazlı erişim senaryosu
- Rezervasyon oluşturma
- İletişim formu üzerinden mesaj gönderme
- Yemek tariflerini listeleme
- Kullanıcı kayıt ve giriş işlemleri

## ⚡ Gerçek Zamanlı İşlemler – SignalR

- Anlık dashboard istatistikleri
- Gerçek zamanlı bildirimler
- Anlık mesajlaşma
- Rezervasyonların canlı olarak takip edilmesi
- Masa doluluk durumlarının anlık güncellenmesi
- Bağlı istemci sayılarının görüntülenmesi
- Gerçek zamanlı ProgressBar güncellemeleri

## 🧩 Diğer Özellikler

- MailKit ile e-posta gönderimi
- QR kod oluşturma
- FluentValidation ile veri doğrulama
- AutoMapper ile DTO dönüşümleri
- RapidAPI üzerinden yemek tarifi verilerinin alınması
- API üzerinden veri alışverişi
- 404 özel hata sayfası

---

# 🛠️ Kullanılan Teknolojiler

| Teknoloji | Kullanım Alanı |
|---|---|
| ASP.NET Core 6 | Web uygulaması |
| ASP.NET Core Web API | Backend servisleri |
| SignalR | Gerçek zamanlı iletişim |
| Entity Framework Core | ORM ve veritabanı işlemleri |
| Microsoft SQL Server | İlişkisel veritabanı |
| LINQ | Veri sorgulama |
| AutoMapper | Nesne ve DTO dönüşümleri |
| FluentValidation | Veri doğrulama |
| MailKit | E-posta gönderimi |
| QRCoder | QR kod oluşturma |
| Identity | Kullanıcı kimlik doğrulama |
| Swagger | API dokümantasyonu |
| HTML5 / CSS3 | Arayüz geliştirme |
| Bootstrap | Responsive tasarım |
| JavaScript / jQuery | İstemci tarafı işlemler |
| AJAX | Asenkron HTTP istekleri |
| RapidAPI | Harici API entegrasyonu |

---

# 🏗️ Mimari Yapı

Projede katmanlı mimari yaklaşımı benimsenmiştir.

- **Entity Layer:** Veritabanı varlıkları
- **Data Access Layer:** Veritabanı işlemleri ve Repository yapısı
- **Business Layer:** İş kuralları ve servis yönetimi
- **DTO Layer:** Veri transfer nesneleri
- **API Layer:** HTTP servisleri ve endpoint yönetimi
- **WebUI Layer:** Admin ve müşteri arayüzleri

Backend tarafında geliştirilen API servisleri, kullanıcı arayüzünde HTTP istekleri aracılığıyla tüketilmektedir.

Proje geliştirilirken SOLID prensipleri, kod tekrarını azaltma ve sürdürülebilir kod yapısı gözetilmiştir.

---

## ⚙️ Kurulum

Projeyi yerel geliştirme ortamınızda çalıştırmak için aşağıdaki adımları takip edebilirsiniz.

### API adresi yapılandırması

Web arayüzü API istekleri için sabit port adresi kullanmaz. `SignalRWebUI/appsettings.json` içindeki `ApiSettings:BaseUrl` değeri, `SignalRApi` adlı HttpClient'ın temel adresidir. Controller ve ViewComponent çağrıları `CreateClient("SignalRApi")` üzerinden göreli endpoint kullanır.

API portu veya host adresi değişirse kod dosyalarını değiştirmek yerine yalnızca `appsettings.json` içindeki `BaseUrl` değerini güncelleyin. SignalR bağlantıları da aynı ayarı kullanır. Üretim ortamında bu değer environment variable veya `appsettings.Production.json` üzerinden yönetilmelidir.

**1. Repository'yi klonlayın.**

```bash
git clone https://github.com/emreilhangithub/SignalROrderManagement.git
```

**2. Solution dosyasını açın.**

`SignalROrderManagement.sln` dosyasını Visual Studio ile açın ve gerekli NuGet paketlerinin yüklenmesini sağlayın.

**3. Veritabanı bağlantısını yapılandırın.**

`SignalRDataAccessLayer/Concrete/SignalRContext.cs` dosyasında bulunan SQL Server bağlantı bilgisini kendi veritabanı ortamınıza göre güncelleyin.

**4. Veritabanını oluşturun.**

Visual Studio Package Manager Console üzerinden aşağıdaki proje ayarlarını yapın:

- **Default Project:** `SignalRDataAccessLayer`
- **Startup Project:** `SignalRApi`

Ardından mevcut Entity Framework Core migration'larını uygulayın:

```powershell
Update-Database
```

**5. Projeyi çalıştırın.**

Visual Studio'da Solution'a sağ tıklayarak **Properties → Startup Project** bölümünü açın.

`Multiple startup projects` seçeneğini etkinleştirin:

- `SignalRApi` → **Start**
- `SignalRWebUI` → **Start**
- Diğer projeler → **None**

Ayarları kaydettikten sonra `F5` tuşuyla API ve kullanıcı arayüzünü aynı anda başlatabilirsiniz.

> **Not:** SQL Server bağlantı bilgilerinizi kendi ortamınıza göre düzenleyin. Kişisel veya hassas bağlantı bilgilerini GitHub üzerinde paylaşmayın.

---

# 📚 Geliştirme Süreci ve Öğrenilenler

Bu proje sürecinde özellikle aşağıdaki konularda uygulamalı deneyim kazanılmıştır:

- ASP.NET Core Web API geliştirme
- Katmanlı mimari ile proje organizasyonu
- Entity Framework Core ile ilişkisel veritabanı yönetimi
- SignalR ile gerçek zamanlı uygulamalar geliştirme
- API tüketimi ve DTO yönetimi
- AJAX ile asenkron işlemler
- Kimlik doğrulama ve yetkilendirme
- E-posta ve QR kod entegrasyonları
- Gerçek zamanlı dashboard ve bildirim sistemleri
- Harici API entegrasyonları

---

# 🔧 Gelecek Geliştirmeler

Proje tamamlanmış bir eğitim uygulaması olmakla birlikte, gerçek bir restoran yönetim sistemine daha fazla yaklaşması için geliştirmeye açık tutulmaktadır.

**Planlanan geliştirmeler:**

- Sipariş, rezervasyon ve mesajlar için e-posta/bildirim otomasyonu
- Ürün değerlendirme ve müşteri yorumları
- Türkçe yemek tarifi yönetimi

---

# 🎓 Eğitim Bilgisi

- **Eğitim:** ASP.NET Core API SignalR ile QR Kodlu Sipariş Yönetimi
- **Eğitmen:** Murat Yücedağ
- **Eğitim Linki:** https://www.udemy.com/course/aspnet-core-api-signalr-ile-qr-kodlu-siparis-yonetimi/
- **Tamamlanma Tarihi:** 28 Kasım 2026
- **Sertifika:** https://www.udemy.com/certificate/UC-49415520-aa24-4405-8868-d40b16cfb15e/

---

# 👨‍💻 Geliştirici

**Mustafa Emre İlhan**

.NET Developer

Bu proje, ASP.NET Core ve gerçek zamanlı web uygulamaları konusundaki bilgi ve deneyimimi geliştirmek amacıyla hazırlanmıştır.
