namespace GestaoWeb.Models
{
    public class Aluno : Base
    {


        public string? AlunoNome { get; set; }

        public string? Telefone { get; set; }

        public string? Email { get; set; }

        public decimal Notas { get; set; }

        



       // public aluno(string? nome, string? telefone, string? email, decimal notas)
       // {
        //    nome = nome;
       //     telefone = telefone;
        //    email = email;
       //     notas = notas;
        //}
    }
}
