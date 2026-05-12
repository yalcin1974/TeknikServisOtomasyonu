namespace TeknikServisOtomasyonu
{
    partial class FrmAnaMenu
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
            this.btnmüsteri = new System.Windows.Forms.Button();
            this.btnServis = new System.Windows.Forms.Button();
            this.btnOdeme = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblBekleyen = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblKasa = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblTamamlanan = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnmüsteri
            // 
            this.btnmüsteri.BackColor = System.Drawing.Color.LightCyan;
            this.btnmüsteri.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnmüsteri.Location = new System.Drawing.Point(15, 37);
            this.btnmüsteri.Name = "btnmüsteri";
            this.btnmüsteri.Size = new System.Drawing.Size(161, 104);
            this.btnmüsteri.TabIndex = 0;
            this.btnmüsteri.Text = "Müşteri İşlemleri";
            this.btnmüsteri.UseVisualStyleBackColor = false;
            this.btnmüsteri.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnServis
            // 
            this.btnServis.BackColor = System.Drawing.Color.LightCyan;
            this.btnServis.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnServis.Location = new System.Drawing.Point(15, 171);
            this.btnServis.Name = "btnServis";
            this.btnServis.Size = new System.Drawing.Size(164, 104);
            this.btnServis.TabIndex = 1;
            this.btnServis.Text = "Servis İşlemleri";
            this.btnServis.UseVisualStyleBackColor = false;
            this.btnServis.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnOdeme
            // 
            this.btnOdeme.BackColor = System.Drawing.Color.LightCyan;
            this.btnOdeme.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOdeme.Location = new System.Drawing.Point(15, 305);
            this.btnOdeme.Name = "btnOdeme";
            this.btnOdeme.Size = new System.Drawing.Size(164, 105);
            this.btnOdeme.TabIndex = 2;
            this.btnOdeme.Text = "Ödeme İşlemleri";
            this.btnOdeme.UseVisualStyleBackColor = false;
            this.btnOdeme.Click += new System.EventHandler(this.button3_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.AliceBlue;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(324, 208);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(213, 25);
            this.label1.TabIndex = 3;
            this.label1.Text = "Bekleyen Cihaz Sayısı:";
            // 
            // lblBekleyen
            // 
            this.lblBekleyen.AutoSize = true;
            this.lblBekleyen.BackColor = System.Drawing.Color.AliceBlue;
            this.lblBekleyen.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBekleyen.Location = new System.Drawing.Point(605, 208);
            this.lblBekleyen.Name = "lblBekleyen";
            this.lblBekleyen.Size = new System.Drawing.Size(23, 25);
            this.lblBekleyen.TabIndex = 4;
            this.lblBekleyen.Text = "0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.AliceBlue;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(324, 145);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(222, 25);
            this.label2.TabIndex = 5;
            this.label2.Text = "Kasadaki Toplam Tutar:";
            // 
            // lblKasa
            // 
            this.lblKasa.AutoSize = true;
            this.lblKasa.BackColor = System.Drawing.Color.AliceBlue;
            this.lblKasa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKasa.Location = new System.Drawing.Point(605, 145);
            this.lblKasa.Name = "lblKasa";
            this.lblKasa.Size = new System.Drawing.Size(23, 25);
            this.lblKasa.TabIndex = 6;
            this.lblKasa.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.AliceBlue;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(324, 277);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(249, 25);
            this.label3.TabIndex = 7;
            this.label3.Text = "Teslim Edilen Cihaz Sayısı:";
            // 
            // lblTamamlanan
            // 
            this.lblTamamlanan.AutoSize = true;
            this.lblTamamlanan.BackColor = System.Drawing.Color.AliceBlue;
            this.lblTamamlanan.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTamamlanan.Location = new System.Drawing.Point(605, 277);
            this.lblTamamlanan.Name = "lblTamamlanan";
            this.lblTamamlanan.Size = new System.Drawing.Size(23, 25);
            this.lblTamamlanan.TabIndex = 8;
            this.lblTamamlanan.Text = "0";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.panel1.Controls.Add(this.btnmüsteri);
            this.panel1.Controls.Add(this.btnServis);
            this.panel1.Controls.Add(this.btnOdeme);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(189, 450);
            this.panel1.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(321, 57);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(307, 32);
            this.label4.TabIndex = 10;
            this.label4.Text = "- Sistem İstatistikleri -";
            // 
            // FrmAnaMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblTamamlanan);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblKasa);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblBekleyen);
            this.Controls.Add(this.label1);
            this.Name = "FrmAnaMenu";
            this.Text = "FrmAnaMenu";
            this.Load += new System.EventHandler(this.FrmAnaMenu_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnmüsteri;
        private System.Windows.Forms.Button btnServis;
        private System.Windows.Forms.Button btnOdeme;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblBekleyen;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblKasa;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblTamamlanan;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label4;
    }
}