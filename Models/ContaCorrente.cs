using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace aula_13_05
{
    public class ContaCorrente
    {
        public int Numero { get; set; }
        private decimal Saldo { get; set; }

        public void Depositar(decimal valor)
        {
            Saldo += valor;
        }

        public void Sacar(decimal valor)
        {
            Saldo -= valor;
        }
        public void apresentar()
        {
            Console.WriteLine($"Número da conta: {Numero}, Saldo: {Saldo}");
        }
    }
}