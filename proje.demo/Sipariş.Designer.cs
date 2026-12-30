namespace proje.demo
{
    partial class Sipariş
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sipariş));
            this.grpYeniSiparis = new System.Windows.Forms.GroupBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.nudMiktar = new System.Windows.Forms.NumericUpDown();
            this.cmbOncelik = new System.Windows.Forms.ComboBox();
            this.cmbUrun = new System.Windows.Forms.ComboBox();
            this.txtMusteri = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvSiparisler = new System.Windows.Forms.DataGridView();
            this.btnSevkiyataGec = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.grpYeniSiparis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMiktar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiparisler)).BeginInit();
            this.SuspendLayout();
            // 
            // grpYeniSiparis
            // 
            this.grpYeniSiparis.BackColor = System.Drawing.Color.Transparent;
            this.grpYeniSiparis.Controls.Add(this.btnEkle);
            this.grpYeniSiparis.Controls.Add(this.nudMiktar);
            this.grpYeniSiparis.Controls.Add(this.cmbOncelik);
            this.grpYeniSiparis.Controls.Add(this.cmbUrun);
            this.grpYeniSiparis.Controls.Add(this.txtMusteri);
            this.grpYeniSiparis.Controls.Add(this.label4);
            this.grpYeniSiparis.Controls.Add(this.label3);
            this.grpYeniSiparis.Controls.Add(this.label2);
            this.grpYeniSiparis.Controls.Add(this.label1);
            this.grpYeniSiparis.Location = new System.Drawing.Point(23, 39);
            this.grpYeniSiparis.Name = "grpYeniSiparis";
            this.grpYeniSiparis.Size = new System.Drawing.Size(918, 186);
            this.grpYeniSiparis.TabIndex = 0;
            this.grpYeniSiparis.TabStop = false;
            // 
            // btnEkle
            // 
            this.btnEkle.BackColor = System.Drawing.Color.DarkGray;
            this.btnEkle.Font = new System.Drawing.Font("Old Antic Outline", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.btnEkle.Location = new System.Drawing.Point(768, 70);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(109, 67);
            this.btnEkle.TabIndex = 8;
            this.btnEkle.Text = "EKLE";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // nudMiktar
            // 
            this.nudMiktar.Location = new System.Drawing.Point(351, 97);
            this.nudMiktar.Name = "nudMiktar";
            this.nudMiktar.Size = new System.Drawing.Size(147, 22);
            this.nudMiktar.TabIndex = 7;
            // 
            // cmbOncelik
            // 
            this.cmbOncelik.FormattingEnabled = true;
            this.cmbOncelik.Location = new System.Drawing.Point(540, 96);
            this.cmbOncelik.Name = "cmbOncelik";
            this.cmbOncelik.Size = new System.Drawing.Size(210, 24);
            this.cmbOncelik.TabIndex = 6;
            // 
            // cmbUrun
            // 
            this.cmbUrun.FormattingEnabled = true;
            this.cmbUrun.Location = new System.Drawing.Point(191, 95);
            this.cmbUrun.Name = "cmbUrun";
            this.cmbUrun.Size = new System.Drawing.Size(109, 24);
            this.cmbUrun.TabIndex = 5;
            // 
            // txtMusteri
            // 
            this.txtMusteri.Location = new System.Drawing.Point(28, 98);
            this.txtMusteri.Name = "txtMusteri";
            this.txtMusteri.Size = new System.Drawing.Size(119, 22);
            this.txtMusteri.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.LightGray;
            this.label4.Font = new System.Drawing.Font("Old Antic Outline", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label4.Location = new System.Drawing.Point(534, 56);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(228, 31);
            this.label4.TabIndex = 3;
            this.label4.Text = "ÖNCELİK DURUMU";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.LightGray;
            this.label3.Font = new System.Drawing.Font("Old Antic Outline", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label3.Location = new System.Drawing.Point(345, 56);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(161, 31);
            this.label3.TabIndex = 2;
            this.label3.Text = "ÜRÜN ADETİ ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.LightGray;
            this.label2.Font = new System.Drawing.Font("Old Antic Outline", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label2.Location = new System.Drawing.Point(194, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 31);
            this.label2.TabIndex = 1;
            this.label2.Text = "ÜRÜN";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.LightGray;
            this.label1.Font = new System.Drawing.Font("Old Antic Outline", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label1.Location = new System.Drawing.Point(22, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "MÜŞTERİ";
            // 
            // dgvSiparisler
            // 
            this.dgvSiparisler.AllowUserToAddRows = false;
            this.dgvSiparisler.BackgroundColor = System.Drawing.Color.LightGray;
            this.dgvSiparisler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSiparisler.Location = new System.Drawing.Point(23, 255);
            this.dgvSiparisler.MultiSelect = false;
            this.dgvSiparisler.Name = "dgvSiparisler";
            this.dgvSiparisler.ReadOnly = true;
            this.dgvSiparisler.RowHeadersWidth = 51;
            this.dgvSiparisler.RowTemplate.Height = 24;
            this.dgvSiparisler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSiparisler.Size = new System.Drawing.Size(886, 261);
            this.dgvSiparisler.TabIndex = 1;
            // 
            // btnSevkiyataGec
            // 
            this.btnSevkiyataGec.BackColor = System.Drawing.Color.DarkGray;
            this.btnSevkiyataGec.Font = new System.Drawing.Font("Old Antic Outline", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.btnSevkiyataGec.Location = new System.Drawing.Point(23, 555);
            this.btnSevkiyataGec.Name = "btnSevkiyataGec";
            this.btnSevkiyataGec.Size = new System.Drawing.Size(303, 37);
            this.btnSevkiyataGec.TabIndex = 2;
            this.btnSevkiyataGec.Text = "SEVKİYATA GEÇ";
            this.btnSevkiyataGec.UseVisualStyleBackColor = false;
            this.btnSevkiyataGec.Click += new System.EventHandler(this.btnSevkiyataGec_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.DarkGray;
            this.btnSil.Font = new System.Drawing.Font("Old Antic Outline", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.btnSil.Location = new System.Drawing.Point(749, 555);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(151, 37);
            this.btnSil.TabIndex = 3;
            this.btnSil.Text = "SİL";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // Sipariş
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(953, 682);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnSevkiyataGec);
            this.Controls.Add(this.dgvSiparisler);
            this.Controls.Add(this.grpYeniSiparis);
            this.DoubleBuffered = true;
            this.Name = "Sipariş";
            this.Text = "Sipariş";
            this.grpYeniSiparis.ResumeLayout(false);
            this.grpYeniSiparis.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMiktar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiparisler)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpYeniSiparis;
        private System.Windows.Forms.TextBox txtMusteri;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.NumericUpDown nudMiktar;
        private System.Windows.Forms.ComboBox cmbOncelik;
        private System.Windows.Forms.ComboBox cmbUrun;
        private System.Windows.Forms.DataGridView dgvSiparisler;
        private System.Windows.Forms.Button btnSevkiyataGec;
        private System.Windows.Forms.Button btnSil;
    }
}