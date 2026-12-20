using System.Drawing;
using System.Globalization;
using System.Reflection;
using VetClinic.Animals;
using VetClinic.Repositories;
using VetClinic.ML;

namespace VetClinic
{
    public partial class Form1 : Form
    {
        private TabControl tabs;
        private TextBox txtVetAd, txtVetSifre;
        private TextBox txtSekAd, txtSekSifre;
        private Button btnVet, btnSek;
        private readonly Repository<Animal> hayvanlar = new(h => h.PatientId);
        private Panel menuPanel = null!;
        private Panel contentPanel = null!;
        private Panel gridHost = null!;
        private DataGridView hayvanGrid = null!;
        private ComboBox cmbTur = null!;
        private ComboBox cmbGrup = null!;
        private TableLayoutPanel dinamikAlanlar = null!;
        private Type seciliHayvanTuru = null!;
        private readonly Dictionary<PropertyInfo, Control> alanKontrolleri = new();
        private TextBox txtArama = null!;
        private int seciliHastaId;

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            Text = "VetClinic - Giriş";
            ClientSize = new Size(360, 290);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F)
            };

            tabs.TabPages.Add(SayfaOlustur("Veteriner Girişi", out txtVetAd, out txtVetSifre, out btnVet));
            tabs.TabPages.Add(SayfaOlustur("Sekreter Girişi", out txtSekAd, out txtSekSifre, out btnSek));

            btnVet.Click += (s, e) => GirisYap("Veteriner", txtVetAd.Text, txtVetSifre.Text);
            btnSek.Click += (s, e) => GirisYap("Sekreter", txtSekAd.Text, txtSekSifre.Text);

            AcceptButton = btnVet;
            tabs.SelectedIndexChanged += (s, e) =>
                AcceptButton = tabs.SelectedIndex == 0 ? btnVet : btnSek;

            Controls.Add(tabs);
        }

        private TabPage SayfaOlustur(string baslik, out TextBox txtAd, out TextBox txtSifre, out Button btnGiris)
        {
            var sayfa = new TabPage(baslik) { BackColor = Color.White };

            var lblAd = new Label { Text = "Kullanıcı adı", Location = new Point(30, 25), AutoSize = true };
            txtAd = new TextBox { Location = new Point(30, 50), Width = 290 };

            var lblSifre = new Label { Text = "Şifre", Location = new Point(30, 95), AutoSize = true };
            txtSifre = new TextBox { Location = new Point(30, 120), Width = 290, UseSystemPasswordChar = true };

            btnGiris = new Button
            {
                Text = "Giriş",
                Location = new Point(30, 175),
                Size = new Size(290, 38)
            };

            sayfa.Controls.AddRange(new Control[] { lblAd, txtAd, lblSifre, txtSifre, btnGiris });
            return sayfa;
        }

        private void GirisYap(string rol, string ad, string sifre)
        {
            if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AnaPencereyiAc(rol, ad);
        }

        private void AnaPencereyiAc(string rol, string ad)
        {
            Controls.Clear();
            Text = $"VetClinic - {rol} paneli";
            ClientSize = new Size(1100, 680);
            MinimumSize = new Size(900, 560);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            AcceptButton = null;

            var anaPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(245, 247, 250) };
            menuPanel = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = Color.FromArgb(35, 48, 65) };
            contentPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(25), BackColor = Color.White };

            var baslik = new Label
            {
                Text = "VETCLINIC\n\n" + ad,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 105,
                Padding = new Padding(18, 18, 0, 0)
            };
            menuPanel.Controls.Add(baslik);

            var menuyuAc = new Button { Text = "☰  HAYVAN İŞLEMLERİ", Dock = DockStyle.Top, Height = 48, FlatStyle = FlatStyle.Flat };
            menuyuAc.FlatAppearance.BorderSize = 0;
            menuyuAc.ForeColor = Color.White;
            menuyuAc.BackColor = Color.FromArgb(48, 64, 84);
            menuPanel.Controls.Add(menuyuAc);

            var secenekler = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 245, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(12, 8, 8, 0) };
            menuPanel.Controls.Add(secenekler);
            secenekler.Visible = true;

            secenekler.Controls.Add(MenuButonu("＋  Hayvan Ekle", (s, e) => HayvanFormunuGoster(false)));
            secenekler.Controls.Add(MenuButonu("✎  Hayvan Güncelle", (s, e) => HayvanFormunuGoster(true)));
            secenekler.Controls.Add(MenuButonu("−  Hayvan Sil", (s, e) => HayvanSil()));
            secenekler.Controls.Add(MenuButonu("☷  Hayvanları Listele", (s, e) => HayvanlariListele()));
            secenekler.Controls.Add(MenuButonu("⌕  Hayvan Ara", (s, e) => HayvanArama()));
            secenekler.Controls.Add(MenuButonu("✚  Hastalık Tahmini (AI)", (s, e) => HastalikTahmininiGoster()));
            menuyuAc.Click += (s, e) => secenekler.Visible = !secenekler.Visible;

            anaPanel.Controls.Add(contentPanel);
            anaPanel.Controls.Add(menuPanel);
            Controls.Add(anaPanel);
            HayvanlariListele();
        }

        private void HastalikTahmininiGoster()
        {
            using var form = new DiseasePredictionForm(hayvanlar.FindAll());
            form.ShowDialog(this);
        }

        private Button MenuButonu(string metin, EventHandler tiklama)
        {
            var buton = new Button { Text = metin, Width = 190, Height = 40, FlatStyle = FlatStyle.Flat, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.White, BackColor = Color.FromArgb(35, 48, 65) };
            buton.FlatAppearance.BorderSize = 0;
            buton.Click += tiklama;
            return buton;
        }

        private void HayvanFormunuGoster(bool guncelleme)
        {
            contentPanel.Controls.Clear();
            var turler = HayvanTurleriniBul();
            var formSayfasi = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 7,
                AutoScroll = true,
                Padding = new Padding(0, 0, 0, 5)
            };
            formSayfasi.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            formSayfasi.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            formSayfasi.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            formSayfasi.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            formSayfasi.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            formSayfasi.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formSayfasi.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));

            formSayfasi.Controls.Add(new Label
            {
                Text = guncelleme ? "Hayvan Güncelle" : "Yeni Hayvan Ekle",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 48, 65),
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            cmbGrup = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTur = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = nameof(TurSecenegi.Ad) };
            cmbGrup.Items.AddRange(turler.Keys.Select(GrupGosterimAdi).ToArray());
            cmbGrup.SelectedIndexChanged += (s, e) => GrupDegisti(turler);
            cmbTur.SelectedIndexChanged += (s, e) => TurDegisti(null);

            formSayfasi.Controls.Add(new Label { Text = "Tür grubu", Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 0, 1);
            formSayfasi.Controls.Add(cmbGrup, 0, 2);
            formSayfasi.Controls.Add(new Label { Text = "Hayvan türü", Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 0, 3);
            formSayfasi.Controls.Add(cmbTur, 0, 4);
            dinamikAlanlar = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 2,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(0, 8, 0, 0)
            };
            dinamikAlanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
            dinamikAlanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            formSayfasi.Controls.Add(dinamikAlanlar, 0, 5);

            var kaydet = new Button { Text = guncelleme ? "Değişiklikleri Kaydet" : "Hayvanı Kaydet", Dock = DockStyle.Fill };
            kaydet.Click += (s, e) => HayvanKaydet(guncelleme);
            formSayfasi.Controls.Add(kaydet, 0, 6);
            contentPanel.Controls.Add(formSayfasi);

            cmbGrup.SelectedIndex = 0;

            if (guncelleme)
            {
                var mevcut = SeciliHayvanSatiri();
                if (mevcut == null)
                {
                    MessageBox.Show("Güncellemek için listeden bir hayvan seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                seciliHastaId = mevcut.PatientId;
                var mevcutHayvan = hayvanlar.FindById(seciliHastaId);
                if (mevcutHayvan != null)
                {
                    cmbGrup.SelectedItem = GrupGosterimAdi(GrupAdi(mevcutHayvan.GetType()));
                    cmbTur.SelectedItem = cmbTur.Items.OfType<TurSecenegi>().FirstOrDefault(t => t.Tur == mevcutHayvan.GetType());
                    TurDegisti(mevcutHayvan);
                }
            }
        }

        private static Dictionary<string, List<Type>> HayvanTurleriniBul()
        {
            return typeof(Animal).Assembly.GetTypes()
                .Where(t => typeof(Animal).IsAssignableFrom(t) && !t.IsAbstract && t.GetConstructor(Type.EmptyTypes) != null)
                .GroupBy(GrupAdi)
                .ToDictionary(g => g.Key, g => g.OrderBy(t => t.Name).ToList());
        }

        private static string GrupAdi(Type tur)
        {
            var parcalar = tur.Namespace?.Split('.') ?? Array.Empty<string>();
            var animalsIndex = Array.IndexOf(parcalar, "Animals");
            return animalsIndex >= 0 && animalsIndex + 1 < parcalar.Length ? parcalar[animalsIndex + 1] : "Diğer";
        }

        private static string GrupGosterimAdi(string grup) => grup switch
        {
            "Birds" => "Kuşlar",
            "Fish" => "Balıklar",
            "Mammals" => "Memeliler",
            "Amphibians" => "Amfibiler",
            "Reptiles" => "Sürüngenler",
            "Insects" => "Böcekler",
            _ => "Diğer"
        };

        private void GrupDegisti(Dictionary<string, List<Type>> turler)
        {
            cmbTur.Items.Clear();
            var grup = cmbGrup.SelectedIndex >= 0 && cmbGrup.SelectedIndex < turler.Count
                ? turler.ElementAt(cmbGrup.SelectedIndex).Key
                : null;
            if (grup != null && turler.TryGetValue(grup, out var grupTurleri))
            {
                cmbTur.Items.AddRange(grupTurleri.Select(t => new TurSecenegi(t, TurkceTurAdi(t))).ToArray());
                if (cmbTur.Items.Count > 0) cmbTur.SelectedIndex = 0;
            }
        }

        private void TurDegisti(Animal? mevcut)
        {
            if (cmbTur.SelectedItem is TurSecenegi secenek)
                DinamikAlanlariOlustur(secenek.Tur, mevcut);
        }

        private void DinamikAlanlariOlustur(Type tur, Animal? mevcut)
        {
            seciliHayvanTuru = tur;
            alanKontrolleri.Clear();
            dinamikAlanlar.Controls.Clear();
            dinamikAlanlar.RowStyles.Clear();
            dinamikAlanlar.RowCount = 0;

            var propertyler = tur.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.CanWrite && p.Name != nameof(Animal.PatientId) &&
                            p.Name != nameof(Animal.Microchip) && p.Name != nameof(Animal.Diseases) &&
                            BasitPropertyMi(p.PropertyType))
                .OrderBy(p => p.DeclaringType == typeof(Animal) ? 0 : 1)
                .ThenBy(p => p.Name)
                .ToList();

            foreach (var property in propertyler)
            {
                var kontrol = KontrolOlustur(property);
                alanKontrolleri[property] = kontrol;
                dinamikAlanlar.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
                var row = dinamikAlanlar.RowCount;
                dinamikAlanlar.RowCount = row + 1;
                dinamikAlanlar.Controls.Add(new Label { Text = Etiket(property.Name), AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
                dinamikAlanlar.Controls.Add(kontrol, 1, row);
            }

            if (mevcut != null)
                AlanDegerleriniYukle(mevcut);
        }

        private static bool BasitPropertyMi(Type type)
        {
            var temel = Nullable.GetUnderlyingType(type) ?? type;
            return temel == typeof(string) || temel == typeof(int) || temel == typeof(double) ||
                   temel == typeof(decimal) || temel == typeof(float) || temel == typeof(bool) ||
                   temel == typeof(DateTime);
        }

        private static Control KontrolOlustur(PropertyInfo property)
        {
            var type = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
            if (property.Name == nameof(Animal.Gender))
            {
                var cinsiyet = new ComboBox { Dock = DockStyle.Left, Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
                cinsiyet.Items.AddRange(new object[] { "Erkek", "Dişi" });
                cinsiyet.SelectedIndex = 0;
                return cinsiyet;
            }
            if (type == typeof(bool))
                return new CheckBox { Text = "Evet", AutoSize = true };
            if (type == typeof(DateTime))
                return new DateTimePicker { Dock = DockStyle.Left, Width = 180, MinDate = new DateTime(1900, 1, 1), Value = DateTime.Today };
            if (type == typeof(int) || type == typeof(double) || type == typeof(decimal) || type == typeof(float))
                return new NumericUpDown { Dock = DockStyle.Left, Width = 180, Maximum = 1000000, DecimalPlaces = type == typeof(int) ? 0 : 2, Increment = type == typeof(int) ? 1 : 0.1M };
            return new TextBox { Dock = DockStyle.Fill };
        }

        private void AlanDegerleriniYukle(Animal hayvan)
        {
            foreach (var (property, control) in alanKontrolleri)
            {
                var value = property.GetValue(hayvan);
                if (value == null) continue;
                if (control is TextBox textBox) textBox.Text = Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty;
                else if (control is ComboBox comboBox) comboBox.SelectedItem = Convert.ToString(value, CultureInfo.CurrentCulture);
                else if (control is CheckBox checkBox) checkBox.Checked = (bool)value;
                else if (control is NumericUpDown numeric) numeric.Value = Math.Clamp(Convert.ToDecimal(value, CultureInfo.CurrentCulture), numeric.Minimum, numeric.Maximum);
                else if (control is DateTimePicker dateTime) dateTime.Value = (DateTime)value < dateTime.MinDate ? dateTime.MinDate : (DateTime)value;
            }
        }

        private static string Etiket(string propertyName)
        {
            return propertyName switch
            {
                nameof(Animal.Name) => "Hayvan adı",
                nameof(Animal.AgeMonths) => "Yaş (ay)",
                nameof(Animal.WeightKg) => "Kilo (kg)",
                nameof(Animal.Gender) => "Cinsiyet",
                nameof(Animal.LastCheckupDate) => "Son muayene tarihi",
                "WingspanCm" => "Kanat açıklığı (cm)",
                "BeakCondition" => "Gaga durumu",
                "IsPoisonous" => "Zehirli mi",
                "ChytridTested" => "Chytrid testi yapıldı mı",
                "IsAquatic" => "Sucul mu",
                "WaterTempCelsius" => "Su sıcaklığı (°C)",
                "LegBandId" => "Ayak halkası numarası",
                "AirSacMiteTreated" => "Hava kesesi akarı tedavisi",
                "FlockId" => "Sürü numarası",
                "EggLayingActive" => "Yumurtlama aktif mi",
                "ShellCondition" => "Kabuk durumu",
                "SpeciesName" => "Tür adı",
                "WaterSalinity" => "Su tuzluluğu",
                "TankVolumeLiters" => "Akvaryum hacmi (litre)",
                "PhLevel" => "pH seviyesi",
                "IsIndoor" => "Ev içinde mi",
                "FelvFivStatus" => "FeLV/FIV durumu",
                "EarTagId" => "Kulak küpesi numarası",
                "BrucellosisTested" => "Brusella testi yapıldı mı",
                "UvbRequired" => "UVB gerekli mi",
                "BaskingTempCelsius" => "Güneşlenme sıcaklığı (°C)",
                "LastShedDate" => "Son deri değiştirme tarihi",
                "BeakTrimDate" => "Son gaga kesim tarihi",
                "PsittacosisTested" => "Psittakoz testi yapıldı mı",
                "IsVenomous" => "Zehirli mi",
                "LastFeedingDate" => "Son beslenme tarihi",
                "IsWingClipped" => "Kanatları kesildi mi",
                "CalciumSupplemented" => "Kalsiyum takviyesi alıyor mu",
                _ => string.Concat(propertyName.Select((character, index) => index > 0 && char.IsUpper(character) ? " " + character : character.ToString()))
            };
        }

        private static string TurkceTurAdi(Type tur) => tur.Name switch
        {
            "Canary" => "Kanarya",
            "Chicken" => "Tavuk",
            "Duck" => "Ördek",
            "Goose" => "Kaz",
            "Parrot" => "Papağan",
            "Peacock" => "Tavus kuşu",
            "Pigeon" => "Güvercin",
            "Budgerigar" => "Muhabbet kuşu",
            "AquariumFish" => "Akvaryum balığı",
            "Camel" => "Deve",
            "Cat" => "Kedi",
            "Cattle" => "Sığır",
            "Dog" => "Köpek",
            "Donkey" => "Eşek",
            "Ferret" => "Gelincik",
            "Goat" => "Keçi",
            "GuineaPig" => "Gine domuzu",
            "Hamster" => "Hamster",
            "Horse" => "At",
            "Mule" => "Katır",
            "Pig" => "Domuz",
            "Rabbit" => "Tavşan",
            "Reindeer" => "Ren geyiği",
            "Sheep" => "Koyun",
            "Frog" => "Kurbağa",
            "RedEaredSlider" => "Kırmızı kulaklı su kaplumbağası",
            "Salamander" => "Semender",
            "Chameleon" => "Bukalemun",
            "Iguana" => "İguana",
            "Lizard" => "Kertenkele",
            "Snake" => "Yılan",
            "Turtle" => "Kaplumbağa",
            "Ant" => "Karınca",
            "Centipede" => "Kırkayak",
            "Cricket" => "Cırcır böceği",
            "HoneyBee" => "Bal arısı",
            "Scorpion" => "Akrep",
            "Silkworm" => "İpekböceği",
            "Tarantula" => "Tarantula",
            _ => Etiket(tur.Name)
        };

        private void IcerigiTemizle(string baslik)
        {
            contentPanel.Controls.Clear();
            gridHost = null!;
            contentPanel.Controls.Add(new Label { Text = baslik, Dock = DockStyle.Top, Height = 48, Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.FromArgb(35, 48, 65) });
        }

        private void HayvanlariListele(IEnumerable<Animal>? kayitlar = null, bool icerigiTemizle = true)
        {
            if (icerigiTemizle)
            {
                contentPanel.Controls.Clear();
                var listeSayfasi = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
                listeSayfasi.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
                listeSayfasi.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                listeSayfasi.Controls.Add(new Label
                {
                    Text = "Hayvan Listesi",
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI", 18, FontStyle.Bold),
                    ForeColor = Color.FromArgb(35, 48, 65),
                    TextAlign = ContentAlignment.MiddleLeft
                }, 0, 0);
                gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0) };
                listeSayfasi.Controls.Add(gridHost, 0, 1);
                contentPanel.Controls.Add(listeSayfasi);
            }
            else if (gridHost == null)
            {
                gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0) };
                contentPanel.Controls.Add(gridHost);
            }

            if (hayvanGrid == null || hayvanGrid.IsDisposed)
            {
                hayvanGrid = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    AutoGenerateColumns = false,
                    AllowUserToAddRows = false,
                    ReadOnly = true,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    MultiSelect = false,
                    BackgroundColor = Color.White,
                    AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                    RowHeadersVisible = false,
                    ScrollBars = ScrollBars.Both,
                    Margin = new Padding(0)
                };
                hayvanGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Hasta No", DataPropertyName = "PatientId", Width = 80 });
                hayvanGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ad", DataPropertyName = "Name", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
                hayvanGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tür", DataPropertyName = "Tur", Width = 110 });
                hayvanGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Yaş (ay)", DataPropertyName = "AgeMonths", Width = 85 });
                hayvanGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Kilo (kg)", DataPropertyName = "WeightKg", Width = 85 });
                hayvanGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cinsiyet", DataPropertyName = "Gender", Width = 100 });
            }
            HayvanGridVerisiniYukle(kayitlar ?? hayvanlar.FindAll());
        }

        private void HayvanArama()
        {
            contentPanel.Controls.Clear();
            gridHost = null!;

            var aramaSayfasi = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            aramaSayfasi.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            aramaSayfasi.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            aramaSayfasi.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            aramaSayfasi.Controls.Add(new Label
            {
                Text = "Hayvan Ara",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 48, 65),
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            var aramaPaneli = new Panel { Dock = DockStyle.Fill };
            txtArama = new TextBox { Dock = DockStyle.Left, Width = 280, PlaceholderText = "Hayvan adı yazın..." };
            var ara = new Button { Text = "Ara", Dock = DockStyle.Left, Width = 80 };
            ara.Click += (s, e) => HayvanAra(txtArama.Text);
            aramaPaneli.Controls.Add(ara);
            aramaPaneli.Controls.Add(txtArama);
            aramaSayfasi.Controls.Add(aramaPaneli, 0, 1);

            gridHost = new Panel { Dock = DockStyle.Fill };
            aramaSayfasi.Controls.Add(gridHost, 0, 2);
            contentPanel.Controls.Add(aramaSayfasi);
            HayvanlariListele(null, false);
        }

        private void HayvanGridVerisiniYukle(IEnumerable<Animal> kayitlar)
        {
            if (hayvanGrid.Parent != gridHost)
                gridHost.Controls.Add(hayvanGrid);

            hayvanGrid.DataSource = null;
            hayvanGrid.Rows.Clear();

            foreach (var satir in kayitlar.Select(HayvanSatiri.Olustur).OrderBy(s => s.PatientId))
            {
                hayvanGrid.Rows.Add(satir.PatientId, satir.Name, satir.Tur, satir.AgeMonths, satir.WeightKg, satir.Gender);
            }

            if (hayvanGrid.Rows.Count > 0)
            {
                hayvanGrid.Rows[0].Visible = true;
                hayvanGrid.ClearSelection();
                hayvanGrid.CurrentCell = hayvanGrid.Rows[0].Cells[0];
                hayvanGrid.FirstDisplayedScrollingRowIndex = 0;
                hayvanGrid.BeginInvoke(() =>
                {
                    if (hayvanGrid.Rows.Count > 0)
                    {
                        hayvanGrid.Rows[0].Visible = true;
                        hayvanGrid.FirstDisplayedScrollingRowIndex = 0;
                    }
                });
            }
        }

        private HayvanSatiri? SeciliHayvanSatiri()
        {
            var satir = hayvanGrid?.CurrentRow;
            if (satir == null || satir.IsNewRow || satir.Cells.Count == 0 || satir.Cells[0].Value == null)
                return null;

            if (!int.TryParse(Convert.ToString(satir.Cells[0].Value, CultureInfo.InvariantCulture), out var patientId))
                return null;

            var hayvan = hayvanlar.FindById(patientId);
            return hayvan == null ? null : HayvanSatiri.Olustur(hayvan);
        }

        private void HayvanAra(string ifade)
        {
            var sonuc = hayvanlar.FindAll().Where(h => h.Name.Contains(ifade, StringComparison.OrdinalIgnoreCase));
            HayvanlariListele(sonuc, false);
        }

        private void HayvanKaydet(bool guncelleme)
        {
            if (cmbTur.SelectedItem is not TurSecenegi || !alanKontrolleri.Keys.Any(p => p.Name == nameof(Animal.Name)))
            {
                MessageBox.Show("Hayvan türü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var adProperty = alanKontrolleri.Keys.First(p => p.Name == nameof(Animal.Name));
            if (string.IsNullOrWhiteSpace(Convert.ToString(KontroldenDegerOku(adProperty), CultureInfo.CurrentCulture)))
            {
                MessageBox.Show("Hayvan adı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (guncelleme)
            {
                var hayvan = hayvanlar.FindById(seciliHastaId);
                if (hayvan == null) return;
                if (hayvan.GetType() != seciliHayvanTuru)
                {
                    var yeniHayvan = (Animal)Activator.CreateInstance(seciliHayvanTuru)!;
                    yeniHayvan.PatientId = hayvan.PatientId;
                    AlanDegerleriniOku(yeniHayvan);
                    hayvanlar.Remove(hayvan.PatientId);
                    hayvanlar.Add(yeniHayvan);
                }
                else
                {
                    AlanDegerleriniOku(hayvan);
                }
                MessageBox.Show("Hayvan bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                var hayvan = (Animal)Activator.CreateInstance(seciliHayvanTuru)!;
                hayvan.PatientId = hayvanlar.FindAll().Select(h => h.PatientId).DefaultIfEmpty(0).Max() + 1;
                AlanDegerleriniOku(hayvan);
                hayvanlar.Add(hayvan);
                MessageBox.Show("Hayvan kaydı oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            HayvanlariListele();
        }

        private object? KontroldenDegerOku(PropertyInfo property)
        {
            var control = alanKontrolleri[property];
            if (control is TextBox textBox) return textBox.Text.Trim();
            if (control is ComboBox comboBox) return comboBox.Text;
            if (control is CheckBox checkBox) return checkBox.Checked;
            if (control is NumericUpDown numeric) return Convert.ChangeType(numeric.Value, Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType, CultureInfo.CurrentCulture);
            if (control is DateTimePicker dateTime) return dateTime.Value;
            return null;
        }

        private void AlanDegerleriniOku(Animal hayvan)
        {
            foreach (var property in alanKontrolleri.Keys)
            {
                var value = KontroldenDegerOku(property);
                if (value != null) property.SetValue(hayvan, value);
            }
        }

        private void HayvanSil()
        {
            var satir = SeciliHayvanSatiri();
            if (satir == null)
            {
                MessageBox.Show("Silmek için listeden bir hayvan seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var cevap = MessageBox.Show($"'{satir.Name}' adlı hayvan silinsin mi?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                hayvanlar.Remove(satir.PatientId);
                HayvanlariListele();
            }
        }

        private sealed class HayvanSatiri
        {
            public int PatientId { get; init; }
            public string Name { get; init; } = string.Empty;
            public string Tur { get; init; } = string.Empty;
            public int AgeMonths { get; init; }
            public double WeightKg { get; init; }
            public string Gender { get; init; } = string.Empty;

            public static HayvanSatiri Olustur(Animal hayvan) => new()
            {
                PatientId = hayvan.PatientId,
                Name = hayvan.Name,
                Tur = hayvan.GetType().Name,
                AgeMonths = hayvan.AgeMonths,
                WeightKg = hayvan.WeightKg,
                Gender = hayvan.Gender
            };
        }

        private sealed class TurSecenegi
        {
            public TurSecenegi(Type tur, string ad)
            {
                Tur = tur;
                Ad = ad;
            }

            public Type Tur { get; }
            public string Ad { get; }

            public override string ToString() => Ad;
        }
    }
}