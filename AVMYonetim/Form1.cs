using System;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;
using NpgsqlTypes;

namespace AVMYonetim
{
    public partial class Form1 : Form
    {
        private readonly DbHelper db = new DbHelper();

        // 1. Sekme (Otopark)
        private TextBox txtKayitNo, txtPlaka, txtOtoparkNo, txtCikisNo;
        private DataGridView dgvBolge, dgvKayit;

        // 2. Sekme (Personel ve Çalışan)
        private TextBox txtPersNo, txtPersTc, txtPersAd, txtPersSoyad, txtPersTel, txtPersGorev, txtPersMaas, txtPersEtkinlik;
        private TextBox txtCalNo, txtCalTc, txtCalAd, txtCalSoyad, txtCalTel, txtCalPozisyon, txtCalAlanNo, txtAraAlan;
        private DataGridView dgvPersonel, dgvCalisan;

        // 3. Sekme (Mağaza, Firma ve Sözleşme)
        private TextBox txtMagAlanNo, txtMagM2, txtMagKira, txtMagKategori, txtMagMarka, txtMagSaat;
        private ComboBox cmbMagDurum, cmbMagBlok;
        private TextBox txtFirmaNo, txtFirmaAd, txtFirmaIletisim, txtFirmaYetkili;
        private TextBox txtSozNo, txtSozTutar, txtSozAlanNo;
        private ComboBox cmbSozFirma;
        private DateTimePicker dtpSozBaslangic, dtpSozBitis;
        private DataGridView dgvMagaza, dgvSozlesme;

        // 4. Sekme (Katlar ve Etkinlikler)
        private TextBox txtEtkNo, txtEtkAd, txtEtkTuru;
        private DateTimePicker dtpEtkTarih;
        private ComboBox cmbEtkKat;
        private DataGridView dgvKatlar, dgvEtkinlik;

        public Form1()
        {
            InitializeComponent();
            ArayuzHazirla();
            VerileriYenile();
        }

        private void ArayuzHazirla()
        {
            Text = "AVM Yönetim Sistemi";
            Size = new Size(1240, 780);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);

            TabControl sekmeler = new TabControl { Dock = DockStyle.Fill };
            TabPage tabOtopark = new TabPage("Otopark İşlemleri") { BackColor = Color.FromArgb(240, 244, 248) };
            TabPage tabPersonel = new TabPage("Personel ve Çalışanlar") { BackColor = Color.FromArgb(238, 246, 252) };
            TabPage tabMagaza = new TabPage("Mağaza ve Sözleşmeler") { BackColor = Color.FromArgb(238, 249, 242) };
            TabPage tabKatEtkinlik = new TabPage("Katlar ve Etkinlikler") { BackColor = Color.FromArgb(246, 242, 252) };

            OtoparkSekmesiKur(tabOtopark);
            PersonelSekmesiKur(tabPersonel);
            MagazaSekmesiKur(tabMagaza);
            KatEtkinlikSekmesiKur(tabKatEtkinlik);

            sekmeler.TabPages.AddRange(new[] { tabOtopark, tabPersonel, tabMagaza, tabKatEtkinlik });
            Controls.Add(sekmeler);
        }

        // Ortak kontrol oluşturma yardımcıları
        private TextBox KutuEkle(Control parent, string etiket, int y, int maxLen = 100)
        {
            parent.Controls.Add(new Label { Text = etiket, Location = new Point(10, y + 3), AutoSize = true });
            var txt = new TextBox { Location = new Point(130, y), Width = 168, MaxLength = maxLen };
            parent.Controls.Add(txt);
            return txt;
        }

        private Button ButonEkle(Control parent, string yazi, int y, Color renk, EventHandler tiklama)
        {
            var btn = new Button
            {
                Text = yazi,
                Location = new Point(10, y),
                Size = new Size(288, 34),
                BackColor = renk,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += tiklama;
            parent.Controls.Add(btn);
            return btn;
        }

        private DataGridView TabloEkle(Control parent, string baslik, DockStyle dock, int yukseklik, Color baslikRenk)
        {
            var dgv = new DataGridView
            {
                Dock = dock,
                Height = yukseklik,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false
            };
            dgv.ColumnHeadersHeight = 32;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = baslikRenk;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);

            var lbl = new Label
            {
                Text = baslik,
                Dock = DockStyle.Top,
                Height = 28,
                Padding = new Padding(0, 6, 0, 0),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = baslikRenk
            };

            parent.Controls.Add(dgv);
            parent.Controls.Add(lbl);
            return dgv;
        }

        // -------------------- 1. SEKME: OTOPARK --------------------
        private void OtoparkSekmesiKur(TabPage sayfa)
        {
            Color tema = Color.FromArgb(44, 62, 80);
            Panel sol = new Panel { Dock = DockStyle.Left, Width = 335, Padding = new Padding(10) };
            Panel sag = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            GroupBox grpGiris = new GroupBox { Text = "Araç Giriş", Location = new Point(10, 10), Size = new Size(310, 190) };
            txtKayitNo = KutuEkle(grpGiris, "Kayıt No:", 28);
            txtPlaka = KutuEkle(grpGiris, "Araç Plaka:", 62, 15);
            txtOtoparkNo = KutuEkle(grpGiris, "Otopark No:", 96);
            ButonEkle(grpGiris, "Araç Girişi Yap", 136, Color.FromArgb(39, 174, 96), BtnGiris_Click);

            GroupBox grpCikis = new GroupBox { Text = "Araç Çıkış / Kayıt Sil", Location = new Point(10, 210), Size = new Size(310, 165) };
            txtCikisNo = KutuEkle(grpCikis, "Kayıt No:", 28);
            ButonEkle(grpCikis, "Çıkış Yap ve Ücret Hesapla", 68, Color.FromArgb(230, 126, 34), BtnCikis_Click);
            ButonEkle(grpCikis, "Seçili Kaydı Sil", 112, Color.FromArgb(192, 57, 43), BtnOtoparkSil_Click);

            ButonEkle(sol, "Tabloları Yenile", 390, tema, (s, e) => OtoparkYukle());
            sol.Controls.AddRange(new Control[] { grpGiris, grpCikis });

            dgvKayit = TabloEkle(sag, "Otopark Giriş - Çıkış Kayıtları", DockStyle.Fill, 0, tema);
            dgvBolge = TabloEkle(sag, "Otopark Bölgeleri ve Boş Yerler", DockStyle.Top, 200, tema);
            dgvKayit.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    txtCikisNo.Text = dgvKayit.Rows[e.RowIndex].Cells["KayitNo"].Value?.ToString();
            };

            sayfa.Controls.Add(sag);
            sayfa.Controls.Add(sol);
        }

        // -------------------- 2. SEKME: PERSONEL --------------------
        private void PersonelSekmesiKur(TabPage sayfa)
        {
            Color tema = Color.FromArgb(27, 79, 114);
            Panel sol = new Panel { Dock = DockStyle.Left, Width = 345, AutoScroll = true, Padding = new Padding(10) };
            Panel sag = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            GroupBox grpPers = new GroupBox { Text = "AVM Personeli Ekle", Location = new Point(10, 10), Size = new Size(310, 335) };
            txtPersNo = KutuEkle(grpPers, "Kişi No:", 26);
            txtPersTc = KutuEkle(grpPers, "T.C. No:", 58, 11);
            txtPersAd = KutuEkle(grpPers, "Ad:", 90);
            txtPersSoyad = KutuEkle(grpPers, "Soyad:", 122);
            txtPersTel = KutuEkle(grpPers, "Telefon:", 154);
            txtPersGorev = KutuEkle(grpPers, "Görevi:", 186);
            txtPersMaas = KutuEkle(grpPers, "Maaş (TL):", 218);
            txtPersEtkinlik = KutuEkle(grpPers, "Etkinlik No:", 250);
            ButonEkle(grpPers, "AVM Personeli Kaydet", 286, tema, BtnPersonelEkle_Click);

            GroupBox grpCal = new GroupBox { Text = "Mağaza Çalışanı Ekle", Location = new Point(10, 355), Size = new Size(310, 305) };
            txtCalNo = KutuEkle(grpCal, "Kişi No:", 26);
            txtCalTc = KutuEkle(grpCal, "T.C. No:", 58, 11);
            txtCalAd = KutuEkle(grpCal, "Ad:", 90);
            txtCalSoyad = KutuEkle(grpCal, "Soyad:", 122);
            txtCalTel = KutuEkle(grpCal, "Telefon:", 154);
            txtCalPozisyon = KutuEkle(grpCal, "Pozisyon:", 186);
            txtCalAlanNo = KutuEkle(grpCal, "Mağaza Alan No:", 218);
            ButonEkle(grpCal, "Mağaza Çalışanı Kaydet", 254, Color.FromArgb(40, 116, 166), BtnCalisanEkle_Click);
            sol.Controls.AddRange(new Control[] { grpPers, grpCal });

            Panel bar = new Panel { Dock = DockStyle.Top, Height = 42 };
            bar.Controls.Add(new Label { Text = "Mağaza Alan No:", Location = new Point(0, 12), AutoSize = true });
            txtAraAlan = new TextBox { Location = new Point(115, 9), Width = 80 };
            Button btnAra = new Button { Text = "Çalışan Ara", Location = new Point(205, 7), Size = new Size(110, 28), BackColor = tema, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnTum = new Button { Text = "Tümünü Göster", Location = new Point(325, 7), Size = new Size(120, 28), BackColor = Color.DimGray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnSil = new Button { Text = "Seçili Kişiyi Sil", Location = new Point(455, 7), Size = new Size(130, 28), BackColor = Color.FromArgb(192, 57, 43), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnAra.Click += BtnCalisanAra_Click;
            btnTum.Click += (s, e) => PersonelYukle();
            btnSil.Click += BtnKisiSil_Click;
            bar.Controls.AddRange(new Control[] { txtAraAlan, btnAra, btnTum, btnSil });

            dgvCalisan = TabloEkle(sag, "Mağaza Çalışanları", DockStyle.Fill, 0, tema);
            sag.Controls.Add(bar);
            dgvPersonel = TabloEkle(sag, "AVM Personelleri", DockStyle.Top, 210, tema);

            dgvPersonel.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvCalisan.ClearSelection();
            };
            dgvCalisan.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvPersonel.ClearSelection();
            };

            sayfa.Controls.Add(sag);
            sayfa.Controls.Add(sol);
        }

        // -------------------- 3. SEKME: MAĞAZA, FİRMA VE SÖZLEŞMELER --------------------
        private void MagazaSekmesiKur(TabPage sayfa)
        {
            Color tema = Color.FromArgb(20, 90, 50);
            Panel sol = new Panel { Dock = DockStyle.Left, Width = 345, AutoScroll = true, Padding = new Padding(10) };
            Panel sag = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            // 1. Grup: Mağaza Ekle / Güncelle / Sil
            GroupBox grpMag = new GroupBox { Text = "Mağaza Ekle / Güncelle / Sil", Location = new Point(10, 10), Size = new Size(310, 415) };
            txtMagAlanNo = KutuEkle(grpMag, "Alan No:", 26);
            txtMagM2 = KutuEkle(grpMag, "Metrekare:", 58);
            txtMagKira = KutuEkle(grpMag, "Kira Bedeli:", 90);

            grpMag.Controls.Add(new Label { Text = "Durum:", Location = new Point(10, 125), AutoSize = true });
            cmbMagDurum = new ComboBox { Location = new Point(130, 122), Width = 168, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbMagDurum.Items.AddRange(new object[] { "Bos", "Kiralandi" });
            cmbMagDurum.SelectedIndex = 0;
            grpMag.Controls.Add(cmbMagDurum);

            grpMag.Controls.Add(new Label { Text = "Blok Kodu:", Location = new Point(10, 157), AutoSize = true });
            cmbMagBlok = new ComboBox { Location = new Point(130, 154), Width = 168, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbMagBlok.Items.AddRange(new object[] { "A-Blok", "B-Blok" });
            cmbMagBlok.SelectedIndex = 0;
            grpMag.Controls.Add(cmbMagBlok);

            txtMagKategori = KutuEkle(grpMag, "Kategori:", 186);
            txtMagMarka = KutuEkle(grpMag, "Marka:", 218);
            txtMagSaat = KutuEkle(grpMag, "Çalışma Saati:", 250);

            ButonEkle(grpMag, "Yeni Mağaza Kaydet", 286, tema, BtnMagazaEkle_Click);
            ButonEkle(grpMag, "Seçili Mağazayı Güncelle", 328, Color.FromArgb(211, 84, 0), BtnMagazaGuncelle_Click);
            ButonEkle(grpMag, "Seçili Mağazayı Sil", 370, Color.FromArgb(192, 57, 43), BtnMagazaSil_Click);

            // 2. Grup: Yeni Firma Ekle
            GroupBox grpFirma = new GroupBox { Text = "Yeni Firma Ekle", Location = new Point(10, 435), Size = new Size(310, 204) };
            txtFirmaNo = KutuEkle(grpFirma, "Firma No:", 26);
            txtFirmaAd = KutuEkle(grpFirma, "Firma Adı:", 58, 80);
            txtFirmaIletisim = KutuEkle(grpFirma, "İletişim:", 90, 100);
            txtFirmaYetkili = KutuEkle(grpFirma, "Yetkili Kişi:", 122, 60);
            ButonEkle(grpFirma, "Yeni Firma Kaydet", 158, Color.FromArgb(22, 160, 133), BtnFirmaEkle_Click);

            // 3. Grup: Kira Sözleşmesi Ekle / Bağla / Sil
            GroupBox grpSoz = new GroupBox { Text = "Kira Sözleşmesi Ekle / Bağla / Sil", Location = new Point(10, 649), Size = new Size(310, 355) };
            txtSozNo = KutuEkle(grpSoz, "Sözleşme No:", 26);

            grpSoz.Controls.Add(new Label { Text = "Firma Seçin:", Location = new Point(10, 61), AutoSize = true });
            cmbSozFirma = new ComboBox { Location = new Point(130, 58), Width = 168, DropDownStyle = ComboBoxStyle.DropDownList };
            grpSoz.Controls.Add(cmbSozFirma);

            grpSoz.Controls.Add(new Label { Text = "Başlangıç Tarihi:", Location = new Point(10, 93), AutoSize = true });
            dtpSozBaslangic = new DateTimePicker { Location = new Point(130, 90), Width = 168, Format = DateTimePickerFormat.Short };
            grpSoz.Controls.Add(dtpSozBaslangic);

            grpSoz.Controls.Add(new Label { Text = "Bitiş Tarihi:", Location = new Point(10, 125), AutoSize = true });
            dtpSozBitis = new DateTimePicker { Location = new Point(130, 122), Width = 168, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddYears(1) };
            grpSoz.Controls.Add(dtpSozBitis);

            txtSozTutar = KutuEkle(grpSoz, "Kira Tutarı:", 154);
            txtSozAlanNo = KutuEkle(grpSoz, "Mağaza Alan No:", 186);

            ButonEkle(grpSoz, "Yeni Sözleşme Ekle", 222, Color.FromArgb(30, 132, 73), BtnSozlesmeEkle_Click);
            ButonEkle(grpSoz, "Sözleşmeyi Mağazaya Bağla", 264, Color.FromArgb(41, 128, 185), BtnSozlesmeBagla_Click);
            ButonEkle(grpSoz, "Seçili Sözleşmeyi Sil", 306, Color.FromArgb(192, 57, 43), BtnSozlesmeSil_Click);

            sol.Controls.AddRange(new Control[] { grpMag, grpFirma, grpSoz });

            dgvSozlesme = TabloEkle(sag, "Kira Sözleşmeleri Raporu", DockStyle.Fill, 0, tema);
            dgvMagaza = TabloEkle(sag, "Kayıtlı Mağazalar", DockStyle.Top, 230, tema);

            dgvMagaza.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    var row = dgvMagaza.Rows[e.RowIndex];
                    txtMagAlanNo.Text = row.Cells["AlanNo"].Value?.ToString();
                    txtMagM2.Text = row.Cells["MetreKare"].Value?.ToString();
                    txtMagKira.Text = row.Cells["KiraBedeli"].Value?.ToString();
                    cmbMagDurum.SelectedItem = row.Cells["Durum"].Value?.ToString();
                    cmbMagBlok.SelectedItem = row.Cells["BlokKod"].Value?.ToString();
                    txtMagKategori.Text = row.Cells["Kategori"].Value?.ToString();
                    txtMagMarka.Text = row.Cells["Marka"].Value?.ToString();
                    txtMagSaat.Text = row.Cells["CalismaSaat"].Value?.ToString();
                    txtSozAlanNo.Text = row.Cells["AlanNo"].Value?.ToString();
                }
            };

            dgvSozlesme.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    var row = dgvSozlesme.Rows[e.RowIndex];
                    txtSozNo.Text = row.Cells["SozlesmeNo"].Value?.ToString();
                    txtSozTutar.Text = row.Cells["KiraTutari"].Value?.ToString();
                    txtSozAlanNo.Text = row.Cells["AlanNo"].Value?.ToString();
                    if (DateTime.TryParse(row.Cells["BaslangicTarih"].Value?.ToString(), out DateTime bas))
                        dtpSozBaslangic.Value = bas;
                    if (DateTime.TryParse(row.Cells["BitisTarih"].Value?.ToString(), out DateTime bit))
                        dtpSozBitis.Value = bit;
                }
            };

            sayfa.Controls.Add(sag);
            sayfa.Controls.Add(sol);
        }

        // -------------------- 4. SEKME: KATLAR VE ETKİNLİKLER --------------------
        private void KatEtkinlikSekmesiKur(TabPage sayfa)
        {
            Color tema = Color.FromArgb(91, 44, 111);
            Panel sol = new Panel { Dock = DockStyle.Left, Width = 335, Padding = new Padding(10) };
            Panel sag = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            GroupBox grpEtk = new GroupBox { Text = "Etkinlik Ekle / Sil", Location = new Point(10, 10), Size = new Size(310, 285) };
            txtEtkNo = KutuEkle(grpEtk, "Etkinlik No:", 28);
            txtEtkAd = KutuEkle(grpEtk, "Etkinlik Adı:", 62, 80);
            txtEtkTuru = KutuEkle(grpEtk, "Etkinlik Türü:", 96, 40);

            grpEtk.Controls.Add(new Label { Text = "Tarih:", Location = new Point(10, 133), AutoSize = true });
            dtpEtkTarih = new DateTimePicker { Location = new Point(130, 130), Width = 168, Format = DateTimePickerFormat.Short };
            grpEtk.Controls.Add(dtpEtkTarih);

            grpEtk.Controls.Add(new Label { Text = "Kat Seçin:", Location = new Point(10, 167), AutoSize = true });
            cmbEtkKat = new ComboBox { Location = new Point(130, 164), Width = 168, DropDownStyle = ComboBoxStyle.DropDownList };
            grpEtk.Controls.Add(cmbEtkKat);

            ButonEkle(grpEtk, "Yeni Etkinlik Kaydet", 202, Color.FromArgb(39, 174, 96), BtnEtkinlikEkle_Click);
            ButonEkle(grpEtk, "Seçili Etkinliği Sil", 243, Color.FromArgb(192, 57, 43), BtnEtkinlikSil_Click);

            ButonEkle(sol, "Kat ve Etkinlikleri Yenile", 310, tema, (s, e) => KatEtkinlikYukle());
            sol.Controls.Add(grpEtk);

            dgvEtkinlik = TabloEkle(sag, "AVM Etkinlik Listesi", DockStyle.Fill, 0, tema);
            dgvKatlar = TabloEkle(sag, "Kat Bilgileri ve Katlardaki İçerikler (Otopark / Etkinlik)", DockStyle.Top, 220, tema);

            dgvEtkinlik.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    txtEtkNo.Text = dgvEtkinlik.Rows[e.RowIndex].Cells["EtkinlikNo"].Value?.ToString();
            };

            sayfa.Controls.Add(sag);
            sayfa.Controls.Add(sol);
        }

        // -------------------- VERİ YÜKLEME METOTLARI --------------------
        private void VerileriYenile()
        {
            OtoparkYukle();
            PersonelYukle();
            MagazaYukle();
            KatEtkinlikYukle();
        }

        private void OtoparkYukle()
        {
            dgvBolge.DataSource = db.VeriGetir("SELECT * FROM \"OtoparkBolgesi\" ORDER BY \"OtoparkNo\"");
            dgvKayit.DataSource = db.VeriGetir("SELECT * FROM \"OtoparkKayit\" ORDER BY \"KayitNo\" DESC");
        }

        private void PersonelYukle()
        {
            dgvPersonel.DataSource = db.VeriGetir(
                "SELECT k.\"KisiNo\", k.\"TCNO\", k.\"Ad\", k.\"Soyad\", k.\"TelNo\", p.\"Gorevi\", p.\"Maas\", p.\"EtkinlikNo\" " +
                "FROM \"Kisi\" k JOIN \"AVMPersoneli\" p ON k.\"KisiNo\" = p.\"KisiNo\" ORDER BY k.\"KisiNo\"");

            dgvCalisan.DataSource = db.VeriGetir(
                "SELECT k.\"KisiNo\", k.\"TCNO\", k.\"Ad\", k.\"Soyad\", k.\"TelNo\", mc.\"Pozisyonu\", mc.\"AlanNo\", m.\"Marka\" " +
                "FROM \"Kisi\" k JOIN \"MagazaCalisani\" mc ON k.\"KisiNo\" = mc.\"KisiNo\" " +
                "JOIN \"Magaza\" m ON mc.\"AlanNo\" = m.\"AlanNo\" ORDER BY k.\"KisiNo\"");
        }

        private void FirmalariYukle()
        {
            var dt = db.VeriGetir("SELECT \"FirmaNo\", \"FirmaNo\" || ' - ' || \"FirmaAd\" AS \"Gorunum\" FROM \"Firma\" ORDER BY \"FirmaNo\"");
            cmbSozFirma.DataSource = dt;
            cmbSozFirma.DisplayMember = "Gorunum";
            cmbSozFirma.ValueMember = "FirmaNo";
        }

        private void MagazaYukle()
        {
            dgvMagaza.DataSource = db.VeriGetir(
                "SELECT ka.\"AlanNo\", ka.\"MetreKare\", ka.\"KiraBedeli\", ka.\"Durum\", ka.\"BlokKod\", ka.\"SozlesmeNo\", m.\"Kategori\", m.\"Marka\", m.\"CalismaSaat\" " +
                "FROM \"KiralanabilirAlan\" ka JOIN \"Magaza\" m ON ka.\"AlanNo\" = m.\"AlanNo\" ORDER BY ka.\"AlanNo\"");

            dgvSozlesme.DataSource = db.VeriGetir("SELECT * FROM \"from_TumSozlesmeler\"()");
            FirmalariYukle();
        }

        private void KatEtkinlikYukle()
        {
            dgvKatlar.DataSource = db.VeriGetir(
                "SELECT k.\"KatNo\", k.\"KatAd\", k.\"AlanHacmi\", b.\"BlokAd\", " +
                "COALESCE(o.\"OtoparkAd\", '-') AS \"OtoparkBolgesi\", " +
                "COALESCE(e.\"EtkinlikAd\", '-') AS \"DuzenlenenEtkinlik\" " +
                "FROM \"Kat\" k " +
                "JOIN \"Blok\" b ON k.\"BlokKod\" = b.\"BlokKod\" " +
                "LEFT JOIN \"OtoparkBolgesi\" o ON k.\"KatNo\" = o.\"KatNo\" " +
                "LEFT JOIN \"Etkinlik\" e ON k.\"KatNo\" = e.\"KatNo\" " +
                "ORDER BY k.\"KatNo\", e.\"EtkinlikNo\"");

            dgvEtkinlik.DataSource = db.VeriGetir(
                "SELECT e.\"EtkinlikNo\", e.\"EtkinlikAd\", e.\"EtkinlikTuru\", e.\"Tarih\", e.\"KatNo\", k.\"KatAd\" " +
                "FROM \"Etkinlik\" e LEFT JOIN \"Kat\" k ON e.\"KatNo\" = k.\"KatNo\" " +
                "ORDER BY e.\"EtkinlikNo\"");

            var dtKat = db.VeriGetir("SELECT \"KatNo\", \"KatNo\" || ' - ' || \"KatAd\" AS \"Gorunum\" FROM \"Kat\" ORDER BY \"KatNo\"");
            cmbEtkKat.DataSource = dtKat;
            cmbEtkKat.DisplayMember = "Gorunum";
            cmbEtkKat.ValueMember = "KatNo";
        }

        // -------------------- BUTON OLAYLARI: OTOPARK --------------------
        private void BtnGiris_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtKayitNo.Text, out int kayitNo) || !int.TryParse(txtOtoparkNo.Text, out int otoNo) || string.IsNullOrWhiteSpace(txtPlaka.Text))
            {
                MessageBox.Show("Kayıt No, Plaka ve Otopark No alanlarını doğru girin.");
                return;
            }

            if (db.KomutCalistir("CALL \"call_OtoparkGiris\"(@p1, @p2, @p3)",
                new NpgsqlParameter("@p1", kayitNo),
                new NpgsqlParameter("@p2", txtPlaka.Text.Trim().ToUpper()),
                new NpgsqlParameter("@p3", otoNo)))
            {
                txtKayitNo.Clear(); txtPlaka.Clear();
                OtoparkYukle();
            }
        }

        private void BtnCikis_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCikisNo.Text, out int kayitNo))
            {
                MessageBox.Show("Geçerli bir Kayıt No girin veya tablodan seçin.");
                return;
            }

            if (db.KomutCalistir("CALL \"call_OtoparkCikis\"(@p1)", new NpgsqlParameter("@p1", kayitNo)))
            {
                txtCikisNo.Clear();
                OtoparkYukle();
            }
        }

        private void BtnOtoparkSil_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCikisNo.Text, out int kayitNo)) return;
            if (db.KomutCalistir("DELETE FROM \"OtoparkKayit\" WHERE \"KayitNo\" = @id", new NpgsqlParameter("@id", kayitNo)))
            {
                txtCikisNo.Clear();
                OtoparkYukle();
            }
        }

        // -------------------- BUTON OLAYLARI: PERSONEL --------------------
        private void BtnPersonelEkle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPersNo.Text, out int no) || !decimal.TryParse(txtPersMaas.Text, out decimal maas) || txtPersTc.Text.Trim().Length != 11)
            {
                MessageBox.Show("Kişi No, 11 haneli T.C. ve Maaş bilgilerini kontrol edin.");
                return;
            }

            var etkParam = new NpgsqlParameter("@p8", NpgsqlDbType.Integer);
            etkParam.Value = int.TryParse(txtPersEtkinlik.Text, out int etkNo) ? etkNo : DBNull.Value;

            if (db.KomutCalistir("CALL \"call_AVMPersoneliEkle\"(@p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8)",
                new NpgsqlParameter("@p1", no), new NpgsqlParameter("@p2", txtPersTc.Text.Trim()),
                new NpgsqlParameter("@p3", txtPersAd.Text.Trim()), new NpgsqlParameter("@p4", txtPersSoyad.Text.Trim()),
                new NpgsqlParameter("@p5", txtPersTel.Text.Trim()), new NpgsqlParameter("@p6", txtPersGorev.Text.Trim()),
                new NpgsqlParameter("@p7", maas), etkParam))
            {
                PersonelYukle();
            }
        }

        private void BtnCalisanEkle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCalNo.Text, out int no) || !int.TryParse(txtCalAlanNo.Text, out int alanNo) || txtCalTc.Text.Trim().Length != 11)
            {
                MessageBox.Show("Kişi No, 11 haneli T.C. ve Mağaza Alan No bilgilerini kontrol edin.");
                return;
            }

            if (db.KomutCalistir("CALL \"call_MagazaCalisaniEkle\"(@p1, @p2, @p3, @p4, @p5, @p6, @p7)",
                new NpgsqlParameter("@p1", no), new NpgsqlParameter("@p2", txtCalTc.Text.Trim()),
                new NpgsqlParameter("@p3", txtCalAd.Text.Trim()), new NpgsqlParameter("@p4", txtCalSoyad.Text.Trim()),
                new NpgsqlParameter("@p5", txtCalTel.Text.Trim()), new NpgsqlParameter("@p6", txtCalPozisyon.Text.Trim()),
                new NpgsqlParameter("@p7", alanNo)))
            {
                PersonelYukle();
            }
        }

        private void BtnCalisanAra_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtAraAlan.Text, out int alanNo)) return;
            dgvCalisan.DataSource = db.VeriGetir("SELECT * FROM \"from_MagazaCalisanlari\"(@p1)", new NpgsqlParameter("@p1", alanNo));
        }

        private void BtnKisiSil_Click(object sender, EventArgs e)
        {
            DataGridView aktif = dgvCalisan.SelectedRows.Count > 0 ? dgvCalisan : dgvPersonel;
            if (aktif.SelectedRows.Count == 0) return;

            int kisiNo = Convert.ToInt32(aktif.SelectedRows[0].Cells["KisiNo"].Value);
            if (db.KomutCalistir("DELETE FROM \"Kisi\" WHERE \"KisiNo\" = @id", new NpgsqlParameter("@id", kisiNo)))
                PersonelYukle();
        }

        // -------------------- BUTON OLAYLARI: MAĞAZA --------------------
        private void BtnMagazaEkle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMagAlanNo.Text, out int alanNo) || !float.TryParse(txtMagM2.Text, out float m2) || !decimal.TryParse(txtMagKira.Text, out decimal kira))
            {
                MessageBox.Show("Alan No, Metrekare ve Kira Bedeli sayısal olmalıdır.");
                return;
            }

            if (db.KomutCalistir("CALL \"call_MagazaEkle\"(@p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8)",
                new NpgsqlParameter("@p1", alanNo), new NpgsqlParameter("@p2", m2),
                new NpgsqlParameter("@p3", kira), new NpgsqlParameter("@p4", cmbMagDurum.SelectedItem.ToString()),
                new NpgsqlParameter("@p5", cmbMagBlok.SelectedItem.ToString()), new NpgsqlParameter("@p6", txtMagKategori.Text.Trim()),
                new NpgsqlParameter("@p7", txtMagMarka.Text.Trim()), new NpgsqlParameter("@p8", txtMagSaat.Text.Trim())))
            {
                MagazaYukle();
            }
        }

        private void BtnMagazaGuncelle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMagAlanNo.Text, out int alanNo) || !float.TryParse(txtMagM2.Text, out float m2) || !decimal.TryParse(txtMagKira.Text, out decimal kira))
            {
                MessageBox.Show("Güncellemek için tablodan bir mağaza seçin ve sayısal alanları kontrol edin.");
                return;
            }

            bool alanOk = db.KomutCalistir(
                "UPDATE \"KiralanabilirAlan\" SET \"MetreKare\" = @m2, \"KiraBedeli\" = @kira, \"Durum\" = @durum, \"BlokKod\" = @blok WHERE \"AlanNo\" = @id",
                new NpgsqlParameter("@m2", m2),
                new NpgsqlParameter("@kira", kira),
                new NpgsqlParameter("@durum", cmbMagDurum.SelectedItem.ToString()),
                new NpgsqlParameter("@blok", cmbMagBlok.SelectedItem.ToString()),
                new NpgsqlParameter("@id", alanNo));

            bool magazaOk = db.KomutCalistir(
                "UPDATE \"Magaza\" SET \"Kategori\" = @kat, \"Marka\" = @marka, \"CalismaSaat\" = @saat WHERE \"AlanNo\" = @id",
                new NpgsqlParameter("@kat", txtMagKategori.Text.Trim()),
                new NpgsqlParameter("@marka", txtMagMarka.Text.Trim()),
                new NpgsqlParameter("@saat", txtMagSaat.Text.Trim()),
                new NpgsqlParameter("@id", alanNo));

            if (alanOk && magazaOk)
            {
                MessageBox.Show("Mağaza bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MagazaYukle();
            }
        }

        private void BtnMagazaSil_Click(object sender, EventArgs e)
        {
            if (dgvMagaza.SelectedRows.Count == 0) return;
            int alanNo = Convert.ToInt32(dgvMagaza.SelectedRows[0].Cells["AlanNo"].Value);
            if (db.KomutCalistir("DELETE FROM \"KiralanabilirAlan\" WHERE \"AlanNo\" = @id", new NpgsqlParameter("@id", alanNo)))
                MagazaYukle();
        }

        // -------------------- BUTON OLAYLARI: FİRMA --------------------
        private void BtnFirmaEkle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtFirmaNo.Text, out int firmaNo) ||
                string.IsNullOrWhiteSpace(txtFirmaAd.Text) ||
                string.IsNullOrWhiteSpace(txtFirmaIletisim.Text) ||
                string.IsNullOrWhiteSpace(txtFirmaYetkili.Text))
            {
                MessageBox.Show("Firma No sayısal olmalı ve tüm firma alanları doldurulmalıdır.");
                return;
            }

            if (db.KomutCalistir(
                "INSERT INTO \"Firma\" (\"FirmaNo\", \"FirmaAd\", \"Iletisim\", \"YetkiliKisi\") VALUES (@p1, @p2, @p3, @p4)",
                new NpgsqlParameter("@p1", firmaNo),
                new NpgsqlParameter("@p2", txtFirmaAd.Text.Trim()),
                new NpgsqlParameter("@p3", txtFirmaIletisim.Text.Trim()),
                new NpgsqlParameter("@p4", txtFirmaYetkili.Text.Trim())))
            {
                MessageBox.Show("Yeni firma başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FirmalariYukle();
                cmbSozFirma.SelectedValue = firmaNo;
                txtFirmaNo.Clear();
                txtFirmaAd.Clear();
                txtFirmaIletisim.Clear();
                txtFirmaYetkili.Clear();
            }
        }

        // -------------------- BUTON OLAYLARI: KİRA SÖZLEŞMESİ --------------------
        private void BtnSozlesmeEkle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSozNo.Text, out int sozNo) || cmbSozFirma.SelectedValue == null || !decimal.TryParse(txtSozTutar.Text, out decimal tutar))
            {
                MessageBox.Show("Sözleşme No ve Kira Tutarı sayısal olmalı ve listeden bir firma seçilmelidir.");
                return;
            }

            int firmaNo = Convert.ToInt32(cmbSozFirma.SelectedValue);
            var pBas = new NpgsqlParameter("@p2", NpgsqlDbType.Date) { Value = dtpSozBaslangic.Value.Date };
            var pBit = new NpgsqlParameter("@p3", NpgsqlDbType.Date) { Value = dtpSozBitis.Value.Date };

            if (db.KomutCalistir(
                "INSERT INTO \"KiraSozlesmesi\" (\"SozlesmeNo\", \"BaslangicTarih\", \"BitisTarih\", \"KiraTutari\", \"SozlesmeDurumu\", \"FirmaNo\") " +
                "VALUES (@p1, @p2, @p3, @p4, 'Aktif', @p5)",
                new NpgsqlParameter("@p1", sozNo), pBas, pBit,
                new NpgsqlParameter("@p4", tutar), new NpgsqlParameter("@p5", firmaNo)))
            {
                if (int.TryParse(txtSozAlanNo.Text, out int alanNo))
                {
                    db.KomutCalistir("UPDATE \"KiralanabilirAlan\" SET \"SozlesmeNo\" = @soz WHERE \"AlanNo\" = @alan",
                        new NpgsqlParameter("@soz", sozNo), new NpgsqlParameter("@alan", alanNo));
                }
                MagazaYukle();
            }
        }

        private void BtnSozlesmeBagla_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSozNo.Text, out int sozNo) || !int.TryParse(txtSozAlanNo.Text, out int alanNo))
            {
                MessageBox.Show("Bağlamak için geçerli bir Sözleşme No ve Mağaza Alan No girin.");
                return;
            }

            if (db.KomutCalistir("UPDATE \"KiralanabilirAlan\" SET \"SozlesmeNo\" = @soz WHERE \"AlanNo\" = @alan",
                new NpgsqlParameter("@soz", sozNo), new NpgsqlParameter("@alan", alanNo)))
            {
                MessageBox.Show("Sözleşme mağazaya bağlandı ve alan durumu güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MagazaYukle();
            }
        }

        private void BtnSozlesmeSil_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSozNo.Text, out int sozNo))
            {
                MessageBox.Show("Silmek için tablodan bir sözleşme seçin veya Sözleşme No girin.");
                return;
            }

            db.KomutCalistir("UPDATE \"KiralanabilirAlan\" SET \"SozlesmeNo\" = NULL WHERE \"SozlesmeNo\" = @id",
                new NpgsqlParameter("@id", sozNo));

            if (db.KomutCalistir("DELETE FROM \"KiraSozlesmesi\" WHERE \"SozlesmeNo\" = @id",
                new NpgsqlParameter("@id", sozNo)))
            {
                txtSozNo.Clear(); txtSozTutar.Clear(); txtSozAlanNo.Clear();
                MagazaYukle();
            }
        }

        // -------------------- BUTON OLAYLARI: KATLAR VE ETKİNLİKLER --------------------
        private void BtnEtkinlikEkle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtEtkNo.Text, out int etkNo) ||
                string.IsNullOrWhiteSpace(txtEtkAd.Text) ||
                string.IsNullOrWhiteSpace(txtEtkTuru.Text) ||
                cmbEtkKat.SelectedValue == null)
            {
                MessageBox.Show("Etkinlik No sayısal olmalı ve tüm etkinlik alanları doldurulmalıdır.");
                return;
            }

            int katNo = Convert.ToInt32(cmbEtkKat.SelectedValue);
            var pTarih = new NpgsqlParameter("@p4", NpgsqlDbType.Date) { Value = dtpEtkTarih.Value.Date };

            if (db.KomutCalistir(
                "INSERT INTO \"Etkinlik\" (\"EtkinlikNo\", \"EtkinlikAd\", \"EtkinlikTuru\", \"Tarih\", \"KatNo\") " +
                "VALUES (@p1, @p2, @p3, @p4, @p5)",
                new NpgsqlParameter("@p1", etkNo),
                new NpgsqlParameter("@p2", txtEtkAd.Text.Trim()),
                new NpgsqlParameter("@p3", txtEtkTuru.Text.Trim()),
                pTarih,
                new NpgsqlParameter("@p5", katNo)))
            {
                txtEtkNo.Clear();
                txtEtkAd.Clear();
                txtEtkTuru.Clear();
                KatEtkinlikYukle();
            }
        }

        private void BtnEtkinlikSil_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtEtkNo.Text, out int etkNo))
            {
                MessageBox.Show("Silmek için tablodan bir etkinlik seçin veya Etkinlik No girin.");
                return;
            }

            if (db.KomutCalistir("DELETE FROM \"Etkinlik\" WHERE \"EtkinlikNo\" = @id", new NpgsqlParameter("@id", etkNo)))
            {
                txtEtkNo.Clear();
                KatEtkinlikYukle();
            }
        }
    }
}