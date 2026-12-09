using System;
using DiarioDeBordoDomain.Base;

namespace DiarioDeBordoDomain
{
    public class Fornecedor : BaseEntity<int>
    {
        public string Nome { get; set; }
        public string Telefone { get; set; }

        public Fornecedor(string nome, string telefone)
        {
            Nome = nome;
            Telefone = telefone;
        }
        public Fornecedor() { }

        public override string ToString() => Nome;
    }
}