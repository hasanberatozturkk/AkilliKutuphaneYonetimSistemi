namespace KutuphaneOtomasyonu
{
    partial class FrmOgrenci
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tpKitapArama = new System.Windows.Forms.TabPage();
            this.btnCikisYap = new System.Windows.Forms.Button();
            this.txtFiltreYazar = new System.Windows.Forms.ComboBox();
            this.txtFiltreYayinYili = new System.Windows.Forms.ComboBox();
            this.dgvKitapListesi = new System.Windows.Forms.DataGridView();
            this.btnListele = new System.Windows.Forms.Button();
            this.btnOduncTalep = new System.Windows.Forms.Button();
            this.txtFiltreKategori = new System.Windows.Forms.ComboBox();
            this.txtHizliAra = new System.Windows.Forms.TextBox();
            this.tpOduncTakip = new System.Windows.Forms.TabPage();
            this.dgvOduncTakip = new System.Windows.Forms.DataGridView();
            this.tabControl1.SuspendLayout();
            this.tpKitapArama.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitapListesi)).BeginInit();
            this.tpOduncTakip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOduncTakip)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tpKitapArama);
            this.tabControl1.Controls.Add(this.tpOduncTakip);
            this.tabControl1.Location = new System.Drawing.Point(22, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(792, 426);
            this.tabControl1.TabIndex = 7;
            // 
            // tpKitapArama
            // 
            this.tpKitapArama.Controls.Add(this.btnCikisYap);
            this.tpKitapArama.Controls.Add(this.txtFiltreYazar);
            this.tpKitapArama.Controls.Add(this.txtFiltreYayinYili);
            this.tpKitapArama.Controls.Add(this.dgvKitapListesi);
            this.tpKitapArama.Controls.Add(this.btnListele);
            this.tpKitapArama.Controls.Add(this.btnOduncTalep);
            this.tpKitapArama.Controls.Add(this.txtFiltreKategori);
            this.tpKitapArama.Controls.Add(this.txtHizliAra);
            this.tpKitapArama.Location = new System.Drawing.Point(4, 25);
            this.tpKitapArama.Name = "tpKitapArama";
            this.tpKitapArama.Padding = new System.Windows.Forms.Padding(3);
            this.tpKitapArama.Size = new System.Drawing.Size(784, 397);
            this.tpKitapArama.TabIndex = 0;
            this.tpKitapArama.Text = "Kitap Arama";
            this.tpKitapArama.UseVisualStyleBackColor = true;
            this.tpKitapArama.Click += new System.EventHandler(this.tpKitapArama_Click);
            // 
            // btnCikisYap
            // 
            this.btnCikisYap.Location = new System.Drawing.Point(642, 22);
            this.btnCikisYap.Name = "btnCikisYap";
            this.btnCikisYap.Size = new System.Drawing.Size(82, 23);
            this.btnCikisYap.TabIndex = 28;
            this.btnCikisYap.Text = "Çıkış Yap";
            this.btnCikisYap.UseVisualStyleBackColor = true;
            this.btnCikisYap.Click += new System.EventHandler(this.btnCikisYap_Click);
            // 
            // txtFiltreYazar
            // 
            this.txtFiltreYazar.FormattingEnabled = true;
            this.txtFiltreYazar.Location = new System.Drawing.Point(359, 23);
            this.txtFiltreYazar.Name = "txtFiltreYazar";
            this.txtFiltreYazar.Size = new System.Drawing.Size(109, 24);
            this.txtFiltreYazar.TabIndex = 27;
            // 
            // txtFiltreYayinYili
            // 
            this.txtFiltreYayinYili.FormattingEnabled = true;
            this.txtFiltreYayinYili.Location = new System.Drawing.Point(239, 22);
            this.txtFiltreYayinYili.Name = "txtFiltreYayinYili";
            this.txtFiltreYayinYili.Size = new System.Drawing.Size(114, 24);
            this.txtFiltreYayinYili.TabIndex = 26;
            // 
            // dgvKitapListesi
            // 
            this.dgvKitapListesi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKitapListesi.Location = new System.Drawing.Point(45, 75);
            this.dgvKitapListesi.Name = "dgvKitapListesi";
            this.dgvKitapListesi.RowHeadersWidth = 51;
            this.dgvKitapListesi.RowTemplate.Height = 24;
            this.dgvKitapListesi.Size = new System.Drawing.Size(730, 256);
            this.dgvKitapListesi.TabIndex = 21;
            this.dgvKitapListesi.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKitapListesi_CellContentClick);
            // 
            // btnListele
            // 
            this.btnListele.Location = new System.Drawing.Point(474, 24);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(75, 23);
            this.btnListele.TabIndex = 19;
            this.btnListele.Text = "Listele";
            this.btnListele.UseVisualStyleBackColor = true;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            // 
            // btnOduncTalep
            // 
            this.btnOduncTalep.Location = new System.Drawing.Point(642, 352);
            this.btnOduncTalep.Name = "btnOduncTalep";
            this.btnOduncTalep.Size = new System.Drawing.Size(113, 25);
            this.btnOduncTalep.TabIndex = 22;
            this.btnOduncTalep.Text = "Odunc Talebi";
            this.btnOduncTalep.UseVisualStyleBackColor = true;
            this.btnOduncTalep.Click += new System.EventHandler(this.btnOduncTalep_Click);
            // 
            // txtFiltreKategori
            // 
            this.txtFiltreKategori.FormattingEnabled = true;
            this.txtFiltreKategori.Location = new System.Drawing.Point(122, 22);
            this.txtFiltreKategori.Name = "txtFiltreKategori";
            this.txtFiltreKategori.Size = new System.Drawing.Size(111, 24);
            this.txtFiltreKategori.TabIndex = 18;
            // 
            // txtHizliAra
            // 
            this.txtHizliAra.Location = new System.Drawing.Point(16, 22);
            this.txtHizliAra.Name = "txtHizliAra";
            this.txtHizliAra.Size = new System.Drawing.Size(100, 22);
            this.txtHizliAra.TabIndex = 17;
            // 
            // tpOduncTakip
            // 
            this.tpOduncTakip.Controls.Add(this.dgvOduncTakip);
            this.tpOduncTakip.Location = new System.Drawing.Point(4, 25);
            this.tpOduncTakip.Name = "tpOduncTakip";
            this.tpOduncTakip.Padding = new System.Windows.Forms.Padding(3);
            this.tpOduncTakip.Size = new System.Drawing.Size(784, 397);
            this.tpOduncTakip.TabIndex = 1;
            this.tpOduncTakip.Text = "Odunc Takip";
            this.tpOduncTakip.UseVisualStyleBackColor = true;
            // 
            // dgvOduncTakip
            // 
            this.dgvOduncTakip.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOduncTakip.Location = new System.Drawing.Point(21, 18);
            this.dgvOduncTakip.Name = "dgvOduncTakip";
            this.dgvOduncTakip.RowHeadersWidth = 51;
            this.dgvOduncTakip.RowTemplate.Height = 24;
            this.dgvOduncTakip.Size = new System.Drawing.Size(739, 350);
            this.dgvOduncTakip.TabIndex = 20;
            // 
            // FrmOgrenci
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(815, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "FrmOgrenci";
            this.Text = "FrmOgrenci";
            this.Load += new System.EventHandler(this.FrmOgrenci_Load);
            this.tabControl1.ResumeLayout(false);
            this.tpKitapArama.ResumeLayout(false);
            this.tpKitapArama.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitapListesi)).EndInit();
            this.tpOduncTakip.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOduncTakip)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tpOduncTakip;
        private System.Windows.Forms.TabPage tpKitapArama;
        private System.Windows.Forms.DataGridView dgvOduncTakip;
        private System.Windows.Forms.DataGridView dgvKitapListesi;
        private System.Windows.Forms.Button btnOduncTalep;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.ComboBox txtFiltreKategori;
        private System.Windows.Forms.TextBox txtHizliAra;
        private System.Windows.Forms.ComboBox txtFiltreYayinYili;
        private System.Windows.Forms.ComboBox txtFiltreYazar;
        private System.Windows.Forms.Button btnCikisYap;
    }
}