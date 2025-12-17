using System;

namespace APIPaschoalotto.Models
{
    public class Produto
    {
        public Guid Id { get; init; }

        public string Nome { get; set; }

        public string? Descricao { get ; set; }

        public decimal Preco { get; set; }

        public int QtdEstoque { get; set; }

        public Produto(string nome, string descricao, decimal preco, int qtd)
        {
            Nome = nome;
            Descricao = descricao;
            Preco = preco;
            QtdEstoque = qtd;
        }


    }
}
