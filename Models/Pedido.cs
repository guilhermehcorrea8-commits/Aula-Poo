using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace aula_13_05
{
    public class Pedido
    {
        public int Id { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public double PrecoUnitario { get; set; }

        public double CalcularValorTotal()
        {
            return PrecoUnitario * Quantidade;
        }
    }
}