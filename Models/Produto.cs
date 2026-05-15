using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace aula_13_05
{
    public class Produto
    {
        public string Nome { get; set; } = string.Empty;
        public double Preco { get; set; }
        public int Quantidade { get; set; }

        public double CalcularValorTotal()
        {
            return  Quantidade * Preco;
        }

        public void AdicionarEstoque(int quantidade)
        {
            Quantidade += quantidade;
        }

        public void RemoverEstoque(int quantidade)
        {
            if (quantidade <= Quantidade)
            {
                Quantidade -= quantidade;
            }
            else
            {
                Console.WriteLine("Quantidade insuficiente em estoque.");
            }
        }
    }
}