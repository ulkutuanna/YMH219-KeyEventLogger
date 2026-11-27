# YMH219-KeyEventLogger

Nesne Tabanlı Programlama (YMH 219) dersi için hazırlanmış, eğitsel bir **Key Event Logger** uygulamasıdır. Uygulama, klavye olaylarının nasıl yakalandığını ve olay bilgilerinin uygulama içinde nasıl işlendiğini gösterir.

> Bu uygulama gerçek bir sistem keyloggerı değildir. Yalnızca kendi penceresi aktifken yapılan tuş girişlerini gösterir.

## Kullanılan Teknolojiler

- C#
- .NET 10
- Windows Forms
- Visual Studio Community 2026
- Ek NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın veya ZIP olarak indirin.
2. Visual Studio ile `.sln` dosyasını açın.
3. **F5** tuşuyla uygulamayı çalıştırın.
4. **Başlat** butonuna basın, ardından klavyede tuşlara basın.

## Temel Özellikler

- Uygulama penceresi aktifken basılan tuşun adı ve saati listede gösterilir.
- **Başlat** ve **Durdur** butonlarıyla kayıt kontrol edilir.
- Kayıt durumu ekranda renkli bir yazıyla gösterilir (yeşil: açık, kırmızı: kapalı).
- **Temizle** butonu ekrandaki kayıtları siler.
- **Kaydet** butonu kayıtları `.txt` dosyasına yazar.
- Dosya kaydetme sırasında oluşabilecek hatalar kullanıcıya bildirilir.
- Kod, `KeyRecord` (tek bir kayıt) ve `KeyLogger` (kayıtları yöneten sınıf) olmak üzere nesne tabanlı yapıda düzenlenmiştir.

## Ekran Görüntüleri

![Kayıt açık](screenshots/ekran1.png)

![Kayıt kapalı](screenshots/ekran2.png)

![Kaydedilen txt dosyası](screenshots/ekran3.png)

## Güvenlik Sınırı

- Global keyboard hook kullanılmamıştır.
- Uygulama arka planda veya gizli çalışmaz.
- Başlangıçta otomatik çalışmaz.
- Parola veya kimlik bilgisi yakalanmaz.
- Başka uygulamalardan veri toplanmaz.
- Kayıtlar ağ üzerinden gönderilmez.

## Bilinen Sınırlamalar / Geliştirme Notları

- Sadece uygulama penceresi aktifken tuşlar yakalanır.
- İsteğe bağlı geliştirmeler (tuş istatistiği, tarih/saat filtresi) yapılmamıştır.

## Öğrenci Bilgileri

- Ad Soyad: Ülkü Tuanna Kara
- Öğrenci No: 250541077