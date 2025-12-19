using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using System.Linq;
using System.Collections.Generic;

namespace KutuphaneOtomasyonu
{
    public partial class FrmYonetici : Form
    {
        private int SecilenKitapId = 0;
        private int SecilenKullaniciId = 0;

        public FrmYonetici()
        {
            InitializeComponent();
        }

        private void FrmYonetici_Load(object sender, EventArgs e)
        {
            KitaplariListele();
            KullanicilariListele();
            RaporTuruDoldur();
            btnKitapGuncelle.Enabled = false;
        }

        private void KitaplariListele()
        {
            string query = "SELECT KitapId, KitapAdi, Yazar, Yayinevi, YayinYili, Kategori, Stok, Ozet FROM Kitaplar WHERE SilindiMi = 0";
            try
            {
                DataTable dt = SqlHelper.GetData(query);
                dgvKitaplar.DataSource = dt;
                dgvKitaplar.Columns["KitapId"].Visible = false;
                dgvKitaplar.Columns["Ozet"].Visible = false;
                dgvKitaplar.Columns["KitapAdi"].HeaderText = "Kitap Adı";
                dgvKitaplar.Columns["Yazar"].HeaderText = "Yazar";
                dgvKitaplar.Columns["Stok"].HeaderText = "Stok Adedi";
            }
            catch (Exception ex) { MessageBox.Show("Kitaplar listelenirken hata oluştu: " + ex.Message); }
        }

        private void dgvKitaplar_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvKitaplar.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvKitaplar.SelectedRows[0];
                SecilenKitapId = Convert.ToInt32(row.Cells["KitapId"].Value);
                txtKitapAdi.Text = row.Cells["KitapAdi"].Value.ToString();
                txtYazar.Text = row.Cells["Yazar"].Value.ToString();
                txtYayinevi.Text = row.Cells["Yayinevi"].Value.ToString();
                txtYayinYili.Text = row.Cells["YayinYili"].Value.ToString();
                txtKategori.Text = row.Cells["Kategori"].Value.ToString();
                txtStok.Text = row.Cells["Stok"].Value.ToString();
                txtOzet.Text = row.Cells["Ozet"].Value.ToString();
                btnKitapEkle.Enabled = false;
                btnKitapGuncelle.Enabled = true;
                btnKitapSil.Enabled = true;
            }
        }

        public void btnKitapEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKitapAdi.Text) || string.IsNullOrWhiteSpace(txtYazar.Text) || string.IsNullOrWhiteSpace(txtStok.Text))
            {
                MessageBox.Show("Kitap Adı, Yazar ve Stok zorunlu alanlardır.", "Uyarı");
                return;
            }
            try
            {
                string query = "INSERT INTO Kitaplar (KitapAdi, Yazar, Yayinevi, YayinYili, Kategori, Stok, Ozet, SilindiMi) VALUES (@ad, @yazar, @yayin, @yil, @kat, @stok, @ozet, 0)";
                SqlParameter[] p = {
                    new SqlParameter("@ad", txtKitapAdi.Text),
                    new SqlParameter("@yazar", txtYazar.Text),
                    new SqlParameter("@yayin", txtYayinevi.Text),
                    new SqlParameter("@yil", txtYayinYili.Text),
                    new SqlParameter("@kat", txtKategori.Text),
                    new SqlParameter("@stok", txtStok.Text),
                    new SqlParameter("@ozet", txtOzet.Text)
                };
                SqlHelper.ExecuteQuery(query, p);
                MessageBox.Show("Kitap başarıyla eklendi.");
                KitaplariListele();
                Temizle();
            }
            catch (Exception ex) { MessageBox.Show("Ekleme Hatası: " + ex.Message); }
        }

        private void btnKitapGuncelle_Click(object sender, EventArgs e)
        {
            if (SecilenKitapId == 0) return;
            try
            {
                string query = @"UPDATE Kitaplar SET KitapAdi=@ad, Yazar=@yazar, Yayinevi=@yayin, YayinYili=@yil, Kategori=@kat, Stok=@stok, Ozet=@ozet WHERE KitapId=@id";
                SqlParameter[] p = {
                    new SqlParameter("@ad", txtKitapAdi.Text),
                    new SqlParameter("@yazar", txtYazar.Text),
                    new SqlParameter("@yayin", txtYayinevi.Text),
                    new SqlParameter("@yil", txtYayinYili.Text),
                    new SqlParameter("@kat", txtKategori.Text),
                    new SqlParameter("@stok", txtStok.Text),
                    new SqlParameter("@ozet", txtOzet.Text),
                    new SqlParameter("@id", SecilenKitapId)
                };
                SqlHelper.ExecuteQuery(query, p);
                MessageBox.Show("Kitap ve Stok bilgileri güncellendi.");
                KitaplariListele();
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void btnKitapSil_Click(object sender, EventArgs e)
        {
            if (SecilenKitapId == 0) return;
            if (MessageBox.Show("Seçili kitabı pasife almak istediğinizden emin misiniz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    string query = "UPDATE Kitaplar SET SilindiMi = 1 WHERE KitapId = @id";
                    SqlParameter[] p = { new SqlParameter("@id", SecilenKitapId) };
                    SqlHelper.ExecuteQuery(query, p);
                    MessageBox.Show("Kitap pasife alındı.");
                    KitaplariListele();
                }
                catch (Exception ex) { MessageBox.Show("Silme Hatası: " + ex.Message); }
            }
        }

        private void KullanicilariListele()
        {
            string query = "SELECT KullaniciId, Ad, Soyad, Eposta, Rol, OkulNo, Telefon FROM Kullanicilar WHERE AktifMi = 1";
            try
            {
                DataTable dt = SqlHelper.GetData(query);
                dgvKullanicilar.DataSource = dt;
                dgvKullanicilar.Columns["KullaniciId"].Visible = false;
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void dgvKullanicilar_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvKullanicilar.SelectedRows.Count > 0)
            {
                SecilenKullaniciId = Convert.ToInt32(dgvKullanicilar.SelectedRows[0].Cells["KullaniciId"].Value);
            }
        }

        private void btnRolAta_Click(object sender, EventArgs e)
        {
            
            if (SecilenKullaniciId == 0)
            {
                MessageBox.Show("Lütfen önce tablodan bir kullanıcı seçin!", "Uyarı");
                return;
            }

            try
            {
                
                string yeniRol = Interaction.InputBox("Yeni Rolü Girin (Ogrenci, Personel, Yonetici):", "Rol Atama", "", -1, -1);

                if (string.IsNullOrWhiteSpace(yeniRol)) return; 

               
                string query = "UPDATE Kullanicilar SET Rol = @rol WHERE KullaniciId = @id";
                SqlParameter[] p = {
            new SqlParameter("@rol", yeniRol),
            new SqlParameter("@id", SecilenKullaniciId)
        };

                SqlHelper.ExecuteQuery(query, p);
                MessageBox.Show("Rol başarıyla güncellendi.");
                KullanicilariListele(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
        }

        public void btnPersonelEkle_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Personel eklemek için önce normal kayıt yapın, ardından Rol Ata butonunu kullanarak yetkiyi Personel olarak güncelleyin.", "Bilgi");
        }

        private void RaporTuruDoldur()
        {
            cmbRaporTuru.Items.Clear();
            cmbRaporTuru.Items.AddRange(new string[] { "Günlük Ödünç İstatistikleri", "En Çok Ödünç Alınan Kitaplar" });
            cmbRaporTuru.SelectedIndex = 0;
        }

        private void btnRaporGoster_Click(object sender, EventArgs e)
        {
            if (cmbRaporTuru.SelectedIndex == 0)
            {
                string query = "SELECT CAST(TalepTarihi AS DATE) as Tarih, COUNT(*) as Adet FROM OduncIslemleri GROUP BY CAST(TalepTarihi AS DATE)";
                dgvRaporSonucu.DataSource = SqlHelper.GetData(query);
            }
            else
            {
                string query = "SELECT TOP 5 K.KitapAdi, COUNT(*) as OkunmaSayisi FROM OduncIslemleri O JOIN Kitaplar K ON O.KitapId = K.KitapId GROUP BY K.KitapAdi ORDER BY OkunmaSayisi DESC";
                dgvRaporSonucu.DataSource = SqlHelper.GetData(query);
            }
        }

        private void Temizle()
        {
            txtKitapAdi.Clear(); txtYazar.Clear(); txtStok.Clear(); txtYayinevi.Clear();
            txtYayinYili.Clear(); txtKategori.Clear(); txtOzet.Clear();
            SecilenKitapId = 0;
            btnKitapEkle.Enabled = true;
            btnKitapGuncelle.Enabled = false;
        }

        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Çıkış yapılsın mı?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                this.Close();
                foreach (Form f in Application.OpenForms)
                {
                    if (f is FrmGiris) { f.Show(); return; }
                }
                new FrmGiris().Show();
            }
        }

        private void btnKullaniciSil_Click(object sender, EventArgs e)
        {
            if (SecilenKullaniciId == 0) return;
            if (MessageBox.Show("Kullanıcıyı pasife almak istiyor musunuz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string query = "UPDATE Kullanicilar SET AktifMi = 0 WHERE KullaniciId = @id";
                SqlParameter[] p = { new SqlParameter("@id", SecilenKullaniciId) };
                SqlHelper.ExecuteQuery(query, p);
                KullanicilariListele();
            }
        }

        private void dgvKullanicilar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}