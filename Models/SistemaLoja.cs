using System;
using System.Collections.Generic;

namespace aula_13_05.Models
{
    public class Produto
    {
        public string Nome { get; set; } = string.Empty;
        public double Preco { get; set; }
        public int Quantidade { get; set; }

        public void AdicionarEstoque(int quantidade)
        {
            Quantidade += quantidade;
        }

        public void RemoverEstoque(int quantidade)
        {
            Quantidade -= quantidade;
        }

        public override string ToString()
        {
            return $"Nome: {Nome} | Preço: R$ {Preco:F2} | Quantidade: {Quantidade}";
        }
    }

    public class SistemaLoja
    {
        public string NomeLoja { get; set; } = string.Empty;

        public List<Produto> Produtos { get; set; } = new List<Produto>();

        public void CadastrarProduto(Produto produto)
        {
            Produtos.Add(produto);
        }
        public void MostrarProdutos()
        {
            Console.WriteLine($"\nProdutos da loja {NomeLoja}:");

            foreach (Produto produto in Produtos)
            {
                Console.WriteLine(produto);
            }
        }
    }
}