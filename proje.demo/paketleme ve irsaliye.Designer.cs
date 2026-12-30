namespace proje.demo
{
    partial class paketleme_ve_irsaliye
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(paketleme_ve_irsaliye));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtSiparisNo = new System.Windows.Forms.TextBox();
            this.txtMusteri = new System.Windows.Forms.TextBox();
            this.clbUrunler = new System.Windows.Forms.CheckedListBox();
            this.label4 = new System.Windows.Forms.Label();
            this.rtbIrsaliye = new System.Windows.Forms.RichTextBox();
            this.btnKapat = new System.Windows.Forms.Button();
            this.btnPaketle = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.LightGray;
            this.label1.Font = new System.Drawing.Font("Old Antic Outline", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label1.Location = new System.Drawing.Point(27, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(151, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "SİPARİŞ NO:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.LightGray;
            this.label2.Font = new System.Drawing.Font("Old Antic Outline", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label2.Location = new System.Drawing.Point(27, 102);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(126, 31);
            this.label2.TabIndex = 1;
            this.label2.Text = "MÜŞTERİ:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.LightGray;
            this.label3.Font = new System.Drawing.Font("Old Antic Outline", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label3.Location = new System.Drawing.Point(28, 181);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(328, 31);
            this.label3.TabIndex = 2;
            this.label3.Text = "PAKETLENECEK ÜRÜNLER:";
            // 
            // txtSiparisNo
            // 
            this.txtSiparisNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSiparisNo.Location = new System.Drawing.Point(24, 61);
            this.txtSiparisNo.Name = "txtSiparisNo";
            this.txtSiparisNo.ReadOnly = true;
            this.txtSiparisNo.Size = new System.Drawing.Size(260, 27);
            this.txtSiparisNo.TabIndex = 3;
            // 
            // txtMusteri
            // 
            this.txtMusteri.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtMusteri.Location = new System.Drawing.Point(24, 136);
            this.txtMusteri.Name = "txtMusteri";
            this.txtMusteri.ReadOnly = true;
            this.txtMusteri.Size = new System.Drawing.Size(260, 27);
            this.txtMusteri.TabIndex = 4;
            // 
            // clbUrunler
            // 
            this.clbUrunler.CheckOnClick = true;
            this.clbUrunler.FormattingEnabled = true;
            this.clbUrunler.Location = new System.Drawing.Point(24, 215);
            this.clbUrunler.Name = "clbUrunler";
            this.clbUrunler.Size = new System.Drawing.Size(260, 174);
            this.clbUrunler.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.LightGray;
            this.label4.Font = new System.Drawing.Font("Old Antic Outline", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label4.Location = new System.Drawing.Point(406, 31);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(245, 31);
            this.label4.TabIndex = 6;
            this.label4.Text = "İRSALİYE ÖNİZLEME";
            // 
            // rtbIrsaliye
            // 
            this.rtbIrsaliye.Font = new System.Drawing.Font("Consolas", 7.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rtbIrsaliye.Location = new System.Drawing.Point(409, 65);
            this.rtbIrsaliye.Name = "rtbIrsaliye";
            this.rtbIrsaliye.ReadOnly = true;
            this.rtbIrsaliye.Size = new System.Drawing.Size(301, 318);
            this.rtbIrsaliye.TabIndex = 7;
            this.rtbIrsaliye.Text = "";
            // 
            // btnKapat
            // 
            this.btnKapat.BackColor = System.Drawing.Color.DarkGray;
            this.btnKapat.Font = new System.Drawing.Font("Old Antic Outline", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.btnKapat.Location = new System.Drawing.Point(412, 399);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(109, 38);
            this.btnKapat.TabIndex = 8;
            this.btnKapat.Text = "KAPAT";
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // btnPaketle
            // 
            this.btnPaketle.BackColor = System.Drawing.Color.DarkGray;
            this.btnPaketle.Font = new System.Drawing.Font("Old Antic Outline", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.btnPaketle.Location = new System.Drawing.Point(562, 400);
            this.btnPaketle.Name = "btnPaketle";
            this.btnPaketle.Size = new System.Drawing.Size(148, 38);
            this.btnPaketle.TabIndex = 9;
            this.btnPaketle.Text = "PAKETLE";
            this.btnPaketle.UseVisualStyleBackColor = false;
            this.btnPaketle.Click += new System.EventHandler(this.btnPaketle_Click);
            // 
            // paketleme_ve_irsaliye
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnPaketle);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.rtbIrsaliye);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.clbUrunler);
            this.Controls.Add(this.txtMusteri);
            this.Controls.Add(this.txtSiparisNo);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.Name = "paketleme_ve_irsaliye";
            this.Text = "paketleme_ve_irsaliye";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtSiparisNo;
        private System.Windows.Forms.TextBox txtMusteri;
        private System.Windows.Forms.CheckedListBox clbUrunler;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RichTextBox rtbIrsaliye;
        private System.Windows.Forms.Button btnKapat;
        private System.Windows.Forms.Button btnPaketle;
    }
}