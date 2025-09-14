namespace Exo.WebApi.Models
{
    public class Projeto
    {
        public int Id { get; set; } // Chave primária

        public string NomeProjeto { get; set; }

        public string Area { get; set; }

        public bool Status { get; set; }
    }
}