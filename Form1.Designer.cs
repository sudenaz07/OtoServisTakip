namespace OtoServisTakip
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            txtPlaka = new TextBox();
            label2 = new Label();
            cmbAracTuru = new ComboBox();
            label3 = new Label();
            txtAriza = new TextBox();
            btnKabulEt = new Button();
            label4 = new Label();
            lstLiftSirasi = new ListBox();
            btnLifteAl = new Button();
            label5 = new Label();
            lstGecmis = new ListBox();
            btnGeriAl = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 31);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(86, 25);
            label1.TabIndex = 12;
            label1.Text = "Plaka No:";
            // 
            // txtPlaka
            // 
            txtPlaka.Location = new Point(31, 62);
            txtPlaka.Margin = new Padding(4);
            txtPlaka.Name = "txtPlaka";
            txtPlaka.Size = new Size(224, 31);
            txtPlaka.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(31, 119);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(91, 25);
            label2.TabIndex = 10;
            label2.Text = "Araç Türü:";
            // 
            // cmbAracTuru
            // 
            cmbAracTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAracTuru.FormattingEnabled = true;
            cmbAracTuru.Location = new Point(31, 150);
            cmbAracTuru.Margin = new Padding(4);
            cmbAracTuru.Name = "cmbAracTuru";
            cmbAracTuru.Size = new Size(224, 33);
            cmbAracTuru.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(31, 206);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(55, 25);
            label3.TabIndex = 8;
            label3.Text = "Arıza:";
            // 
            // txtAriza
            // 
            txtAriza.Location = new Point(31, 238);
            txtAriza.Margin = new Padding(4);
            txtAriza.Name = "txtAriza";
            txtAriza.Size = new Size(224, 31);
            txtAriza.TabIndex = 7;
            // 
            // btnKabulEt
            // 
            btnKabulEt.Location = new Point(31, 556);
            btnKabulEt.Margin = new Padding(4);
            btnKabulEt.Name = "btnKabulEt";
            btnKabulEt.Size = new Size(225, 50);
            btnKabulEt.TabIndex = 6;
            btnKabulEt.Text = "Servise Kabul Et";
            btnKabulEt.UseVisualStyleBackColor = true;
            btnKabulEt.Click += btnKabulEt_Click_1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(492, 9);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(153, 25);
            label4.TabIndex = 5;
            label4.Text = "Lift Bekleme Sırası";
            // 
            // lstLiftSirasi
            // 
            lstLiftSirasi.FormattingEnabled = true;
            lstLiftSirasi.HorizontalScrollbar = true;
            lstLiftSirasi.Location = new Point(413, 42);
            lstLiftSirasi.Margin = new Padding(4);
            lstLiftSirasi.Name = "lstLiftSirasi";
            lstLiftSirasi.Size = new Size(369, 404);
            lstLiftSirasi.TabIndex = 4;
            // 
            // btnLifteAl
            // 
            btnLifteAl.Location = new Point(470, 556);
            btnLifteAl.Margin = new Padding(4);
            btnLifteAl.Name = "btnLifteAl";
            btnLifteAl.Size = new Size(312, 50);
            btnLifteAl.TabIndex = 3;
            btnLifteAl.Text = "Sıradaki Aracı Lifte Al";
            btnLifteAl.UseVisualStyleBackColor = true;
            btnLifteAl.Click += btnLifteAl_Click_1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(929, 9);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(177, 25);
            label5.TabIndex = 2;
            label5.Text = "Tamamlanan İşlemler";
            // 
            // lstGecmis
            // 
            lstGecmis.FormattingEnabled = true;
            lstGecmis.HorizontalScrollbar = true;
            lstGecmis.Location = new Point(871, 31);
            lstGecmis.Margin = new Padding(4);
            lstGecmis.Name = "lstGecmis";
            lstGecmis.Size = new Size(354, 429);
            lstGecmis.TabIndex = 1;
            // 
            // btnGeriAl
            // 
            btnGeriAl.Location = new Point(895, 556);
            btnGeriAl.Margin = new Padding(4);
            btnGeriAl.Name = "btnGeriAl";
            btnGeriAl.Size = new Size(312, 50);
            btnGeriAl.TabIndex = 0;
            btnGeriAl.Text = "Son İşlemi Geri Al";
            btnGeriAl.UseVisualStyleBackColor = true;
            btnGeriAl.Click += btnGeriAl_Click_1;
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1305, 680);
            Controls.Add(btnGeriAl);
            Controls.Add(lstGecmis);
            Controls.Add(label5);
            Controls.Add(btnLifteAl);
            Controls.Add(lstLiftSirasi);
            Controls.Add(label4);
            Controls.Add(btnKabulEt);
            Controls.Add(txtAriza);
            Controls.Add(label3);
            Controls.Add(cmbAracTuru);
            Controls.Add(label2);
            Controls.Add(txtPlaka);
            Controls.Add(label1);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Oto Servis ve Araç Bakım Takip Sistemi";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtPlaka;
        private Label label2;
        private ComboBox cmbAracTuru;
        private Label label3;
        private TextBox txtAriza;
        private Button btnKabulEt;
        private Label label4;
        private ListBox lstLiftSirasi;
        private Button btnLifteAl;
        private Label label5;
        private ListBox lstGecmis;
        private Button btnGeriAl;
    }
}