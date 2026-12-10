using System;
using DiarioDeBordoDomain.Base;

namespace DiarioDeBordoDomain
{
    public class Registro : BaseEntity<int>


    {
        // Atributos base
        public DateTime Data { get; set; }
        public string Descricao { get; set; }
        public decimal Custo { get; set; }
        public int QuilometragemNoDia { get; set; }

        // Associação com a nova classe Fornecedor
        public Fornecedor Fornecedor { get; set; }

        public Registro() { }

        // Construtor 
        public Registro(DateTime data, string descricao, decimal custo, int quilometragemNoDia, Fornecedor fornecedor)
        {
            //propiedade e parametro
            Data = data;
            Descricao = descricao;
            Custo = custo;
            QuilometragemNoDia = quilometragemNoDia;
            Fornecedor = fornecedor;
        }

        // Método virtual para polimorfismo
        public virtual string ObterResumo()
        {
            string nomeFornecedor = Fornecedor != null ? Fornecedor.Nome : "N/A";
            return $"{Data.ToShortDateString()} - {Descricao} | R$ {Custo:F2} | Local: {nomeFornecedor}"; // $ = interpola a string para misturar texto com a variável total
        }
    }
}