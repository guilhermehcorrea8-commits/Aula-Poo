using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace aula_13_05
{
    public class Livro
    {
        public string Titulo { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;

        public bool Disponivel { get; set; } = true;

        public void Emprestar()
        {
            if (Disponivel)
            {
                Disponivel = false;
                Console.WriteLine($"O livro '{Titulo}' foi emprestado.");
            }
            else
            {
                Console.WriteLine($"O livro '{Titulo}' não está disponível para empréstimo.");
            }
        }
        public void Devolver()
        {
            if (!Disponivel)
            {
                Disponivel = true;
                Console.WriteLine($"O livro '{Titulo}' foi devolvido.");
            }
            else
            {
                Console.WriteLine($"O livro '{Titulo}' já está disponível.");
            }
        }

        public void ExibirDados()
        {
            Console.WriteLine($"Título: {Titulo}");
            Console.WriteLine($"Autor: {Autor}");
            Console.WriteLine($"Disponível: {(Disponivel ? "Sim" : "Não")}");
        }
    }
}