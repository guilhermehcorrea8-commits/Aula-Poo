using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace aula_13_05
{
    public class Pessoa
    {
        public string Nome { get; set; } = string.Empty;
        public int Idade { get; set; }
        // public Pessoa(string nome, int idade)
        // {
        //     Nome = nome;
        //     Idade = idade;
        // }
        public void apresentar()
        {
            Console.WriteLine($"Olá, Meu Nome é {Nome} e tenho {Idade} anos.");
        }
    }

}