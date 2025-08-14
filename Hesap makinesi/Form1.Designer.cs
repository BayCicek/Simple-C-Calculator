namespace Hesap_makinesi
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.bir = new System.Windows.Forms.Button();
            this.iki = new System.Windows.Forms.Button();
            this.bes = new System.Windows.Forms.Button();
            this.dort = new System.Windows.Forms.Button();
            this.yedi = new System.Windows.Forms.Button();
            this.sekiz = new System.Windows.Forms.Button();
            this.uc = new System.Windows.Forms.Button();
            this.alti = new System.Windows.Forms.Button();
            this.dokuz = new System.Windows.Forms.Button();
            this.toplam = new System.Windows.Forms.Button();
            this.cıkarma = new System.Windows.Forms.Button();
            this.carpma = new System.Windows.Forms.Button();
            this.bolme = new System.Windows.Forms.Button();
            this.ust = new System.Windows.Forms.Button();
            this.sıfır = new System.Windows.Forms.Button();
            this.hesapla = new System.Windows.Forms.Button();
            this.islemlbl = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 40.25F);
            this.textBox1.Location = new System.Drawing.Point(13, 13);
            this.textBox1.Name = "textBox1";
            this.textBox1.ShortcutsEnabled = false;
            this.textBox1.Size = new System.Drawing.Size(318, 68);
            this.textBox1.TabIndex = 0;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // bir
            // 
            this.bir.Location = new System.Drawing.Point(94, 105);
            this.bir.Name = "bir";
            this.bir.Size = new System.Drawing.Size(75, 75);
            this.bir.TabIndex = 1;
            this.bir.Text = "1";
            this.bir.UseVisualStyleBackColor = true;
            this.bir.Click += new System.EventHandler(this.bir_Click);
            // 
            // iki
            // 
            this.iki.Location = new System.Drawing.Point(175, 105);
            this.iki.Name = "iki";
            this.iki.Size = new System.Drawing.Size(75, 75);
            this.iki.TabIndex = 1;
            this.iki.Text = "2";
            this.iki.UseVisualStyleBackColor = true;
            this.iki.Click += new System.EventHandler(this.iki_Click);
            // 
            // bes
            // 
            this.bes.Location = new System.Drawing.Point(175, 186);
            this.bes.Name = "bes";
            this.bes.Size = new System.Drawing.Size(75, 75);
            this.bes.TabIndex = 1;
            this.bes.Text = "5";
            this.bes.UseVisualStyleBackColor = true;
            this.bes.Click += new System.EventHandler(this.bes_Click);
            // 
            // dort
            // 
            this.dort.Location = new System.Drawing.Point(94, 186);
            this.dort.Name = "dort";
            this.dort.Size = new System.Drawing.Size(75, 75);
            this.dort.TabIndex = 1;
            this.dort.Text = "4";
            this.dort.UseVisualStyleBackColor = true;
            this.dort.Click += new System.EventHandler(this.dort_Click);
            // 
            // yedi
            // 
            this.yedi.Location = new System.Drawing.Point(94, 267);
            this.yedi.Name = "yedi";
            this.yedi.Size = new System.Drawing.Size(75, 75);
            this.yedi.TabIndex = 1;
            this.yedi.Text = "7";
            this.yedi.UseVisualStyleBackColor = true;
            this.yedi.Click += new System.EventHandler(this.yedi_Click);
            // 
            // sekiz
            // 
            this.sekiz.Location = new System.Drawing.Point(175, 267);
            this.sekiz.Name = "sekiz";
            this.sekiz.Size = new System.Drawing.Size(75, 75);
            this.sekiz.TabIndex = 1;
            this.sekiz.Text = "8";
            this.sekiz.UseVisualStyleBackColor = true;
            this.sekiz.Click += new System.EventHandler(this.sekiz_Click);
            // 
            // uc
            // 
            this.uc.Location = new System.Drawing.Point(256, 105);
            this.uc.Name = "uc";
            this.uc.Size = new System.Drawing.Size(75, 75);
            this.uc.TabIndex = 1;
            this.uc.Text = "3";
            this.uc.UseVisualStyleBackColor = true;
            this.uc.Click += new System.EventHandler(this.uc_Click);
            // 
            // alti
            // 
            this.alti.Location = new System.Drawing.Point(256, 186);
            this.alti.Name = "alti";
            this.alti.Size = new System.Drawing.Size(75, 75);
            this.alti.TabIndex = 1;
            this.alti.Text = "6";
            this.alti.UseVisualStyleBackColor = true;
            this.alti.Click += new System.EventHandler(this.alti_Click);
            // 
            // dokuz
            // 
            this.dokuz.Location = new System.Drawing.Point(256, 267);
            this.dokuz.Name = "dokuz";
            this.dokuz.Size = new System.Drawing.Size(75, 75);
            this.dokuz.TabIndex = 1;
            this.dokuz.Text = "9";
            this.dokuz.UseVisualStyleBackColor = true;
            this.dokuz.Click += new System.EventHandler(this.dokuz_Click);
            // 
            // toplam
            // 
            this.toplam.Location = new System.Drawing.Point(13, 105);
            this.toplam.Name = "toplam";
            this.toplam.Size = new System.Drawing.Size(75, 75);
            this.toplam.TabIndex = 1;
            this.toplam.Text = "+";
            this.toplam.UseVisualStyleBackColor = true;
            this.toplam.Click += new System.EventHandler(this.toplam_Click);
            // 
            // cıkarma
            // 
            this.cıkarma.Location = new System.Drawing.Point(12, 186);
            this.cıkarma.Name = "cıkarma";
            this.cıkarma.Size = new System.Drawing.Size(75, 75);
            this.cıkarma.TabIndex = 1;
            this.cıkarma.Text = "-";
            this.cıkarma.UseVisualStyleBackColor = true;
            this.cıkarma.Click += new System.EventHandler(this.cıkarma_Click);
            // 
            // carpma
            // 
            this.carpma.Location = new System.Drawing.Point(12, 268);
            this.carpma.Name = "carpma";
            this.carpma.Size = new System.Drawing.Size(75, 75);
            this.carpma.TabIndex = 2;
            this.carpma.Text = "X";
            this.carpma.UseVisualStyleBackColor = true;
            this.carpma.Click += new System.EventHandler(this.carpma_Click);
            // 
            // bolme
            // 
            this.bolme.Location = new System.Drawing.Point(13, 350);
            this.bolme.Name = "bolme";
            this.bolme.Size = new System.Drawing.Size(75, 75);
            this.bolme.TabIndex = 3;
            this.bolme.Text = "/";
            this.bolme.UseVisualStyleBackColor = true;
            this.bolme.Click += new System.EventHandler(this.bolme_Click);
            // 
            // ust
            // 
            this.ust.Location = new System.Drawing.Point(94, 350);
            this.ust.Name = "ust";
            this.ust.Size = new System.Drawing.Size(75, 75);
            this.ust.TabIndex = 4;
            this.ust.Text = "Sıfırla";
            this.ust.UseVisualStyleBackColor = true;
            this.ust.Click += new System.EventHandler(this.ust_Click);
            // 
            // sıfır
            // 
            this.sıfır.Location = new System.Drawing.Point(175, 350);
            this.sıfır.Name = "sıfır";
            this.sıfır.Size = new System.Drawing.Size(75, 73);
            this.sıfır.TabIndex = 5;
            this.sıfır.Text = "0";
            this.sıfır.UseVisualStyleBackColor = true;
            this.sıfır.Click += new System.EventHandler(this.sıfır_Click);
            // 
            // hesapla
            // 
            this.hesapla.Location = new System.Drawing.Point(256, 348);
            this.hesapla.Name = "hesapla";
            this.hesapla.Size = new System.Drawing.Size(75, 75);
            this.hesapla.TabIndex = 1;
            this.hesapla.Text = "Hesapla";
            this.hesapla.UseVisualStyleBackColor = true;
            this.hesapla.Click += new System.EventHandler(this.button7_Click);
            // 
            // islemlbl
            // 
            this.islemlbl.AutoSize = true;
            this.islemlbl.Location = new System.Drawing.Point(289, 23);
            this.islemlbl.Name = "islemlbl";
            this.islemlbl.Size = new System.Drawing.Size(10, 13);
            this.islemlbl.TabIndex = 6;
            this.islemlbl.Text = ".";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(343, 450);
            this.Controls.Add(this.islemlbl);
            this.Controls.Add(this.sıfır);
            this.Controls.Add(this.ust);
            this.Controls.Add(this.bolme);
            this.Controls.Add(this.carpma);
            this.Controls.Add(this.dokuz);
            this.Controls.Add(this.sekiz);
            this.Controls.Add(this.yedi);
            this.Controls.Add(this.hesapla);
            this.Controls.Add(this.cıkarma);
            this.Controls.Add(this.alti);
            this.Controls.Add(this.dort);
            this.Controls.Add(this.uc);
            this.Controls.Add(this.bes);
            this.Controls.Add(this.iki);
            this.Controls.Add(this.bir);
            this.Controls.Add(this.toplam);
            this.Controls.Add(this.textBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button bir;
        private System.Windows.Forms.Button iki;
        private System.Windows.Forms.Button bes;
        private System.Windows.Forms.Button dort;
        private System.Windows.Forms.Button yedi;
        private System.Windows.Forms.Button sekiz;
        private System.Windows.Forms.Button uc;
        private System.Windows.Forms.Button alti;
        private System.Windows.Forms.Button dokuz;
        private System.Windows.Forms.Button toplam;
        private System.Windows.Forms.Button cıkarma;
        private System.Windows.Forms.Button carpma;
        private System.Windows.Forms.Button bolme;
        private System.Windows.Forms.Button ust;
        private System.Windows.Forms.Button sıfır;
        private System.Windows.Forms.Button hesapla;
        private System.Windows.Forms.Label islemlbl;
    }
}

