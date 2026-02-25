# Winget Seçmeli Güncelleme Aracı (Winget Selective Update Tool)

Winget Seçmeli Güncelleme Aracı, Windows Paket Yöneticisi (`winget`) için geliştirilmiş basit, hızlı ve kullanıcı dostu bir grafiksel arayüzdür (GUI). Bu araç sayesinde bilgisayarınızda güncellenmeyi bekleyen programları kolayca listeleyebilir, sadece istediklerinizi seçerek güncelleyebilir veya güncellemek istemediklerinizi gizleyebilirsiniz.

## 🖥️ Ekran Görüntüsü

![Açıklama Metni](screen.png)

## 🚀 Özellikler (Features)

- **Seçmeli Güncelleme:** Komut satırında tek tek güncellemek yerine, güncellenebilir programların listesini görerek sadece istediklerinizi seçip güncelleyin.
- **İstenmeyen Güncellemeleri Gizleme:** Güncellemek istemediğiniz veya sorunlu olduğunu düşündüğünüz sürümleri gizleyerek listeden kaldırabilirsiniz. Gizlenen öğeleri daha sonra ayarlardan yönetebilirsiniz.
- **Çoklu Dil Desteği:** Araç 4 farklı dil destekler: Türkçe (TR), İngilizce (EN), Almanca (DE) ve Rusça (RU).
- **Otomatik Onaylama (Auto Confirm):** Winget güncellemeleri sırasında sıkça çıkan sözleşme onaylarını otomatik olarak kabul ederek süreci hızlandırır.
- **Canlı Çıktı Takibi:** Güncelleme işleminin anlık terminal çıktılarını uygulama içinden canlı olarak takip edebilirsiniz.

## 📋 Gereksinimler

- Windows 10 veya Windows 11
- Windows Package Manager (`winget`) yüklü olmalıdır (Genellikle Windows 11'de yüklü olarak gelir).
- .NET 10.0 (Projeyi derleyip çalıştırmak için gereklidir).

## 🛠 Kullanım ve Kurulum

Projeyi klonlayın veya indirin. Visual Studio veya .NET CLI kullanarak projeyi derleyebilirsiniz:

```bash
git clone https://github.com/fatihtuzcu28/Winget_Update_Tool.git
cd winget
dotnet build
dotnet run
```

Eğer derlenmiş `exe` dosyasına sahipseniz, direkt olarak uygulamayı çalıştırabilirsiniz.

## 📖 Nasıl Kullanılır?

1. **"Güncellemeleri Bul"** (Find Updates) butonuna tıklayarak Winget üzerinden güncellenebilir programları tarayın.
2. Listede görünen programlar arasından güncellemek istediklerinizi **kutucukları işaretleyerek seçin**.
3. Eğer bir programı güncellemek istemiyorsanız, **sağ tıklayarak gizleyebilirsiniz**.
4. **"Seçilenleri Güncelle"** (Update Selected) butonuna basarak güncelleme işlemini başlatın. Programları kurarken terminal çıktılarını alttaki siyah ekrandan takip edebilirsiniz.
5. Sağ üstteki **"Ayarlar"** kısmından arayüz dilini değiştirebilir, **"Gizlenenleri Yönet"** ile engellediğiniz program güncellemelerini tekrar görünür yapabilirsiniz.

## 📝 Lisans ve Katkıda Bulunma

Eğer bu aracı geliştirmek isterseniz her zaman Pull Request gönderebilirsiniz! Geri bildirimleriniz ve hata (bug) bildirimleriniz için 'Issues' sekmesinden konu açabilirsiniz.
