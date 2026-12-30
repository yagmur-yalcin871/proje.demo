namespace proje.demo
{
    partial class sevkiyat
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(sevkiyat));
            this.grpYontem = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.rdoLifo = new System.Windows.Forms.RadioButton();
            this.rdoFifo = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvToplama = new System.Windows.Forms.DataGridView();
            this.btnToplandi = new System.Windows.Forms.Button();
            this.btnPaketlemeyeGec = new System.Windows.Forms.Button();
            this.grpYontem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvToplama)).BeginInit();
            this.SuspendLayout();
            // 
            // grpYontem
            // 
            this.grpYontem.BackColor = System.Drawing.Color.Transparent;
            this.grpYontem.Controls.Add(this.button1);
            this.grpYontem.Controls.Add(this.rdoLifo);
            this.grpYontem.Controls.Add(this.rdoFifo);
            this.grpYontem.Controls.Add(this.label1);
            this.grpYontem.Font = new System.Drawing.Font("MV Boli", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpYontem.Location = new System.Drawing.Point(46, 12);
            this.grpYontem.Name = "grpYontem";
            this.grpYontem.Size = new System.Drawing.Size(688, 156);
            this.grpYontem.TabIndex = 0;
            this.grpYontem.TabStop = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.button1.Font = new System.Drawing.Font("Old Antic Outline", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.button1.Location = new System.Drawing.Point(515, 68);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(126, 36);
            this.button1.TabIndex = 3;
            this.button1.Text = "LİSTE OLUŞTUR";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // rdoLifo
            // 
            this.rdoLifo.AutoSize = true;
            this.rdoLifo.BackColor = System.Drawing.Color.LightGray;
            this.rdoLifo.Font = new System.Drawing.Font("Old Antic Outline", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.rdoLifo.Location = new System.Drawing.Point(354, 69);
            this.rdoLifo.Name = "rdoLifo";
            this.rdoLifo.Size = new System.Drawing.Size(88, 35);
            this.rdoLifo.TabIndex = 2;
            this.rdoLifo.TabStop = true;
            this.rdoLifo.Text = "LIFO";
            this.rdoLifo.UseVisualStyleBackColor = false;
            // 
            // rdoFifo
            // 
            this.rdoFifo.AutoSize = true;
            this.rdoFifo.BackColor = System.Drawing.Color.LightGray;
            this.rdoFifo.Font = new System.Drawing.Font("Old Antic Outline", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.rdoFifo.Location = new System.Drawing.Point(259, 69);
            this.rdoFifo.Name = "rdoFifo";
            this.rdoFifo.Size = new System.Drawing.Size(90, 35);
            this.rdoFifo.TabIndex = 1;
            this.rdoFifo.TabStop = true;
            this.rdoFifo.Text = "FIFO";
            this.rdoFifo.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.LightGray;
            this.label1.Font = new System.Drawing.Font("Old Antic Outline", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(6, 71);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(247, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "TOPLAMA YÖNTEMİ:";
            // 
            // dgvToplama
            // 
            this.dgvToplama.BackgroundColor = System.Drawing.Color.LightGray;
            this.dgvToplama.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvToplama.GridColor = System.Drawing.Color.LightGray;
            this.dgvToplama.Location = new System.Drawing.Point(46, 187);
            this.dgvToplama.Name = "dgvToplama";
            this.dgvToplama.RowHeadersWidth = 51;
            this.dgvToplama.RowTemplate.Height = 24;
            this.dgvToplama.Size = new System.Drawing.Size(688, 150);
            this.dgvToplama.TabIndex = 1;
            // 
            // btnToplandi
            // 
            this.btnToplandi.BackColor = System.Drawing.Color.DarkGray;
            this.btnToplandi.Font = new System.Drawing.Font("Old Antic Outline", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.btnToplandi.Location = new System.Drawing.Point(46, 370);
            this.btnToplandi.Name = "btnToplandi";
            this.btnToplandi.Size = new System.Drawing.Size(385, 45);
            this.btnToplandi.TabIndex = 2;
            this.btnToplandi.Text = "SEÇİLENİ TOPLANDI İŞARETLE";
            this.btnToplandi.UseVisualStyleBackColor = false;
            this.btnToplandi.Click += new System.EventHandler(this.btnToplandi_Click);
            // 
            // btnPaketlemeyeGec
            // 
            this.btnPaketlemeyeGec.BackColor = System.Drawing.Color.DarkGray;
            this.btnPaketlemeyeGec.Font = new System.Drawing.Font("Old Antic Outline", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.btnPaketlemeyeGec.Location = new System.Drawing.Point(460, 370);
            this.btnPaketlemeyeGec.Name = "btnPaketlemeyeGec";
            this.btnPaketlemeyeGec.Size = new System.Drawing.Size(274, 45);
            this.btnPaketlemeyeGec.TabIndex = 3;
            this.btnPaketlemeyeGec.Text = "PAKETLEMEYE GEÇ";
            this.btnPaketlemeyeGec.UseVisualStyleBackColor = false;
            this.btnPaketlemeyeGec.Click += new System.EventHandler(this.btnPaketlemeyeGec_Click);
            // 
            // sevkiyat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnPaketlemeyeGec);
            this.Controls.Add(this.btnToplandi);
            this.Controls.Add(this.dgvToplama);
            this.Controls.Add(this.grpYontem);
            this.DoubleBuffered = true;
            this.Name = "sevkiyat";
            this.Text = "Form1";
            this.grpYontem.ResumeLayout(false);
            this.grpYontem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvToplama)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpYontem;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.RadioButton rdoLifo;
        private System.Windows.Forms.RadioButton rdoFifo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvToplama;
        private System.Windows.Forms.Button btnToplandi;
        private System.Windows.Forms.Button btnPaketlemeyeGec;
    }
}