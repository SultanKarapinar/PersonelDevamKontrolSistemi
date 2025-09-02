namespace PersonelDevamKontrolSistemi
{
    partial class anasayfa
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label4 = new Label();
            comboBoxPersonel = new ComboBox();
            dateTimePickerBas = new DateTimePicker();
            dateTimePickerBit = new DateTimePicker();
            label3 = new Label();
            btnRaporla = new Button();
            label5 = new Label();
            dataGridViewGunluk = new DataGridView();
            label7 = new Label();
            listBoxDevamsizlik = new ListBox();
            label9 = new Label();
            listBoxDepartman = new ListBox();
            lblToplam = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewGunluk).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label1.Location = new Point(218, 9);
            label1.Name = "label1";
            label1.Size = new Size(194, 56);
            label1.TabIndex = 0;
            label1.Text = "PERSONEL DEVAM \r\nKONTROL SİSTEMİ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 101);
            label2.Name = "label2";
            label2.Size = new Size(82, 15);
            label2.TabIndex = 1;
            label2.Text = "Personel Seç : ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 309);
            label4.Name = "label4";
            label4.Size = new Size(35, 15);
            label4.TabIndex = 3;
            label4.Text = "Bitiş :";
            // 
            // comboBoxPersonel
            // 
            comboBoxPersonel.FormattingEnabled = true;
            comboBoxPersonel.Location = new Point(119, 93);
            comboBoxPersonel.Name = "comboBoxPersonel";
            comboBoxPersonel.Size = new Size(198, 23);
            comboBoxPersonel.TabIndex = 4;
            // 
            // dateTimePickerBas
            // 
            dateTimePickerBas.Location = new Point(119, 197);
            dateTimePickerBas.Name = "dateTimePickerBas";
            dateTimePickerBas.Size = new Size(198, 23);
            dateTimePickerBas.TabIndex = 5;
            // 
            // dateTimePickerBit
            // 
            dateTimePickerBit.Location = new Point(119, 301);
            dateTimePickerBit.Name = "dateTimePickerBit";
            dateTimePickerBit.Size = new Size(198, 23);
            dateTimePickerBit.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 205);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 7;
            label3.Text = "Başlangıç :";
            // 
            // btnRaporla
            // 
            btnRaporla.Location = new Point(18, 388);
            btnRaporla.Name = "btnRaporla";
            btnRaporla.Size = new Size(299, 23);
            btnRaporla.TabIndex = 8;
            btnRaporla.Text = "Raporla";
            btnRaporla.UseVisualStyleBackColor = true;
            btnRaporla.Click += btnRaporla_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(383, 65);
            label5.Name = "label5";
            label5.Size = new Size(93, 15);
            label5.TabIndex = 9;
            label5.Text = "Günlük Kayıtlar :";
            // 
            // dataGridViewGunluk
            // 
            dataGridViewGunluk.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewGunluk.Location = new Point(383, 101);
            dataGridViewGunluk.Name = "dataGridViewGunluk";
            dataGridViewGunluk.Size = new Size(309, 89);
            dataGridViewGunluk.TabIndex = 10;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(152, 341);
            label7.Name = "label7";
            label7.Size = new Size(0, 15);
            label7.TabIndex = 12;
            // 
            // listBoxDevamsizlik
            // 
            listBoxDevamsizlik.FormattingEnabled = true;
            listBoxDevamsizlik.ItemHeight = 15;
            listBoxDevamsizlik.Location = new Point(387, 275);
            listBoxDevamsizlik.Name = "listBoxDevamsizlik";
            listBoxDevamsizlik.Size = new Size(120, 64);
            listBoxDevamsizlik.TabIndex = 14;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(387, 361);
            label9.Name = "label9";
            label9.Size = new Size(144, 15);
            label9.TabIndex = 15;
            label9.Text = "Departman Bazlı Çalışma :";
            // 
            // listBoxDepartman
            // 
            listBoxDepartman.FormattingEnabled = true;
            listBoxDepartman.ItemHeight = 15;
            listBoxDepartman.Location = new Point(387, 388);
            listBoxDepartman.Name = "listBoxDepartman";
            listBoxDepartman.Size = new Size(120, 64);
            listBoxDepartman.TabIndex = 16;
            // 
            // lblToplam
            // 
            lblToplam.AutoSize = true;
            lblToplam.Location = new Point(387, 205);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(0, 15);
            lblToplam.TabIndex = 17;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(386, 245);
            label6.Name = "label6";
            label6.Size = new Size(101, 15);
            label6.TabIndex = 18;
            label6.Text = "Devamsız Günler :";
            // 
            // anasayfa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(739, 481);
            Controls.Add(label6);
            Controls.Add(lblToplam);
            Controls.Add(listBoxDepartman);
            Controls.Add(label9);
            Controls.Add(listBoxDevamsizlik);
            Controls.Add(label7);
            Controls.Add(dataGridViewGunluk);
            Controls.Add(label5);
            Controls.Add(btnRaporla);
            Controls.Add(label3);
            Controls.Add(dateTimePickerBit);
            Controls.Add(dateTimePickerBas);
            Controls.Add(comboBoxPersonel);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            ForeColor = SystemColors.MenuText;
            Name = "anasayfa";
            Text = "PERSONEL DEVAM KONTROL SİSTEMİ";
            Load += anasayfa_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewGunluk).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label4;
        private ComboBox comboBoxPersonel;
        private DateTimePicker dateTimePickerBas;
        private DateTimePicker dateTimePickerBit;
        private Label label3;
        private Button btnRaporla;
        private Label label5;
        private DataGridView dataGridViewGunluk;
        private Label label7;
       // private Label label8;
        private ListBox listBoxDevamsizlik;
        private Label label9;
        private ListBox listBoxDepartman;
        private Label lblToplam;
        private Label label6;
    }
}
