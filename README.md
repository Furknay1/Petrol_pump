# Petrol Pump Management System (Akaryakıt İstasyonu Yönetim Sistemi)

Bu proje, bir akaryakıt istasyonunun günlük işleyişini, personelini, tedarikçilerini, yakıt envanterini ve faturalandırma süreçlerini yönetmek için geliştirilmiş bir Windows Forms (C#) uygulamasıdır.

## 🚀 Özellikler

- **Admin Paneli:**
  - Genel istatistikleri ve durum özetini görüntüleme (Dashboard).
  - Personel ekleme, silme ve düzenleme.
  - Akaryakıt pompalarını (makineler) yönetme.
  - Yakıt türleri ve stok takibi.
  - Tedarikçi bilgileri ve alımların yönetimi.
- **Personel Paneli:**
  - Müşterilere yakıt satışı ve fatura kesimi (Fatura modülü).
- **Güvenli Giriş Sistemi:**
  - Personel ve Admin için rol tabanlı (Role-based) giriş yapısı.
- **Yerel Veritabanı:**
  - SQL Server LocalDB kullanılarak verilerin yerel cihazda tutulması (`petrol_pump1.mdf`).

## 🛠️ Kullanılan Teknolojiler

- **Dil:** C# (.NET Framework)
- **Arayüz:** Windows Forms (WinForms)
- **Veritabanı:** Microsoft SQL Server (LocalDB)
- **Veri Erişimi:** ADO.NET (SqlDataAdapter, SqlCommand vs.)
- **Bileşenler:** Gelişmiş veri görünümü ve UI için DevExpress kullanılmıştır (Gereksinimlerde belirtilmiştir).

## ⚙️ Kurulum ve Çalıştırma

Projeyi kendi bilgisayarınızda çalıştırmak için aşağıdaki adımları izleyin:

### Ön Koşullar
- **Visual Studio 2019 veya 2022** (.NET masaüstü geliştirme iş yükü yüklü olmalı)
- **SQL Server Express LocalDB** (Visual Studio kurulumu ile birlikte genellikle gelir)
- **DevExpress Bileşenleri** (Eğer projeyi düzenlerken form tasarımcılarında hata alırsanız DevExpress'in sisteminizde kurulu olduğundan emin olun)

### Adımlar

1. Bu depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/KULLANICI_ADINIZ/petrol_pump1.git
   ```
2. İndirdiğiniz klasör içindeki `petrol_pump1.sln` dosyasına çift tıklayarak projeyi Visual Studio'da açın.
3. Çözüm Gezgini'nde (Solution Explorer) sağ tıklayıp **Rebuild Solution (Çözümü Yeniden Derle)** seçeneğini seçin. Bu adım NuGet paketlerinin (varsa) indirilmesini sağlar.
4. `F5` tuşuna basarak veya üst menüden **Start (Başlat)** diyerek uygulamayı çalıştırın.
5. Veritabanı bağlantısı bağıl yol (relative path) olarak `|DataDirectory|` kullanacak şekilde ayarlanmıştır, bu yüzden proje çalıştığı dizindeki (örneğin `bin\Debug`) veritabanı dosyasını kullanacaktır. Ek bir SQL yapılandırması gerektirmez!

### Giriş Bilgileri
Veritabanı başlangıçta boş ise, ilk admin kullanıcısını oluşturmak için `Admin` tablosuna SQL Server Object Explorer üzerinden manuel bir kayıt eklemeniz gerekebilir. Eğer test verisi içeriyorsa:
- **Kullanıcı Adı:** `test`
- **Şifre:** `1234`
*(Not: Bu bilgiler veritabanında test amaçlı bulunabilir, projenizi inceleyip gerekirse kendi şifrenizi güncelleyin.)*

## 📁 Proje Yapısı

- `Form1.cs`: Giriş ekranı ve kimlik doğrulama işlemleri.
- `Admin.cs`: Yönetici ekranı, admin kayıtlarını listeleme işlemleri.
- `dashboard.cs`: Sistemin özet durumunu gösteren kontrol paneli.
- `fatura.cs`: Yakıt satışı ve fatura işlemleri (Personel ekranı).
- `makineler.cs`, `personeller.cs`, `tedarikci.cs`, `yakit.cs`: Sistemin temel varlıklarını (entity) yönettiğimiz (CRUD işlemleri) ana formlar.
- `funcksion.cs`: Veritabanı bağlantısı (`SqlConnection`) ve ortak SQL sorgu işlevlerinin (DataTable doldurma vb.) bulunduğu yardımcı sınıf.

## 📝 Katkıda Bulunma

Bu proje ödev veya öğrenme amaçlı geliştirilmiştir. Eğer projeyi geliştirmek isterseniz Pull Request (PR) gönderebilirsiniz. Olası geliştirmeler:
- Şifrelerin veritabanında MD5 veya SHA-256 ile hashlenerek saklanması.
- Form geçişlerinde performans iyileştirmeleri.
- DevExpress dışı standart kontrollerle açık kaynaklı bir varyasyonun yapılması.

## 📜 Lisans

Bu proje MIT Lisansı altında lisanslanmıştır. Dilediğiniz gibi kullanabilir, değiştirebilir ve dağıtabilirsiniz.
