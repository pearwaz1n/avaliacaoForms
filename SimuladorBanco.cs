namespace simuladorCaixa
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        float debito = 0;
        float credito = 0;
        float total = 0;

        private void btnExpo_Click(object sender, EventArgs e)
        {
            try
            {

                if (txtTotal.Text != "" && txtNome.Text != "")
                {
                    StreamWriter swCSV = new StreamWriter("C:\\Users\\Aluno\\Documents\\Projeto de C#\\" + txtNome.Text + ".csv");
                    swCSV.Write(txtTotal.Text);
                    swCSV.Close();
                    StreamWriter swTXT = new StreamWriter("C:\\Users\\Aluno\\Documents\\Projeto de C#\\" + txtNome.Text + ".txt");
                    swTXT.Write(txtTotal.Text);
                    swTXT.Close();
                    MessageBox.Show("Gerou o arquivo");

                }
                else
                {
                    MessageBox.Show("Preencha o nome do arquivo ou gere um estrato primeiro.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("nao gerou o arquivo. Erro: " + ex.Message);

                throw;
            }
        }

        private void btnGravar_Click(object sender, EventArgs e)
        {
            if (!float.TryParse(txtCre.Text, out credito) && !float.TryParse(txtdeb.Text, out debito)) { MessageBox.Show("Digite um número válido"); return; }
            txtTotal.Text = string.Empty;
            if (txtCre.Text == "" && txtdeb.Text == "")
            {
                MessageBox.Show("Preencha um dos campos");
                return;
            }
            if (txtCre.Text != "")
            {
                if (int.Parse(txtCre.Text) > 0)
                {
                    credito = int.Parse(txtCre.Text);
                    txtCreditos.Text += txtCre.Text + Environment.NewLine;
                }
            }
            else { MessageBox.Show("digite um valor positivo"); return; }
            if (txtdeb.Text != "")
            {
                if (int.Parse(txtdeb.Text) > 0)
                {
                    debito = int.Parse(txtdeb.Text);
                    txtDebitos.Text += txtdeb.Text + Environment.NewLine;
                }
            }
            else { MessageBox.Show("digite um valor positivo"); return; }
            DateTime dataSelecionada = calendar.Value;
            total = credito - debito;
            txtTotal.Text = $"Descrição: {txtDesc.Text}\n\nData: {dataSelecionada}\n\nCrédito: {txtCre.Text}\n\nDébito: {txtdeb.Text}\n\nTotal: {total}";
            txtdeb.Text = string.Empty;
            txtCre.Text = string.Empty;

            return;


        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtCreditos_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click_1(object sender, EventArgs e)
        {

        }
    }
}
