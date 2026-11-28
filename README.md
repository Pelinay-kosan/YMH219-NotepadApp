# YMH219 - Not Defteri Uygulaması (NotepadApp)

C# ve Windows Forms ile geliştirilmiş, notları JSON formatında kalıcı olarak saklayan ve `.txt` olarak dışa aktarabilen masaüstü not defteri uygulamasıdır.

## Kullanılan Teknoloji / NuGet Paketleri
- C# / .NET (Windows Forms)
- `System.Text.Json` ve `System.IO`
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın veya indirin.
2. Çözüm dosyasını (`.slnx` / `.sln`) Visual Studio ile açın.
3. Projeyi derleyin ve çalıştırın (`F5`).

## Uygulamanın Temel Özellikleri
- Not ekleme, listeleme, düzenleme ve silme (`Not` sınıfı ve `List<Not>`)
- JSON serileştirme ile `notes.json` dosyasına kaydetme ve açılışta otomatik yükleme
- Eksik veya bozuk JSON dosyaları için `try-catch` hata yönetimi
- Seçili notu `SaveFileDialog` ve `StreamWriter` ile `.txt` olarak dışa aktarma
- Oluşturma/düzenleme tarihi gösterimi ve arama ile filtreleme

## Ekran Görüntüleri
![Not Defteri Ana Ekran](screenshots/ekran1.png)
![Not Arama ve Filtreleme](screenshots/ekran2.png)
![Not Kaydetme ve TXT Dışa Aktarma](screenshots/ekran3.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Notlar yerel `notes.json` dosyasında saklanır; bulut senkronizasyonu yoktur.

## Öğrenci Bilgileri
- **Ad Soyad:** [Adın Soyadın]
- **Öğrenci Numarası:** [Öğrenci Numaran]