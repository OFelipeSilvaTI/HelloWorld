namespace HelloWorld
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btEnviar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();

            if (nome.Length != 0)
                MessageBox.Show($"Olá, {nome}!");
       
        }
    }
}
