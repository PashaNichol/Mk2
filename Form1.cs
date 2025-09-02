namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            InitializeComponent();
        }

        private void btnHitung_Click(object sender, EventArgs e)
        {
            // Variabel untuk menampung kalori
            int sarapan = 0, siang = 0, malam = 0, cemilan = 0;

            // Coba parsing, kalau kosong atau salah input dianggap 0
            int.TryParse(txtSarapan.Text, out sarapan);
            int.TryParse(txtSiang.Text, out siang);
            int.TryParse(txtMalam.Text, out malam);
            int.TryParse(txtCemilan.Text, out cemilan);

            // Hitung total
            int total = sarapan + siang + malam + cemilan;

            // Tampilkan ke Label
            lblHasil.Text = "Total Kalori Harian: " + total + " kkal";
        }
    }
}
