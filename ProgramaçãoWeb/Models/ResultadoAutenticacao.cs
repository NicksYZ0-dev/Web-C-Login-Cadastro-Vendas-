namespace ProgramaçãoWeb.Models
{
    public class ResultadoAutenticacao
    {
        public bool Sucesso { get; set; }
        public string Mensagem { get; set; }

        // Esta linha é a que vai fazer o erro do Form1 sumir!
        public string Perfil { get; set; }
    }
}