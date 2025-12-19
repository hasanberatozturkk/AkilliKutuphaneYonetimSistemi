using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Collections.Generic;

namespace KutuphaneOtomasyonu
{
    public partial class FrmOgrenci : Form
    {
        private int _kullaniciId;

        public FrmOgrenci(int kullaniciId)
        {
            InitializeComponent();
            _kullaniciId = kullaniciId;
        }

        private void FrmOgrenci_Load(object sender, EventArgs e)
        {
           
            KategorileriDoldur();
            YayinYillariniDoldur();
            YazarlariDoldur(); 

            KitaplariListele();
            OduncDurumuTakip();

            
            dgvKitapListesi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKitapListesi.MultiSelect = false;
        }

        // ------------------------- YARDIMCI METOTLAR: COMBOBOX DOLDURMA -------------------------

        private void KategorileriDoldur()
        {
            if (!(txtFiltreKategori is ComboBox cmb)) return;

            string query = "SELECT DISTINCT Kategori FROM Kitaplar WHERE Kategori IS NOT NULL AND Kategori != ''";

            try
            {
                DataTable dt = SqlHelper.GetData(query);

                cmb.Items.Clear();
                cmb.Items.Add("Tümü");

                foreach (DataRow row in dt.Rows)
                {
                    cmb.Items.Add(row["Kategori"].ToString());
                }

                cmb.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kategoriler yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void YayinYillariniDoldur()
        {
            if (!(txtFiltreYayinYili is ComboBox cmb)) return;

            string query = "SELECT DISTINCT YayinYili FROM Kitaplar WHERE YayinYili IS NOT NULL ORDER BY YayinYili DESC";

            try
            {
                DataTable dt = SqlHelper.GetData(query);

                cmb.Items.Clear();
                cmb.Items.Add("Tümü");

                foreach (DataRow row in dt.Rows)
                {
                    cmb.Items.Add(row["YayinYili"].ToString());
                }

                cmb.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yayın yılları yüklenirken hata oluştu: " + ex.Message);
            }
        }

        // YAZAR FİLTRESİ METODU
        private void YazarlariDoldur()
        {
            if (!(txtFiltreYazar is ComboBox cmb)) return;

            string query = "SELECT DISTINCT Yazar FROM Kitaplar WHERE Yazar IS NOT NULL AND Yazar != '' ORDER BY Yazar";

            try
            {
                DataTable dt = SqlHelper.GetData(query);

                cmb.Items.Clear();
                cmb.Items.Add("Tümü");

                foreach (DataRow row in dt.Rows)
                {
                    cmb.Items.Add(row["Yazar"].ToString());
                }

                cmb.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yazarlar yüklenirken hata oluştu: " + ex.Message);
            }
        }


        // ------------------------- KİTAP LİSTELEME VE FİLTRELEME -------------------------

        private void KitaplariListele(string aramaKelimesi = "", string kategori = "", string yayinYili = "", string yazar = "")
        {
            if (kategori == "Tümü") kategori = "";
            if (yayinYili == "Tümü") yayinYili = "";
            if (yazar == "Tümü") yazar = ""; 


            string query = @"
                -- Yazar ve RafBilgisi ayrı ayrı çekiliyor
                SELECT KitapId, KitapAdi, Yazar, Yayinevi, YayinYili, Kategori, Stok, Ozet, RafBilgisi
                FROM Kitaplar 
                WHERE SilindiMi = 0 AND Stok > 0";

            var parameters = new List<SqlParameter>();

            
            if (!string.IsNullOrWhiteSpace(aramaKelimesi))
            {
                query += " AND (KitapAdi LIKE @arama OR Yazar LIKE @arama OR RafBilgisi LIKE @arama)";
                parameters.Add(new SqlParameter("@arama", "%" + aramaKelimesi + "%"));
            }

            
            if (!string.IsNullOrWhiteSpace(kategori))
            {
                query += " AND Kategori = @kategori";
                parameters.Add(new SqlParameter("@kategori", kategori));
            }

            
            if (!string.IsNullOrWhiteSpace(yayinYili) && int.TryParse(yayinYili, out int yil))
            {
                query += " AND YayinYili = @yayinYili";
                parameters.Add(new SqlParameter("@yayinYili", yil));
            }

            
            if (!string.IsNullOrWhiteSpace(yazar))
            {
                query += " AND Yazar = @yazar";
                parameters.Add(new SqlParameter("@yazar", yazar));
            }

            try
            {
                DataTable dt = SqlHelper.GetData(query, parameters.ToArray());
                dgvKitapListesi.DataSource = dt;

                dgvKitapListesi.Columns["KitapId"].Visible = false;
                dgvKitapListesi.Columns["Ozet"].Visible = false;

               
                dgvKitapListesi.Columns["KitapAdi"].HeaderText = "Kitap Adı";
                dgvKitapListesi.Columns["Yazar"].HeaderText = "Yazar";
                dgvKitapListesi.Columns["Yayinevi"].HeaderText = "Yayınevi";
                dgvKitapListesi.Columns["YayinYili"].HeaderText = "Yayın Yılı";
                dgvKitapListesi.Columns["RafBilgisi"].HeaderText = "Raf Bilgisi";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitaplar listelenirken hata oluştu: " + ex.Message);
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            string arama = txtHizliAra.Text;

            string kategori = txtFiltreKategori is ComboBox cmbKat ? cmbKat.SelectedItem?.ToString() : txtFiltreKategori.Text;
            string yayinYili = txtFiltreYayinYili is ComboBox cmbYil ? cmbYil.SelectedItem?.ToString() : txtFiltreYayinYili.Text;
            string yazar = txtFiltreYazar is ComboBox cmbYaz ? cmbYaz.SelectedItem?.ToString() : txtFiltreYazar.Text; // Yazar filtresi değeri

            
            KitaplariListele(arama, kategori, yayinYili, yazar);
        }

       
        private void dgvKitapListesi_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvKitapListesi.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvKitapListesi.SelectedRows[0];

                int stokAdedi = Convert.ToInt32(row.Cells["Stok"].Value);

                btnOduncTalep.Enabled = (stokAdedi > 0);
                btnOduncTalep.Text = (stokAdedi > 0) ? "Ödünç Talep Et" : "Stok Yok";
            }
        }

        // ------------------------- ÖDÜNÇ TALEBİ GÖNDERME -------------------------
        private void btnOduncTalep_Click(object sender, EventArgs e)
        {
            if (dgvKitapListesi.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen ödünç almak istediğiniz kitabı seçin.", "Uyarı");
                return;
            }

            DataGridViewRow row = dgvKitapListesi.SelectedRows[0];
            int kitapId = Convert.ToInt32(row.Cells["KitapId"].Value);
            int stokAdedi = Convert.ToInt32(row.Cells["Stok"].Value);
            string kitapAdi = row.Cells["KitapAdi"].Value.ToString();

            if (stokAdedi <= 0)
            {
                MessageBox.Show("Bu kitap şu anda ödünç verilemez. Stokta bulunmamaktadır.", "Stok Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string query = "INSERT INTO OduncIslemleri (KullaniciId, KitapId, TalepTarihi, Durum) VALUES (@kid, @bid, GETDATE(), 'Beklemede')";

                SqlParameter[] p = {
                    new SqlParameter("@kid", _kullaniciId),
                    new SqlParameter("@bid", kitapId)
                };

                SqlHelper.ExecuteQuery(query, p);

                MessageBox.Show(kitapAdi + " için ödünç talebiniz başarıyla oluşturuldu. Personel onayını bekleyiniz.", "Başarılı Talep");

                
                string kategori = txtFiltreKategori is ComboBox cmbKat ? cmbKat.SelectedItem?.ToString() : txtFiltreKategori.Text;
                string yayinYili = txtFiltreYayinYili is ComboBox cmbYil ? cmbYil.SelectedItem?.ToString() : txtFiltreYayinYili.Text;
                string yazar = txtFiltreYazar is ComboBox cmbYaz ? cmbYaz.SelectedItem?.ToString() : txtFiltreYazar.Text; // Yazar filtresi değeri

                KitaplariListele(txtHizliAra.Text, kategori, yayinYili, yazar);
                OduncDurumuTakip();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Talep gönderilirken hata oluştu: " + ex.Message);
            }
        }

        // ------------------------- ÖDÜNÇ DURUMU VE GEÇMİŞ TAKİBİ -------------------------

        private void OduncDurumuTakip()
        {
            string query = @"
                SELECT 
                    O.OduncId, T.KitapAdi AS Kitap, O.TalepTarihi, 
                    O.Durum, O.TeslimTarihi, O.IadeTarihi
                FROM OduncIslemleri O
                INNER JOIN Kitaplar T ON O.KitapId = T.KitapId
                WHERE O.KullaniciId = @kid
                ORDER BY O.TalepTarihi DESC";

            SqlParameter[] p = { new SqlParameter("@kid", _kullaniciId) };

            try
            {
                DataTable dt = SqlHelper.GetData(query, p);
                dgvOduncTakip.DataSource = dt;

                dgvOduncTakip.Columns["OduncId"].Visible = false;
                dgvOduncTakip.Columns["Durum"].HeaderText = "Talep Durumu";
                dgvOduncTakip.Columns["TeslimTarihi"].HeaderText = "Teslim Edilme Tarihi";
                dgvOduncTakip.Columns["IadeTarihi"].HeaderText = "İade Tarihi";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ödünç takibi yapılırken hata oluştu: " + ex.Message);
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab.Name == "tpOduncTakip")
            {
                OduncDurumuTakip();
            }
        }

        private void tpKitapArama_Click(object sender, EventArgs e)
        {

        }

        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            DialogResult sonuc = MessageBox.Show("Oturumu kapatıp giriş ekranına dönmek istiyor musunuz?",
                                                 "Çıkış Onayı",
                                                 MessageBoxButtons.YesNo,
                                                 MessageBoxIcon.Question);

            if (sonuc == DialogResult.Yes)
            {
                
                this.Close();

               
                foreach (Form f in Application.OpenForms)
                {
                    if (f is FrmGiris) 
                    {
                        f.Show();
                        return;
                    }
                }

                
                FrmGiris yeniLogin = new FrmGiris();
                yeniLogin.Show();
            }
        }

        private void dgvKitapListesi_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}