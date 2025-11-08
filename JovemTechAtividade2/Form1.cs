namespace JovemTechAtividade2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Validação simples
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "")
            {
                MessageBox.Show("Preencha valor, taxa (%) e meses.");
                return;
            }

            decimal C, i, t; // C=capital, i=taxa(mensal), t=tempo(meses)

            try
            {
                C = Convert.ToDecimal(textBox1.Text);     // valor do empréstimo
                i = Convert.ToDecimal(textBox2.Text) / 100m; // taxa % -> decimal
                t = Convert.ToDecimal(textBox3.Text);     // meses
            }
            catch
            {
                MessageBox.Show("Valores inválidos. Ex.: 1000 | 5 | 12");
                return;
            }

            // Juros simples: J = C * i * t
            decimal J = C * i * t;
            decimal total = C + J;

            // Saídas formatadas em R$
            textBox4.Text = J.ToString("C2");
            textBox5.Text = total.ToString("C2");
        }
    }
}
