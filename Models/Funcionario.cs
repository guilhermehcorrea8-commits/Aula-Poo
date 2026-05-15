using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace aula_13_05
{
    public class Funcionario
    {
        public string Nome { get; set; } = string.Empty;
        public double Salario { get; set; }

        public double Salarioporcentagem(double percentual)
        {
            return Salario + (Salario * percentual / 100);
        }
        public void ExibirDados()
        {
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"Salário: {Salario:C}");
        }
    }
}