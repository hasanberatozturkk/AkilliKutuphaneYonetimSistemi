using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Linq;

namespace KutuphaneOtomasyonu
{
    public partial class FrmKayit : Form
    {
        public FrmKayit()
        {
            InitializeComponent();
        }

        private void FrmKayit_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // --- KRİTER 4: ZORUNLU ALAN KONTROLÜ (Spesifik Mesajlar) ---
            if (string.IsNullOrWhiteSpace(txtAd.Text))
            {
                MessageBox.Show("Ad alanı boş bırakılamaz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Soyad alanı boş bırakılamaz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtEposta.Text))
            {
                MessageBox.Show("E-posta alanı boş bırakılamaz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtOkulNo.Text))
            {
                MessageBox.Show("Okul numarası alanı boş bırakılamaz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Şifre alanı boş bırakılamaz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- KRİTER 4: PAROLA GÜÇLÜLÜĞÜ KONTROLÜ ---
            
            string sifreDeseni = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$";
            if (!Regex.IsMatch(txtSifre.Text, sifreDeseni))
            {
                MessageBox.Show("Parola en az 8 karakter olmalı ve bir büyük harf, bir küçük harf ile bir sayı içermelidir.", "Güvenlik Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // --- KRİTER 2: VERİTABANI ENTEGRASYONU ---
                
                string query = "INSERT INTO Kullanicilar (Ad, Soyad, Eposta, Sifre, OkulNo, Telefon, Rol, AktifMi) " +
                               "VALUES (@ad, @soyad, @eposta, @sifre, @okulno, @tel, 'Ogrenci', 1)";

                SqlParameter[] p = {
                    new SqlParameter("@ad", txtAd.Text),
                    new SqlParameter("@soyad", txtSoyad.Text),
                    new SqlParameter("@eposta", txtEposta.Text),
                    new SqlParameter("@sifre", txtSifre.Text), 
                    new SqlParameter("@okulno", txtOkulNo.Text),
                    new SqlParameter("@tel", txtTelefon.Text)
                };

                SqlHelper.ExecuteQuery(query, p);

                MessageBox.Show("Kayıt Başarılı! Giriş yapabilirsiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                
                this.Close();
            }
            catch (Exception ex)
            {
                // --- KRİTER 5: HATA YÖNETİMİ ---
                MessageBox.Show("Veritabanına kayıt sırasında bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            // --- KRİTER 8: NIELSEN (Kullanıcı Kontrolü ve Özgürlüğü) ---
            if (MessageBox.Show("Giriş ekranına dönmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
                
                foreach (Form f in Application.OpenForms)
                {
                    if (f is FrmGiris) { f.Show(); return; }
                }
                new FrmGiris().Show();
            }
        }
    }
}