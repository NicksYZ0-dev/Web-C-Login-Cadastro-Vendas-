using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProgramaçãoWeb
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnImagem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Imagens|*.jpg;*.png;*.jpeg";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    panelImagem.BackgroundImage = Image.FromFile(ofd.FileName);
                    panelImagem.BackgroundImageLayout = ImageLayout.Zoom;
                }
            }
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProduto.Text)) return;
            MessageBox.Show("Produto enviado para o banco de dados!", "Sucesso");
            btnLimpar_Click(sender, e);
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtCodigo.Clear(); txtProduto.Clear(); txtPreco.Clear(); txtEstoque.Clear();
            panelImagem.BackgroundImage = null;
            txtProduto.Focus();
        }

        private void btnVendas_Click(object sender, EventArgs e)
        {
            new Form3().Show();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Sair?", "Confirmação", MessageBoxButtons.YesNo) == DialogResult.Yes)
                this.Close();
        }
    }
}