namespace progetto_giocotavolo
{
    partial class Form2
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.btn_blu = new System.Windows.Forms.Button();
            this.btn_verde = new System.Windows.Forms.Button();
            this.btn_rosso = new System.Windows.Forms.Button();
            this.btn_giallo = new System.Windows.Forms.Button();
            this.btn_inizia = new System.Windows.Forms.Button();
            this.lbl_testo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::progetto_giocotavolo.Properties.Resources.pedina_blu;
            this.pictureBox1.Location = new System.Drawing.Point(40, 62);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(124, 219);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::progetto_giocotavolo.Properties.Resources.pedina_verde;
            this.pictureBox2.Location = new System.Drawing.Point(228, 62);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(133, 219);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::progetto_giocotavolo.Properties.Resources.pedina_rossa;
            this.pictureBox3.Location = new System.Drawing.Point(429, 62);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(117, 219);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 2;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = global::progetto_giocotavolo.Properties.Resources.pedina_gialla;
            this.pictureBox4.Location = new System.Drawing.Point(601, 62);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(131, 219);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 3;
            this.pictureBox4.TabStop = false;
            // 
            // btn_blu
            // 
            this.btn_blu.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_blu.Location = new System.Drawing.Point(60, 301);
            this.btn_blu.Name = "btn_blu";
            this.btn_blu.Size = new System.Drawing.Size(75, 23);
            this.btn_blu.TabIndex = 4;
            this.btn_blu.Text = "BLU";
            this.btn_blu.UseVisualStyleBackColor = true;
            this.btn_blu.Click += new System.EventHandler(this.btn_blu_Click);
            // 
            // btn_verde
            // 
            this.btn_verde.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_verde.Location = new System.Drawing.Point(256, 299);
            this.btn_verde.Name = "btn_verde";
            this.btn_verde.Size = new System.Drawing.Size(75, 25);
            this.btn_verde.TabIndex = 5;
            this.btn_verde.Text = "VERDE";
            this.btn_verde.UseVisualStyleBackColor = true;
            this.btn_verde.Click += new System.EventHandler(this.btn_verde_Click);
            // 
            // btn_rosso
            // 
            this.btn_rosso.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_rosso.Location = new System.Drawing.Point(449, 300);
            this.btn_rosso.Name = "btn_rosso";
            this.btn_rosso.Size = new System.Drawing.Size(75, 23);
            this.btn_rosso.TabIndex = 6;
            this.btn_rosso.Text = "ROSSO";
            this.btn_rosso.UseVisualStyleBackColor = true;
            this.btn_rosso.Click += new System.EventHandler(this.btn_rosso_Click);
            // 
            // btn_giallo
            // 
            this.btn_giallo.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_giallo.Location = new System.Drawing.Point(631, 300);
            this.btn_giallo.Name = "btn_giallo";
            this.btn_giallo.Size = new System.Drawing.Size(75, 23);
            this.btn_giallo.TabIndex = 7;
            this.btn_giallo.Text = "GIALLO";
            this.btn_giallo.UseVisualStyleBackColor = true;
            this.btn_giallo.Click += new System.EventHandler(this.btn_giallo_Click);
            // 
            // btn_inizia
            // 
            this.btn_inizia.BackColor = System.Drawing.Color.Gold;
            this.btn_inizia.Font = new System.Drawing.Font("Liberation Sans", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_inizia.Location = new System.Drawing.Point(291, 350);
            this.btn_inizia.Name = "btn_inizia";
            this.btn_inizia.Size = new System.Drawing.Size(218, 72);
            this.btn_inizia.TabIndex = 8;
            this.btn_inizia.Text = "INIZIA";
            this.btn_inizia.UseVisualStyleBackColor = false;
            this.btn_inizia.Click += new System.EventHandler(this.btn_inizia_Click);
            // 
            // lbl_testo
            // 
            this.lbl_testo.AutoSize = true;
            this.lbl_testo.Font = new System.Drawing.Font("Mongolian Baiti", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_testo.Location = new System.Drawing.Point(275, 9);
            this.lbl_testo.Name = "lbl_testo";
            this.lbl_testo.Size = new System.Drawing.Size(217, 34);
            this.lbl_testo.TabIndex = 9;
            this.lbl_testo.Text = "CHI INIZIA??";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Bisque;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbl_testo);
            this.Controls.Add(this.btn_inizia);
            this.Controls.Add(this.btn_giallo);
            this.Controls.Add(this.btn_rosso);
            this.Controls.Add(this.btn_verde);
            this.Controls.Add(this.btn_blu);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form2";
            this.Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Button btn_blu;
        private System.Windows.Forms.Button btn_verde;
        private System.Windows.Forms.Button btn_rosso;
        private System.Windows.Forms.Button btn_giallo;
        private System.Windows.Forms.Button btn_inizia;
        private System.Windows.Forms.Label lbl_testo;
    }
}