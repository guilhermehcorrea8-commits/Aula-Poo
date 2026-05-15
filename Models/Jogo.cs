using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace aula_13_05
{
    public class Jogo
    {
        public string Nome { get; set; } = string.Empty;
        public string Plataforma { get; set; } = string.Empty;
        public double Pontuacao { get; set; }

        public void Jogar()
        {
            Console.WriteLine($"Jogando {Nome} na plataforma {Plataforma}...");
        }

        public void SalvarProgresso()
        {
            Console.WriteLine("Progresso salvo!");
        }
        public void MostrarPontuacao()
        {
            Console.WriteLine($"Pontuação: {Pontuacao}");
        }
    }

}