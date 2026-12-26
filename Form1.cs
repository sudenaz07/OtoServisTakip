using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;
namespace OtoServisTakip
{
    public partial class Form1 : Form
    {
        Queue<Arac> liftSirasi = new Queue<Arac>();
        Stack<Arac> tamamlananlar = new Stack<Arac>();

        public Form1()
        {
            InitializeComponent();

            cmbAracTuru.Items.Clear();
            cmbAracTuru.Items.Add("Otomobil");
            cmbAracTuru.Items.Add("Motosiklet");
            cmbAracTuru.Items.Add("Ticari Araç");
            cmbAracTuru.SelectedIndex = 0;

            // 15 adet örnek araç
            liftSirasi.Enqueue(new Otomobil("35 ABC 101", "Periyodik bakım"));
            liftSirasi.Enqueue(new Motosiklet("34 MOT 202", "Zincir ve dişli değişimi"));
            liftSirasi.Enqueue(new TicariArac("06 TIC 303", "Fren balatası değişimi"));
            liftSirasi.Enqueue(new Otomobil("16 BUR 404", "Yağ ve filtre değişimi"));
            liftSirasi.Enqueue(new Otomobil("35 IZM 505", "Klima gazı dolumu"));
            liftSirasi.Enqueue(new Motosiklet("07 ANT 606", "Ön fren hidroliği kontrolü"));
            liftSirasi.Enqueue(new TicariArac("34 IST 707", "Rot balans ayarı"));
            liftSirasi.Enqueue(new Otomobil("01 ADN 808", "Akü değişimi"));
            liftSirasi.Enqueue(new Otomobil("42 KON 909", "Triger seti değişimi"));
            liftSirasi.Enqueue(new Motosiklet("35 EGE 110", "Lastik değişimi"));
            liftSirasi.Enqueue(new TicariArac("27 GAZ 211", "Debriyaj seti kontrolü"));
            liftSirasi.Enqueue(new Otomobil("06 ANK 312", "Buji ve bobin değişimi"));
            liftSirasi.Enqueue(new Otomobil("34 KDK 413", "Far ayarı ve ampul değişimi"));
            liftSirasi.Enqueue(new Motosiklet("16 ULU 514", "Yağ bakımı"));
            liftSirasi.Enqueue(new TicariArac("55 SAM 615", "Amortisör değişimi"));

            ListeleriGuncelle();
        }

        private void ListeleriGuncelle()
        {
            lstLiftSirasi.Items.Clear();
            foreach (var arac in liftSirasi)
                lstLiftSirasi.Items.Add(arac);

            lstGecmis.Items.Clear();
            foreach (var arac in tamamlananlar)
                lstGecmis.Items.Add(arac);
        }

        private void btnKabulEt_Click(object sender, EventArgs e)
        {
            string plaka = txtPlaka.Text.Trim();
            string ariza = txtAriza.Text.Trim();

            if (string.IsNullOrEmpty(plaka) || string.IsNullOrEmpty(ariza))
            {
                MessageBox.Show("Lütfen plaka ve arıza bilgisini doldurun.");
                return;
            }

            Arac yeniArac = cmbAracTuru.SelectedItem.ToString() switch
            {
                "Motosiklet" => new Motosiklet(plaka, ariza),
                "Ticari Araç" => new TicariArac(plaka, ariza),
                _ => new Otomobil(plaka, ariza)
            };

            liftSirasi.Enqueue(yeniArac);
            ListeleriGuncelle();

            txtPlaka.Clear();
            txtAriza.Clear();
            txtPlaka.Focus();
        }

        private void btnLifteAl_Click(object sender, EventArgs e)
        {
            if (liftSirasi.Count == 0)
            {
                MessageBox.Show("Sırada araç yok.");
                return;
            }

            tamamlananlar.Push(liftSirasi.Dequeue());
            ListeleriGuncelle();
        }

        private void btnGeriAl_Click(object sender, EventArgs e)
        {
            if (tamamlananlar.Count == 0)
            {
                MessageBox.Show("Geri alınacak işlem yok.");
                return;
            }

            Arac geriAlinan = tamamlananlar.Pop();
            Queue<Arac> gecici = new Queue<Arac>();
            gecici.Enqueue(geriAlinan);
            foreach (var arac in liftSirasi)
                gecici.Enqueue(arac);

            liftSirasi = gecici;
            ListeleriGuncelle();
        }

        private void btnLifteAl_Click_1(object sender, EventArgs e)
        {
            if (liftSirasi.Count > 0)
            {
                Arac siradaki = liftSirasi.Dequeue();
                tamamlananlar.Push(siradaki);
                DosyayaKaydet($"Lifte Alındı: {siradaki}");
                ListeleriGuncelle();
            }
            else
            {
                MessageBox.Show("Lift sırasında araç yok!");
            }
        }

        private void btnGeriAl_Click_1(object sender, EventArgs e)
        {
            if (tamamlananlar.Count > 0)
            {
                Arac sonArac = tamamlananlar.Pop();
                DosyayaKaydet($"Geri Alındı: {sonArac}");
                // Geri alınan aracı sıranın EN BAŞINA koymak için:
                Queue<Arac> gecici = new Queue<Arac>();
                gecici.Enqueue(sonArac);
                foreach (var a in liftSirasi)
                {
                    gecici.Enqueue(a);
                }
                liftSirasi = gecici;

                ListeleriGuncelle();
            }
            else
            {
                MessageBox.Show("Geri alınacak işlem yok!");
            }
        }

        private void btnKabulEt_Click_1(object sender, EventArgs e)
        {
            string plaka = txtPlaka.Text.Trim();
            string ariza = txtAriza.Text.Trim();
            string tur = cmbAracTuru.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(plaka) || string.IsNullOrEmpty(ariza) || string.IsNullOrEmpty(tur))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!");
                return;
            }

            Arac yeniArac = null;

            if (tur == "Otomobil")
                yeniArac = new Otomobil(plaka, ariza);
            else if (tur == "Motosiklet")
                yeniArac = new Motosiklet(plaka, ariza);
            else if (tur == "Ticari Araç")
                yeniArac = new TicariArac(plaka, ariza);

            if (yeniArac != null)
            {
                liftSirasi.Enqueue(yeniArac);
                DosyayaKaydet($"Sıraya Eklendi: {yeniArac}");
                ListeleriGuncelle();
                txtPlaka.Clear();
                txtAriza.Clear();
                cmbAracTuru.SelectedIndex = -1;
            }
        }
        private void DosyayaKaydet(string islem)
        {
            string masaustuYolu = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string klasorYolu = Path.Combine(masaustuYolu, "ServisKayitlari");
            Directory.CreateDirectory(klasorYolu); // Masaüstünde klasör yoksa oluşturur

            string dosyaYolu = Path.Combine(klasorYolu, "islem_gecmisi.txt");
            string satir = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] {islem}";
            File.AppendAllText(dosyaYolu, satir + Environment.NewLine);

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}