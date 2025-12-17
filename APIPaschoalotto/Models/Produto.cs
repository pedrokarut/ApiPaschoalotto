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

        public Produto(string nome, string descricao, decimal preco, int qtdEstoque)
        {
            Id = Guid.NewGuid();
            Nome = nome;
            Descricao = descricao;
            Preco = preco;
            QtdEstoque = qtdEstoque;
        }

        public bool AtualizarProduto(string nome, string descricao, decimal preco, int qtdEstoque)
        {
            if (preco < 0)
                return false;
            if (nome == "")
                return false;
            Nome = nome;
            Descricao = descricao;
            Preco = preco;
            QtdEstoque = qtdEstoque;

            return true;
        }


    }
}
