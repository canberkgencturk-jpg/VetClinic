using System.Drawing;
using System.Net.Mail;
using VetClinic.Animals;
using VetClinic.Data;
using VetClinic.Domain;

namespace VetClinic
{
    // Role göre menü, hayvan sahibi, randevu ve muayene (hastalık tanısı) ekranları
    public partial class Form1
    {
        private readonly SahipDb sahipDb = new();
        private readonly RandevuDb randevuDb = new();
        private readonly MuayeneDb muayeneDb = new();
        private string aktifRol = "";

        // ---------------- MENÜ ----------------

        private void MenuyuOlustur(string kullaniciAdi)
        {
            var akis = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(12, 8, 8, 0)
            };

            akis.Controls.Add(new Label
            {
                Text = "VETCLINIC\n" + kullaniciAdi + "\n(" + aktifRol + ")",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = false,
                Width = 190,
                Height = 90
            });

            if (aktifRol == "Veteriner")
            {
                MenuBasligi(akis, "HAYVAN İŞLEMLERİ");
                akis.Controls.Add(MenuButonu("＋  Hayvan Ekle", (s, e) => HayvanFormunuGoster(false)));
                akis.Controls.Add(MenuButonu("✎  Hayvan Güncelle", (s, e) => HayvanFormunuGoster(true)));
                akis.Controls.Add(MenuButonu("−  Hayvan Sil", (s, e) => HayvanSil()));
                akis.Controls.Add(MenuButonu("☷  Hayvanları Listele", (s, e) => HayvanlariListele()));
                akis.Controls.Add(MenuButonu("⌕  Hayvan Ara", (s, e) => HayvanArama()));

                MenuBasligi(akis, "RANDEVU");
                akis.Controls.Add(MenuButonu("☷  Randevuları Görüntüle", (s, e) => RandevulariListele()));

                MenuBasligi(akis, "MUAYENE");
                akis.Controls.Add(MenuButonu("✚  Hastalık Tanısı Koy", (s, e) => TaniFormunuGoster()));
                akis.Controls.Add(MenuButonu("✦  AI Hastalık Tahmini", (s, e) => HastalikTahmininiGoster()));
            }
            else
            {
                MenuBasligi(akis, "HAYVANLAR");
                akis.Controls.Add(MenuButonu("☷  Hayvanları Listele", (s, e) => HayvanlariListele()));

                MenuBasligi(akis, "HAYVAN SAHİPLERİ");
                akis.Controls.Add(MenuButonu("＋  Hayvan Sahibi Ekle", (s, e) => SahipFormunuGoster()));
                akis.Controls.Add(MenuButonu("⌕  Sahip Ara / Sil", (s, e) => SahipAraSilGoster()));

                MenuBasligi(akis, "RANDEVU");
                akis.Controls.Add(MenuButonu("＋  Randevu Oluştur", (s, e) => RandevuFormunuGoster()));
                akis.Controls.Add(MenuButonu("☷  Randevuları Listele / Sil", (s, e) => RandevulariListele()));
            }

            menuPanel.Controls.Add(akis);
        }

        private static void MenuBasligi(FlowLayoutPanel akis, string metin)
        {
            akis.Controls.Add(new Label
            {
                Text = metin,
                ForeColor = Color.FromArgb(150, 165, 185),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                AutoSize = false,
                Width = 190,
                Height = 30,
                TextAlign = ContentAlignment.BottomLeft
            });
        }

        // ---------------- HAYVAN EKLERKEN SAHİP SEÇİMİ (veteriner) ----------------

        // Yeni hayvanın hangi sahibe ait olduğunu soran küçük pencere. İptal edilirse null döner.
        private int? SahipSec()
        {
            var sahipler = sahipDb.FindAll();
            if (sahipler.Count == 0)
            {
                Uyari("Kayıtlı hayvan sahibi yok. Önce sekreterin bir hayvan sahibi eklemesi gerekir.");
                return null;
            }

            using var pencere = new Form
            {
                Text = "Hayvan sahibini seçin",
                ClientSize = new Size(420, 130),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };
            var combo = new ComboBox { Left = 15, Top = 40, Width = 390, DropDownStyle = ComboBoxStyle.DropDownList };
            combo.Items.AddRange(sahipler
                .Select(s => new Secenek<Owner>(s, $"{s.FullName}  ({s.Phone})"))
                .ToArray());
            combo.SelectedIndex = 0;

            var tamam = new Button { Text = "Tamam", Left = 230, Top = 85, Width = 85, DialogResult = DialogResult.OK };
            var iptal = new Button { Text = "İptal", Left = 320, Top = 85, Width = 85, DialogResult = DialogResult.Cancel };
            pencere.Controls.AddRange(new Control[]
            {
                new Label { Text = "Bu hayvan hangi hayvan sahibine ait?", Left = 15, Top = 15, AutoSize = true },
                combo, tamam, iptal
            });
            pencere.AcceptButton = tamam;
            pencere.CancelButton = iptal;

            if (pencere.ShowDialog(this) == DialogResult.OK && combo.SelectedItem is Secenek<Owner> secili)
                return secili.Deger.OwnerId;
            return null;
        }

        // ---------------- HAYVAN SAHİBİ EKLE (sekreter) ----------------

        private void SahipFormunuGoster()
        {
            contentPanel.Controls.Clear();
            gridHost = null!;

            var sayfa = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5 };
            sayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            sayfa.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            sayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            sayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            sayfa.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            sayfa.Controls.Add(BaslikEtiketi("Hayvan Sahibi Ekle"), 0, 0);

            var txtAdSoyad = new TextBox { Dock = DockStyle.Left, Width = 340 };
            var txtTelefon = new TextBox { Dock = DockStyle.Left, Width = 340, PlaceholderText = "05XXXXXXXXX" };
            var txtEmail = new TextBox { Dock = DockStyle.Left, Width = 340 };
            var txtAdres = new TextBox { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical };

            var alanlar = AlanTablosu();
            AlanSatiri(alanlar, "Ad soyad", txtAdSoyad);
            AlanSatiri(alanlar, "Telefon", txtTelefon);
            AlanSatiri(alanlar, "E-posta (isteğe bağlı)", txtEmail);
            AlanSatiri(alanlar, "Adres (isteğe bağlı)", txtAdres, 70);
            sayfa.Controls.Add(alanlar, 0, 1);

            var kaydet = new Button { Text = "Hayvan Sahibini Kaydet", Dock = DockStyle.Left, Width = 200 };
            var kaydetPaneli = new Panel { Dock = DockStyle.Fill };
            kaydetPaneli.Controls.Add(kaydet);
            sayfa.Controls.Add(kaydetPaneli, 0, 2);

            sayfa.Controls.Add(new Label
            {
                Text = "Kayıtlı hayvan sahipleri",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.BottomLeft
            }, 0, 3);

            var grid = YeniGrid();
            grid.Columns.Add(Kolon("No", 60));
            grid.Columns.Add(Kolon("Ad soyad"));
            grid.Columns.Add(Kolon("Telefon", 130));
            grid.Columns.Add(Kolon("E-posta", 200));
            grid.Columns.Add(Kolon("Adres"));
            sayfa.Controls.Add(grid, 0, 4);

            void Yukle()
            {
                grid.Rows.Clear();
                foreach (var o in sahipDb.FindAll())
                    grid.Rows.Add(o.OwnerId, o.FullName, o.Phone, o.Email, o.Address);
            }

            kaydet.Click += (s, e) =>
            {
                try
                {
                    var adSoyad = txtAdSoyad.Text.Trim();
                    if (adSoyad.Length == 0) { Uyari("Ad soyad boş bırakılamaz."); return; }

                    if (txtTelefon.Text.Trim().Length == 0) { Uyari("Telefon boş bırakılamaz."); return; }
                    if (txtTelefon.Text.Any(c => !(char.IsDigit(c) || " -()+".Contains(c))))
                    {
                        Uyari("Telefon numarası sadece rakam içermeli.");
                        return;
                    }

                    var telefon = new string(txtTelefon.Text.Where(char.IsDigit).ToArray());
                    if (telefon.Length == 12 && telefon.StartsWith("90")) telefon = "0" + telefon.Substring(2);
                    if (telefon.Length < 10 || telefon.Length > 11)
                    {
                        Uyari("Telefon numarası 10 veya 11 haneli olmalı (örn. 05321234567).");
                        return;
                    }

                    var email = txtEmail.Text.Trim();
                    if (email.Length > 0 && !MailAddress.TryCreate(email, out _))
                    {
                        Uyari("E-posta adresi geçerli bir biçimde değil.");
                        return;
                    }

                    if (sahipDb.FindAll().Any(o => o.Phone == telefon))
                    {
                        Uyari("Bu telefon numarasıyla kayıtlı bir hayvan sahibi zaten var.");
                        return;
                    }

                    sahipDb.Add(new Owner
                    {
                        FullName = adSoyad,
                        Phone = telefon,
                        Email = email,
                        Address = txtAdres.Text.Trim()
                    });

                    Bilgi("Hayvan sahibi kaydedildi.");
                    txtAdSoyad.Clear();
                    txtTelefon.Clear();
                    txtEmail.Clear();
                    txtAdres.Clear();
                    Yukle();
                }
                catch (Exception ex) { Hata(ex); }
            };

            contentPanel.Controls.Add(sayfa);
            try { Yukle(); } catch (Exception ex) { Hata(ex); }
        }

        // ---------------- SAHİP ARA / SİL (sekreter) ----------------

        private void SahipAraSilGoster()
        {
            contentPanel.Controls.Clear();
            gridHost = null!;

            var sayfa = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
            sayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            sayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            sayfa.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            sayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            sayfa.Controls.Add(BaslikEtiketi("Hayvan Sahiplerini Ara / Sil"), 0, 0);

            var txtAra = new TextBox { Dock = DockStyle.Left, Width = 320, PlaceholderText = "İsim veya telefon yazın..." };
            var araPaneli = new Panel { Dock = DockStyle.Fill };
            araPaneli.Controls.Add(txtAra);
            sayfa.Controls.Add(araPaneli, 0, 1);

            var grid = YeniGrid();
            grid.Columns.Add(Kolon("No", 60));
            grid.Columns.Add(Kolon("Ad soyad"));
            grid.Columns.Add(Kolon("Telefon", 130));
            grid.Columns.Add(Kolon("E-posta", 200));
            grid.Columns.Add(Kolon("Hayvan sayısı", 110));
            sayfa.Controls.Add(grid, 0, 2);

            void Yukle()
            {
                grid.Rows.Clear();
                var ifade = txtAra.Text.Trim();
                var liste = ifade.Length == 0 ? sahipDb.FindAll() : sahipDb.Ara(ifade);
                foreach (var o in liste)
                    grid.Rows.Add(o.OwnerId, o.FullName, o.Phone, o.Email, sahipDb.HayvanSayisi(o.OwnerId));
            }

            // Yazdıkça anlık filtreleme
            txtAra.TextChanged += (s, e) =>
            {
                try { Yukle(); } catch (Exception ex) { Hata(ex); }
            };

            var sil = new Button { Text = "Seçili Sahibi Sil", Dock = DockStyle.Left, Width = 200 };
            sil.Click += (s, e) =>
            {
                if (grid.CurrentRow == null ||
                    !int.TryParse(Convert.ToString(grid.CurrentRow.Cells[0].Value), out var sahipId))
                {
                    Bilgi("Silmek için listeden bir hayvan sahibi seçin.");
                    return;
                }

                var ad = Convert.ToString(grid.CurrentRow.Cells[1].Value);
                try
                {
                    int hayvanSayisi = sahipDb.HayvanSayisi(sahipId);
                    var cevap = MessageBox.Show(
                        $"'{ad}' adlı hayvan sahibi silinsin mi?\n\n" +
                        $"Sahibin kayıtlı {hayvanSayisi} hayvanı ile bunlara ait randevu, muayene ve aşı kayıtları da silinir.",
                        "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (cevap != DialogResult.Yes) return;

                    sahipDb.Remove(sahipId);
                    Yukle();
                }
                catch (Exception ex) { Hata(ex); }
            };
            var altPanel = new Panel { Dock = DockStyle.Fill };
            altPanel.Controls.Add(sil);
            sayfa.Controls.Add(altPanel, 0, 3);

            contentPanel.Controls.Add(sayfa);
            try { Yukle(); } catch (Exception ex) { Hata(ex); }
        }

        // ---------------- RANDEVU OLUŞTUR (sekreter) ----------------

        private void RandevuFormunuGoster()
        {
            var sahipListesi = sahipDb.FindAll();
            if (sahipListesi.Count == 0)
            {
                Uyari("Randevu oluşturmak için önce bir hayvan sahibi eklenmeli.");
                return;
            }

            contentPanel.Controls.Clear();
            gridHost = null!;

            var sayfa = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            sayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            sayfa.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            sayfa.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            sayfa.Controls.Add(BaslikEtiketi("Randevu Oluştur"), 0, 0);

            var cmbSahip = SahipComboOlustur(sahipListesi);
            var cmbHayvan = YeniHayvanCombosu();
            cmbSahip.SelectedIndexChanged += (s, e) => HayvanlariSahibeGoreDoldur(cmbHayvan, cmbSahip);
            HayvanlariSahibeGoreDoldur(cmbHayvan, cmbSahip);

            var dtTarih = new DateTimePicker
            {
                Width = 160,
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today,
                Value = DateTime.Today.AddDays(1)
            };
            var dtSaat = new DateTimePicker
            {
                Width = 100,
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true,
                Value = DateTime.Today.AddHours(10)
            };
            var tarihPaneli = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            tarihPaneli.Controls.Add(dtTarih);
            tarihPaneli.Controls.Add(dtSaat);

            var kaydet = new Button { Text = "Randevuyu Kaydet", Width = 180, Height = 36 };
            kaydet.Click += (s, e) =>
            {
                try
                {
                    if (cmbSahip.SelectedItem is not Secenek<Owner> sahip) { Uyari("Lütfen hayvan sahibini seçin."); return; }
                    if (cmbHayvan.SelectedItem is not Secenek<Animal> hayvan)
                    {
                        Uyari(cmbHayvan.Items.Count == 0
                            ? "Seçili hayvan sahibinin kayıtlı bir hayvanı yok."
                            : "Lütfen bir hayvan seçin.");
                        return;
                    }

                    var tarihSaat = dtTarih.Value.Date.Add(new TimeSpan(dtSaat.Value.Hour, dtSaat.Value.Minute, 0));
                    if (tarihSaat < DateTime.Now) { Uyari("Geçmiş bir tarihe randevu verilemez."); return; }

                    randevuDb.Add(new Randevu { Hayvan = hayvan.Deger, Sahip = sahip.Deger, TarihSaat = tarihSaat });
                    Bilgi("Randevu oluşturuldu.");
                    RandevulariListele();
                }
                catch (InvalidOperationException ex) { Uyari(ex.Message); }   // tarih/saat çakışması
                catch (ArgumentException ex) { Uyari(ex.Message); }
                catch (Exception ex) { Hata(ex); }
            };

            var alanlar = AlanTablosu();
            AlanSatiri(alanlar, "Hayvan sahibi", cmbSahip);
            AlanSatiri(alanlar, "Hayvan", cmbHayvan);
            AlanSatiri(alanlar, "Randevu tarihi ve saati", tarihPaneli);
            AlanSatiri(alanlar, "", kaydet, 50);

            sayfa.Controls.Add(alanlar, 0, 1);
            contentPanel.Controls.Add(sayfa);
        }

        // ---------------- RANDEVU LİSTESİ (sekreter: silebilir, veteriner: sadece görür) ----------------

        private void RandevulariListele()
        {
            contentPanel.Controls.Clear();
            gridHost = null!;

            bool silebilir = aktifRol == "Sekreter";
            var sayfa = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = silebilir ? 3 : 2 };
            sayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            sayfa.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            if (silebilir) sayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            sayfa.Controls.Add(BaslikEtiketi("Randevu Listesi"), 0, 0);

            var grid = YeniGrid();
            grid.Columns.Add(Kolon("Randevu No", 100));
            grid.Columns.Add(Kolon("Tarih ve saat", 150));
            grid.Columns.Add(Kolon("Hayvan"));
            grid.Columns.Add(Kolon("Tür", 130));
            grid.Columns.Add(Kolon("Hayvan sahibi", 180));
            grid.Columns.Add(Kolon("Telefon", 120));
            sayfa.Controls.Add(grid, 0, 1);

            void Yukle()
            {
                grid.Rows.Clear();
                foreach (var r in randevuDb.FindAll())
                    grid.Rows.Add(r.Id, r.TarihSaat.ToString("dd.MM.yyyy HH:mm"), r.Hayvan.Name,
                        TurkceTurAdi(r.Hayvan.GetType()), r.Sahip.FullName, r.Sahip.Phone);
            }

            if (silebilir)
            {
                var sil = new Button { Text = "Seçili Randevuyu Sil (İptal Et)", Dock = DockStyle.Left, Width = 250 };
                sil.Click += (s, e) =>
                {
                    if (grid.CurrentRow == null ||
                        !int.TryParse(Convert.ToString(grid.CurrentRow.Cells[0].Value), out var randevuId))
                    {
                        Bilgi("Silmek için listeden bir randevu seçin.");
                        return;
                    }

                    var cevap = MessageBox.Show("Seçili randevu silinsin mi?", "Silme Onayı",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (cevap != DialogResult.Yes) return;

                    try
                    {
                        randevuDb.Remove(randevuId);
                        Yukle();
                    }
                    catch (Exception ex) { Hata(ex); }
                };
                var altPanel = new Panel { Dock = DockStyle.Fill };
                altPanel.Controls.Add(sil);
                sayfa.Controls.Add(altPanel, 0, 2);
            }

            contentPanel.Controls.Add(sayfa);
            try { Yukle(); } catch (Exception ex) { Hata(ex); }
        }

        // ---------------- HASTALIK TANISI (veteriner) ----------------

        private void TaniFormunuGoster()
        {
            var sahipListesi = sahipDb.FindAll();
            if (sahipListesi.Count == 0)
            {
                Uyari("Tanı koymak için önce bir hayvan sahibi ve hayvanı kayıtlı olmalı.");
                return;
            }

            contentPanel.Controls.Clear();
            gridHost = null!;

            var sayfa = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5 };
            sayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            sayfa.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            sayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            sayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            sayfa.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            sayfa.Controls.Add(BaslikEtiketi("Hastalık Tanısı Koy"), 0, 0);

            var cmbSahip = SahipComboOlustur(sahipListesi);
            var cmbHayvan = YeniHayvanCombosu();

            var dtTarih = new DateTimePicker
            {
                Width = 160,
                Format = DateTimePickerFormat.Short,
                MaxDate = DateTime.Today,
                Value = DateTime.Today
            };
            var dtSaat = new DateTimePicker
            {
                Width = 100,
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true,
                Value = DateTime.Now
            };
            var tarihPaneli = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            tarihPaneli.Controls.Add(dtTarih);
            tarihPaneli.Controls.Add(dtSaat);

            var txtHastalik = new TextBox { Dock = DockStyle.Fill };
            var txtTedavi = new TextBox { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical };

            var alanlar = AlanTablosu();
            AlanSatiri(alanlar, "Hayvan sahibi", cmbSahip);
            AlanSatiri(alanlar, "Hayvan", cmbHayvan);
            AlanSatiri(alanlar, "Muayene tarihi ve saati", tarihPaneli);
            AlanSatiri(alanlar, "Hastalık tanısı", txtHastalik);
            AlanSatiri(alanlar, "Tedavi", txtTedavi, 80);
            sayfa.Controls.Add(alanlar, 0, 1);

            var kaydet = new Button { Text = "Tanıyı Kaydet", Dock = DockStyle.Left, Width = 180 };
            var kaydetPaneli = new Panel { Dock = DockStyle.Fill };
            kaydetPaneli.Controls.Add(kaydet);
            sayfa.Controls.Add(kaydetPaneli, 0, 2);

            sayfa.Controls.Add(new Label
            {
                Text = "Seçili hayvanın muayene geçmişi",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.BottomLeft
            }, 0, 3);

            var grid = YeniGrid();
            grid.Columns.Add(Kolon("Tarih ve saat", 150));
            grid.Columns.Add(Kolon("Hastalık tanısı"));
            grid.Columns.Add(Kolon("Tedavi"));
            sayfa.Controls.Add(grid, 0, 4);

            void GecmisiYukle()
            {
                grid.Rows.Clear();
                if (cmbHayvan.SelectedItem is not Secenek<Animal> hayvan) return;
                foreach (var m in muayeneDb.HayvanaGore(hayvan.Deger.PatientId))
                    grid.Rows.Add(m.TarihSaat.ToString("dd.MM.yyyy HH:mm"), m.Hastalik, m.Treatment);
            }

            cmbHayvan.SelectedIndexChanged += (s, e) => GecmisiYukle();
            cmbSahip.SelectedIndexChanged += (s, e) => HayvanlariSahibeGoreDoldur(cmbHayvan, cmbSahip);

            kaydet.Click += (s, e) =>
            {
                try
                {
                    if (cmbSahip.SelectedItem is not Secenek<Owner> sahip) { Uyari("Lütfen hayvan sahibini seçin."); return; }
                    if (cmbHayvan.SelectedItem is not Secenek<Animal> hayvan)
                    {
                        Uyari(cmbHayvan.Items.Count == 0
                            ? "Seçili hayvan sahibinin kayıtlı bir hayvanı yok."
                            : "Lütfen bir hayvan seçin.");
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(txtHastalik.Text)) { Uyari("Hastalık tanısı boş bırakılamaz."); return; }

                    var tarihSaat = dtTarih.Value.Date.Add(new TimeSpan(dtSaat.Value.Hour, dtSaat.Value.Minute, 0));
                    if (tarihSaat > DateTime.Now) { Uyari("Muayene tarihi gelecekte olamaz."); return; }

                    muayeneDb.Add(new Muayene
                    {
                        Hayvan = hayvan.Deger,
                        Sahip = sahip.Deger,
                        TarihSaat = tarihSaat,
                        Hastalik = txtHastalik.Text.Trim(),
                        Treatment = txtTedavi.Text.Trim()
                    });

                    Bilgi("Tanı kaydedildi.");
                    txtHastalik.Clear();
                    txtTedavi.Clear();
                    GecmisiYukle();
                }
                catch (ArgumentException ex) { Uyari(ex.Message); }
                catch (Exception ex) { Hata(ex); }
            };

            contentPanel.Controls.Add(sayfa);
            HayvanlariSahibeGoreDoldur(cmbHayvan, cmbSahip);
            GecmisiYukle();
        }

        // ---------------- YARDIMCILAR ----------------

        private static ComboBox YeniHayvanCombosu() =>
            new() { Dock = DockStyle.Left, Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };

        // Seçili sahibin hayvanlarını hayvan kutusuna doldurur
        private void HayvanlariSahibeGoreDoldur(ComboBox cmbHayvan, ComboBox cmbSahip)
        {
            cmbHayvan.Items.Clear();
            if (cmbSahip.SelectedItem is not Secenek<Owner> sahip) return;

            cmbHayvan.Items.AddRange(hayvanlar.SahibinHayvanlari(sahip.Deger.OwnerId)
                .Select(h => new Secenek<Animal>(h, $"#{h.PatientId}  {h.Name} ({TurkceTurAdi(h.GetType())})"))
                .ToArray());
            if (cmbHayvan.Items.Count > 0) cmbHayvan.SelectedIndex = 0;
        }

        private static ComboBox SahipComboOlustur(List<Owner> liste)
        {
            var combo = new ComboBox { Dock = DockStyle.Left, Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
            combo.Items.AddRange(liste
                .Select(s => new Secenek<Owner>(s, $"{s.FullName}  ({s.Phone})"))
                .ToArray());
            combo.SelectedIndex = 0;
            return combo;
        }

        private static Label BaslikEtiketi(string metin) => new()
        {
            Text = metin,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.FromArgb(35, 48, 65),
            TextAlign = ContentAlignment.MiddleLeft
        };

        private static TableLayoutPanel AlanTablosu()
        {
            var tablo = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 2,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(0, 8, 0, 0)
            };
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            return tablo;
        }

        private static void AlanSatiri(TableLayoutPanel tablo, string etiket, Control kontrol, int yukseklik = 42)
        {
            int satir = tablo.RowCount;
            tablo.RowCount = satir + 1;
            tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));
            tablo.Controls.Add(new Label { Text = etiket, AutoSize = true, Anchor = AnchorStyles.Left }, 0, satir);
            tablo.Controls.Add(kontrol, 1, satir);
        }

        private static DataGridView YeniGrid() => new()
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            BackgroundColor = Color.White,
            RowHeadersVisible = false,
            AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        };

        private static DataGridViewTextBoxColumn Kolon(string baslik, int genislik = 0)
        {
            var kolon = new DataGridViewTextBoxColumn { HeaderText = baslik };
            if (genislik > 0) kolon.Width = genislik;
            else kolon.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            return kolon;
        }

        private static void Bilgi(string mesaj) =>
            MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private static void Uyari(string mesaj) =>
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private static void Hata(Exception ex) =>
            MessageBox.Show("Beklenmeyen bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

        private sealed class Secenek<T>
        {
            public Secenek(T deger, string metin)
            {
                Deger = deger;
                Metin = metin;
            }

            public T Deger { get; }
            public string Metin { get; }

            public override string ToString() => Metin;
        }
    }
}
