namespace YMH219_Ek_Uygulama_Odevleri
{
    public partial class Form1 : Form
    {
        private readonly NotServisi _notServisi = new NotServisi();
        private List<Not> _notlar = new List<Not>();
        private Guid? _seciliNotId = null;

        private ListBox lstNotlar = null!;
        private TextBox txtBaslik = null!;
        private RichTextBox rtbIcerik = null!;
        private TextBox txtArama = null!;
        private Button btnYeni = null!;
        private Button btnKaydet = null!;
        private Button btnSil = null!;
        private Button btnTxtAktar = null!;
        private Label lblTarihBilgi = null!;
        private Label lblDurum = null!;

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
            NotlariYukleVeListele();
        }

        private void ArayuzuOlustur()
        {
            Text = "Not Defteri - YMH219";
            Size = new Size(860, 540);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(760, 480);

            Label lblArama = new Label
            {
                Text = "Ara:",
                Location = new Point(15, 18),
                Size = new Size(35, 23)
            };

            txtArama = new TextBox
            {
                Location = new Point(55, 15),
                Size = new Size(245, 25),
                PlaceholderText = "Başlık veya içerikte ara..."
            };
            txtArama.TextChanged += (_, _) => ListeyiGuncelle(txtArama.Text);

            lstNotlar = new ListBox
            {
                Location = new Point(15, 48),
                Size = new Size(285, 410),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left
            };
            lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;

            Label lblBaslik = new Label
            {
                Text = "Başlık:",
                Location = new Point(320, 18),
                Size = new Size(55, 23)
            };

            txtBaslik = new TextBox
            {
                Location = new Point(380, 15),
                Size = new Size(450, 25),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                PlaceholderText = "Not başlığını girin..."
            };

            Label lblIcerik = new Label
            {
                Text = "İçerik:",
                Location = new Point(320, 48),
                Size = new Size(60, 23)
            };

            rtbIcerik = new RichTextBox
            {
                Location = new Point(320, 75),
                Size = new Size(510, 310),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            lblTarihBilgi = new Label
            {
                Text = "Oluşturma: -  |  Son Düzenleme: -",
                Location = new Point(320, 392),
                Size = new Size(510, 22),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            btnYeni = new Button
            {
                Text = "Yeni Not",
                Location = new Point(320, 422),
                Size = new Size(115, 36),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            btnYeni.Click += BtnYeni_Click;

            btnKaydet = new Button
            {
                Text = "Kaydet",
                Location = new Point(445, 422),
                Size = new Size(115, 36),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            btnKaydet.Click += BtnKaydet_Click;

            btnSil = new Button
            {
                Text = "Sil",
                Location = new Point(570, 422),
                Size = new Size(115, 36),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            btnSil.Click += BtnSil_Click;

            btnTxtAktar = new Button
            {
                Text = "TXT Aktar",
                Location = new Point(695, 422),
                Size = new Size(135, 36),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            btnTxtAktar.Click += BtnTxtAktar_Click;

            lblDurum = new Label
            {
                Text = "Hazır.",
                Location = new Point(15, 468),
                Size = new Size(815, 22),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            Controls.AddRange(new Control[]
            {
                lblArama, txtArama, lstNotlar,
                lblBaslik, txtBaslik, lblIcerik, rtbIcerik, lblTarihBilgi,
                btnYeni, btnKaydet, btnSil, btnTxtAktar, lblDurum
            });
        }

        private void NotlariYukleVeListele()
        {
            _notlar = _notServisi.NotlariYukle();
            ListeyiGuncelle();
            FormuTemizle();
            lblDurum.Text = $"{_notlar.Count} not yüklendi.";
        }

        private void ListeyiGuncelle(string filtre = "")
        {
            string aranan = filtre.Trim().ToLowerInvariant();

            List<Not> filtrelenmis = string.IsNullOrEmpty(aranan)
                ? _notlar.OrderByDescending(n => n.DuzenlenmeTarihi).ToList()
                : _notlar
                    .Where(n =>
                        n.Baslik.ToLowerInvariant().Contains(aranan) ||
                        n.Icerik.ToLowerInvariant().Contains(aranan))
                    .OrderByDescending(n => n.DuzenlenmeTarihi)
                    .ToList();

            lstNotlar.BeginUpdate();
            lstNotlar.Items.Clear();
            foreach (Not not in filtrelenmis)
            {
                lstNotlar.Items.Add(not);
            }
            lstNotlar.EndUpdate();

            if (_seciliNotId.HasValue)
            {
                for (int i = 0; i < lstNotlar.Items.Count; i++)
                {
                    if (lstNotlar.Items[i] is Not item && item.Id == _seciliNotId.Value)
                    {
                        lstNotlar.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void FormuTemizle()
        {
            _seciliNotId = null;
            txtBaslik.Clear();
            rtbIcerik.Clear();
            lstNotlar.ClearSelected();
            lblTarihBilgi.Text = "Oluşturma: -  |  Son Düzenleme: -";
            txtBaslik.Focus();
        }

        private void LstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is not Not seciliNot)
            {
                return;
            }

            _seciliNotId = seciliNot.Id;
            txtBaslik.Text = seciliNot.Baslik;
            rtbIcerik.Text = seciliNot.Icerik;
            lblTarihBilgi.Text =
                $"Oluşturma: {seciliNot.OlusturmaTarihi:dd.MM.yyyy HH:mm:ss}  |  Son Düzenleme: {seciliNot.DuzenlenmeTarihi:dd.MM.yyyy HH:mm:ss}";
            lblDurum.Text = $"Seçili not: {seciliNot.Baslik}";
        }

        private void BtnYeni_Click(object? sender, EventArgs e)
        {
            FormuTemizle();
            lblDurum.Text = "Yeni not oluşturuluyor...";
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            string baslik = txtBaslik.Text.Trim();
            string icerik = rtbIcerik.Text;

            if (string.IsNullOrWhiteSpace(baslik) && string.IsNullOrWhiteSpace(icerik))
            {
                MessageBox.Show(
                    "Kaydetmek için en az başlık veya içerik girmelisiniz.",
                    "Eksik Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            if (string.IsNullOrWhiteSpace(baslik))
            {
                baslik = "Adsız Not";
            }

            DateTime simdi = DateTime.Now;
            Not hedefNot;

            if (_seciliNotId.HasValue)
            {
                Not? mevcutNot = _notlar.FirstOrDefault(n => n.Id == _seciliNotId.Value);
                if (mevcutNot == null)
                {
                    MessageBox.Show("Seçili not bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                mevcutNot.Baslik = baslik;
                mevcutNot.Icerik = icerik;
                mevcutNot.DuzenlenmeTarihi = simdi;
                hedefNot = mevcutNot;
            }
            else
            {
                hedefNot = new Not
                {
                    Baslik = baslik,
                    Icerik = icerik,
                    OlusturmaTarihi = simdi,
                    DuzenlenmeTarihi = simdi
                };
                _notlar.Add(hedefNot);
                _seciliNotId = hedefNot.Id;
            }

            if (_notServisi.NotlariKaydet(_notlar))
            {
                ListeyiGuncelle(txtArama.Text);
                lblTarihBilgi.Text =
                    $"Oluşturma: {hedefNot.OlusturmaTarihi:dd.MM.yyyy HH:mm:ss}  |  Son Düzenleme: {hedefNot.DuzenlenmeTarihi:dd.MM.yyyy HH:mm:ss}";
                lblDurum.Text = $"\"{hedefNot.Baslik}\" kaydedildi ({simdi:HH:mm:ss}).";
            }
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (!_seciliNotId.HasValue)
            {
                MessageBox.Show(
                    "Lütfen silmek için listeden bir not seçin.",
                    "Not Seçilmedi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            Not? silinecekNot = _notlar.FirstOrDefault(n => n.Id == _seciliNotId.Value);
            if (silinecekNot == null)
            {
                return;
            }

            DialogResult onay = MessageBox.Show(
                $"\"{silinecekNot.Baslik}\" başlıklı notu silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (onay != DialogResult.Yes)
            {
                return;
            }

            _notlar.Remove(silinecekNot);

            if (_notServisi.NotlariKaydet(_notlar))
            {
                FormuTemizle();
                ListeyiGuncelle(txtArama.Text);
                lblDurum.Text = $"\"{silinecekNot.Baslik}\" silindi.";
            }
        }

        private void BtnTxtAktar_Click(object? sender, EventArgs e)
        {
            Not? aktarilacakNot = null;

            if (_seciliNotId.HasValue)
            {
                aktarilacakNot = _notlar.FirstOrDefault(n => n.Id == _seciliNotId.Value);
            }

            string baslik = string.IsNullOrWhiteSpace(txtBaslik.Text) ? "Not" : txtBaslik.Text.Trim();
            string icerik = rtbIcerik.Text;

            if (aktarilacakNot == null && string.IsNullOrWhiteSpace(txtBaslik.Text) && string.IsNullOrWhiteSpace(icerik))
            {
                MessageBox.Show(
                    "Dışa aktarılacak bir not seçin veya içerik girin.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            Not geciciNot = aktarilacakNot ?? new Not
            {
                Baslik = baslik,
                Icerik = icerik,
                OlusturmaTarihi = DateTime.Now,
                DuzenlenmeTarihi = DateTime.Now
            };

            foreach (char gecersizKarakter in Path.GetInvalidFileNameChars())
            {
                baslik = baslik.Replace(gecersizKarakter, '_');
            }

            using SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Notu TXT Olarak Kaydet",
                Filter = "Metin Dosyası (*.txt)|*.txt",
                FileName = $"{baslik}.txt",
                DefaultExt = "txt"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                if (_notServisi.TxtOlarakDisaAktar(geciciNot, dialog.FileName))
                {
                    lblDurum.Text = $"TXT dosyasına aktarıldı: {Path.GetFileName(dialog.FileName)}";
                    MessageBox.Show(
                        "Not başarıyla .txt dosyasına aktarıldı.",
                        "Başarılı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
        }
    }
}