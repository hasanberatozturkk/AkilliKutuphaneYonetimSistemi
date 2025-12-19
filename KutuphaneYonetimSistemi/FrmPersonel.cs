using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    public partial class FrmPersonel : Form
    {
        public FrmPersonel()
        {
            InitializeComponent();
        }

        private void FrmPersonel_Load(object sender, EventArgs e)
        {
            OduncTalepleriniListele();

           
            cmbDurum.Items.AddRange(new string[] { "Onaylandi", "TeslimEdildi", "IadeEdildi" });
            cmbDurum.SelectedIndex = 0;

           
            GunlukOzetiGoster();
        }

        // ------------------------- ÖDÜNÇ TALEPLERİNİ LİSTELEME -------------------------
        private void OduncTalepleriniListele()
        {
            string query = @"
                SELECT 
                    O.OduncId, K.Ad + ' ' + K.Soyad AS Ogrenci, T.KitapAdi AS Kitap, 
                    O.TalepTarihi, O.Durum 
                FROM OduncIslemleri O
                INNER JOIN Kullanicilar K ON O.KullaniciId = K.KullaniciId
                INNER JOIN Kitaplar T ON O.KitapId = T.KitapId
                WHERE O.Durum IN ('Beklemede', 'Onaylandi', 'TeslimEdildi')
                ORDER BY O.TalepTarihi DESC";

            try
            {
                DataTable dt = SqlHelper.GetData(query);
                dgvOduncTalepleri.DataSource = dt;
                dgvOduncTalepleri.Columns["OduncId"].Visible = false;

                if (dgvOduncTalepleri.Columns.Contains("Ogrenci"))
                    dgvOduncTalepleri.Columns["Ogrenci"].HeaderText = "Öğrenci Adı";
                if (dgvOduncTalepleri.Columns.Contains("Kitap"))
                    dgvOduncTalepleri.Columns["Kitap"].HeaderText = "Kitap Adı";
                if (dgvOduncTalepleri.Columns.Contains("TalepTarihi"))
                    dgvOduncTalepleri.Columns["TalepTarihi"].HeaderText = "Talep Tarihi";
                if (dgvOduncTalepleri.Columns.Contains("Durum"))
                    dgvOduncTalepleri.Columns["Durum"].HeaderText = "Mevcut Durum";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Talep listesi yüklenirken hata oluştu: " + ex.Message);
            }
        }

        // ------------------------- TALEP DETAYI SEÇİMİ -------------------------
        private void dgvOduncTalepleri_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvOduncTalepleri.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvOduncTalepleri.SelectedRows[0];
                try
                {
                   
                    string mevcutDurum = row.Cells["Durum"].Value.ToString();
                    if (cmbDurum.Items.Contains(mevcutDurum))
                    {
                        cmbDurum.SelectedItem = mevcutDurum;
                    }
                }
                catch
                {
                    
                }
            }
        }

        // ------------------------- TALEP DURUMUNU GÜNCELLEME -------------------------
        private void btnDurumGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvOduncTalepleri.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellenecek bir talep seçin.", "Uyarı");
                return;
            }

            int oduncId = Convert.ToInt32(dgvOduncTalepleri.SelectedRows[0].Cells["OduncId"].Value);
            string yeniDurum = cmbDurum.SelectedItem.ToString();
            string mevcutDurum = dgvOduncTalepleri.SelectedRows[0].Cells["Durum"].Value.ToString();
            string tarihSutunu = "";

            if (yeniDurum == mevcutDurum)
            {
                MessageBox.Show("Durum zaten seçtiğiniz değerde.", "Uyarı");
                return;
            }

            
            if (yeniDurum == "Onaylandi")
            {
                tarihSutunu = "OnayTarihi";
                StoguDusur(oduncId, mevcutDurum);
            }
            else if (yeniDurum == "TeslimEdildi")
            {
                tarihSutunu = "TeslimTarihi";
            }
            else if (yeniDurum == "IadeEdildi")
            {
                tarihSutunu = "IadeTarihi";
                StoguArtir(oduncId);
            }

            try
            {
                string updateQuery;

                if (!string.IsNullOrEmpty(tarihSutunu))
                {
                    updateQuery = $"UPDATE OduncIslemleri SET Durum = @durum, {tarihSutunu} = GETDATE() WHERE OduncId = @id";
                }
                else
                {
                    updateQuery = "UPDATE OduncIslemleri SET Durum = @durum WHERE OduncId = @id";
                }

                SqlParameter[] p = {
                    new SqlParameter("@durum", yeniDurum),
                    new SqlParameter("@id", oduncId)
                };

                SqlHelper.ExecuteQuery(updateQuery, p);
                MessageBox.Show("Talep durumu başarıyla güncellendi: " + yeniDurum);

              
                OduncTalepleriniListele();
                GunlukOzetiGoster();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Durum güncellenirken hata oluştu: " + ex.Message);
            }
        }

        // ------------------------- STOK YÖNETİMİ METOTLARI -------------------------

        private void StoguDusur(int oduncId, string mevcutDurum)
        {
            if (mevcutDurum == "Beklemede")
            {
                string query = @"
                    UPDATE Kitaplar 
                    SET Stok = Stok - 1 
                    WHERE KitapId = (SELECT KitapId FROM OduncIslemleri WHERE OduncId = @oid)
                    AND Stok > 0";

                SqlParameter[] p = { new SqlParameter("@oid", oduncId) };
                SqlHelper.ExecuteQuery(query, p);
            }
        }

        private void StoguArtir(int oduncId)
        {
            string query = @"
                UPDATE Kitaplar 
                SET Stok = Stok + 1 
                WHERE KitapId = (SELECT KitapId FROM OduncIslemleri WHERE OduncId = @oid)";

            SqlParameter[] p = { new SqlParameter("@oid", oduncId) };
            SqlHelper.ExecuteQuery(query, p);
        }

        // ------------------------- GÜNLÜK ÖDÜNÇ ÖZETİ (Hata Giderildi) -------------------------
        private void GunlukOzetiGoster()
        {
            DateTime bugun = DateTime.Today;

            string verilenQuery = "SELECT COUNT(OduncId) FROM OduncIslemleri WHERE Durum = 'TeslimEdildi' AND CAST(TeslimTarihi AS DATE) = @bugun";
            string iadeQuery = "SELECT COUNT(OduncId) FROM OduncIslemleri WHERE Durum = 'IadeEdildi' AND CAST(IadeTarihi AS DATE) = @bugun";

            try
            {
               

                SqlParameter[] pVerilen = { new SqlParameter("@bugun", bugun.Date) };
                DataTable dtVerilen = SqlHelper.GetData(verilenQuery, pVerilen);

                SqlParameter[] pIade = { new SqlParameter("@bugun", bugun.Date) };
                DataTable dtIade = SqlHelper.GetData(iadeQuery, pIade);

                int verilenSayi = dtVerilen.Rows.Count > 0 && dtVerilen.Rows[0][0] != DBNull.Value ? Convert.ToInt32(dtVerilen.Rows[0][0]) : 0;
                int iadeSayi = dtIade.Rows.Count > 0 && dtIade.Rows[0][0] != DBNull.Value ? Convert.ToInt32(dtIade.Rows[0][0]) : 0;

                lblVerilenSayi.Text = verilenSayi.ToString();
                lblIadeSayi.Text = iadeSayi.ToString();

                GecikenKitaplariListele();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Günlük özet alınırken hata oluştu: " + ex.Message);
            }
        }

        // ------------------------- GECİKEN KİTAPLAR LİSTESİ -------------------------
        private void GecikenKitaplariListele()
        {
            string gecikenQuery = @"
                SELECT 
                    O.OduncId, 
                    K.Ad + ' ' + K.Soyad AS Ogrenci, 
                    T.KitapAdi AS Kitap, 
                    O.TeslimTarihi AS OduncAlmaTarihi, 
                    DATEADD(day, 15, O.TeslimTarihi) AS SonIadeTarihi, 
                    DATEDIFF(day, DATEADD(day, 15, O.TeslimTarihi), GETDATE()) AS GecikmeGun
                FROM OduncIslemleri O
                INNER JOIN Kullanicilar K ON O.KullaniciId = K.KullaniciId
                INNER JOIN Kitaplar T ON O.KitapId = T.KitapId
                WHERE O.Durum = 'TeslimEdildi' 
                AND DATEADD(day, 15, O.TeslimTarihi) < GETDATE() 
                ORDER BY GecikmeGun DESC";

            try
            {
                DataTable dtGecikenler = SqlHelper.GetData(gecikenQuery);
                dgvGecikenler.DataSource = dtGecikenler;

                if (dgvGecikenler.Columns.Count > 0)
                {
                    dgvGecikenler.Columns["OduncId"].Visible = false;
                    dgvGecikenler.Columns["Ogrenci"].HeaderText = "Öğrenci";
                    dgvGecikenler.Columns["Kitap"].HeaderText = "Kitap Adı";
                    dgvGecikenler.Columns["OduncAlmaTarihi"].HeaderText = "Teslim Tarihi";
                    dgvGecikenler.Columns["SonIadeTarihi"].HeaderText = "Son İade Tarihi";
                    dgvGecikenler.Columns["GecikmeGun"].HeaderText = "Gecikme (Gün)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Geciken kitaplar listelenirken hata oluştu: " + ex.Message);
            }
        }

        private void GunlukKitapSayisi_Click(object sender, EventArgs e)
        {
        }
        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void lblIadeSayi_Click(object sender, EventArgs e)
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
    }
}