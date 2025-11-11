using System;

namespace loginCadastro.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string NomeCompleto { get; set; }
        public string CPF { get; set; }
        public string Celular { get; set; }
        public string Email { get; set; }
        public string Endereco { get; set; }
        public string Status { get; set; } = "Ativo"; // Valor padrão
        public DateTime DataCadastro { get; set; } = DateTime.Now;
    }
}