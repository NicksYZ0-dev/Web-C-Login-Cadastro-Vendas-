using ProgramaçãoWeb.Models;
using ProgramaçãoWeb.Services;
using System;
using System.Windows.Forms;

namespace ProgramaçãoWeb
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private async void btnEntrar_Click(object sender, EventArgs e)
        {
            btnEntrar.Enabled = false;
            try
            {
                Usuario user = new Usuario { Login = txtUsuario.Text, Senha = txtSenha.Text };
                AutenticacaoService auth = new AutenticacaoService();
                var resultado = await auth.ValidarLoginComDetalhes(user);

                if (resultado != null && resultado.Sucesso)
                {
                    // Pegamos o que vem do 'redirect' do Aluno 2
                    string destino = resultado.Redirect?.ToLower();

                    if (resultado.Redirect == "cadastrar_produtos")
                    {
                        Form2 tela = new Form2();
                        this.Hide();
                        tela.ShowDialog();
                        this.Close();
                    }
                    else
                    {
                        // Caso o Aluno 2 mude o nome da tela lá no Node.js
                        MessageBox.Show("Acesso liberado, mas o destino recebido foi: " + destino);
                    }
                }
                else
                {
                    MessageBox.Show(resultado?.Mensagem ?? "Login inválido.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro de conexão: " + ex.Message);
            }
            btnEntrar.Enabled = true;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void btnGit_Click(object sender, EventArgs e)
        {
            try
            {
                string url = "https://github.com/NicksYZ0-dev"; // Coloque seu link real aqui

                // O C# precisa disso para entender que é um site e não um arquivo local
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível abrir o navegador: " + ex.Message);
            }
        }
    }
}