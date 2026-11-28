using System.Text;
using System.Text.Json;

namespace YMH219_Ek_Uygulama_Odevleri
{
    public class NotServisi
    {
        private readonly string _dosyaYolu;
        private readonly JsonSerializerOptions _jsonAyarlari;

        public NotServisi(string dosyaAdi = "notes.json")
        {
            _dosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dosyaAdi);
            _jsonAyarlari = new JsonSerializerOptions
            {
                WriteIndented = true
            };
        }

        public List<Not> NotlariYukle()
        {
            try
            {
                if (!File.Exists(_dosyaYolu))
                {
                    return new List<Not>();
                }

                string icerik = File.ReadAllText(_dosyaYolu, Encoding.UTF8);

                if (string.IsNullOrWhiteSpace(icerik))
                {
                    return new List<Not>();
                }

                List<Not>? notlar = JsonSerializer.Deserialize<List<Not>>(icerik, _jsonAyarlari);
                return notlar ?? new List<Not>();
            }
            catch (JsonException ex)
            {
                MessageBox.Show(
                    $"Not dosyası (notes.json) bozuk veya geçersiz JSON formatında.\nUygulama boş liste ile başlatılacak.\n\nDetay: {ex.Message}",
                    "JSON Okuma Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return new List<Not>();
            }
            catch (IOException ex)
            {
                MessageBox.Show(
                    $"Not dosyası okunurken bir G/Ç hatası oluştu.\n\nDetay: {ex.Message}",
                    "Dosya Okuma Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return new List<Not>();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Beklenmeyen bir hata oluştu.\n\nDetay: {ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return new List<Not>();
            }
        }

        public bool NotlariKaydet(List<Not> notlar)
        {
            try
            {
                string json = JsonSerializer.Serialize(notlar, _jsonAyarlari);
                File.WriteAllText(_dosyaYolu, json, Encoding.UTF8);
                return true;
            }
            catch (IOException ex)
            {
                MessageBox.Show(
                    $"Notlar kaydedilirken dosya erişim hatası oluştu.\n\nDetay: {ex.Message}",
                    "Kaydetme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Notlar kaydedilirken beklenmeyen bir hata oluştu.\n\nDetay: {ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }
        }

        public bool TxtOlarakDisaAktar(Not not, string hedefDosyaYolu)
        {
            try
            {
                using StreamWriter writer = new StreamWriter(hedefDosyaYolu, false, Encoding.UTF8);
                writer.WriteLine($"Başlık: {not.Baslik}");
                writer.WriteLine($"Oluşturulma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm:ss}");
                writer.WriteLine($"Son Düzenleme: {not.DuzenlenmeTarihi:dd.MM.yyyy HH:mm:ss}");
                writer.WriteLine(new string('-', 40));
                writer.WriteLine(not.Icerik);
                return true;
            }
            catch (IOException ex)
            {
                MessageBox.Show(
                    $"TXT dosyası yazılırken hata oluştu.\n\nDetay: {ex.Message}",
                    "Dışa Aktarma Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Dışa aktarma sırasında beklenmeyen bir hata oluştu.\n\nDetay: {ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }
        }
    }
}