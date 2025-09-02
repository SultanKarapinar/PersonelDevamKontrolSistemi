
using System.Windows.Forms;

namespace PersonelDevamKontrolSistemi
{
    public partial class anasayfa : Form
    {
        public anasayfa()
        {
            InitializeComponent();
        }



        private void anasayfa_Load(object sender, EventArgs e)
        {
            PersonelService service = new PersonelService();
            var personeller = service.GetAll();

            comboBoxPersonel.DataSource = personeller;
            comboBoxPersonel.DisplayMember = "Ad";
            comboBoxPersonel.ValueMember = "ID";

            // Servisten personel listesini çek
            //var personeller = new PersonelService().GetAll();

            // DataGridView'e baðla
            dataGridViewGunluk.AutoGenerateColumns = true; // kolonlarý otomatik oluþtur
            dataGridViewGunluk.DataSource = personeller;
        }


        private void btnRaporla_Click(object sender, EventArgs e)
        {
            int pid = (int)comboBoxPersonel.SelectedValue;
            DateTime bas = dateTimePickerBas.Value;
            DateTime bit = dateTimePickerBit.Value;

            var kayitService = new KayitService();

            // Günlük kayýtlar
            var gunluk = kayitService.GunlukCalisma(pid, bas);
            dataGridViewGunluk.DataSource = gunluk;

            // Toplam çalýþma
            double toplam = kayitService.ToplamCalisma(pid, bas, bit);
            lblToplam.Text = $"Toplam Çalýþma: {toplam:F2} saat";

            // Devamsýzlýk
            var devamsizlik = kayitService.Devamsizlik(pid, bas, bit);
            listBoxDevamsizlik.Items.Clear();
            foreach (var d in devamsizlik) listBoxDevamsizlik.Items.Add(d.ToShortDateString());

            // Departman bazlý
            var depCalisma = kayitService.DepartmanCalisma(bas, bit);
            listBoxDepartman.Items.Clear();
            foreach (var kv in depCalisma)
                listBoxDepartman.Items.Add($"{kv.Key}: {kv.Value:F2} saat");
        }

        
    }
}

