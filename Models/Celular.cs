using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace aula_13_05
{
    public class Celular
    {
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public double Bateria { get; set; }

        public void Apresentar()
        {
            Console.WriteLine($"Marca: {Marca}");
            Console.WriteLine($"Modelo: {Modelo}");
            Console.WriteLine($"Bateria: {Bateria}");
        }
        public void Ligar()
        {
            Console.WriteLine("O celular está ligando...");
        }
        public void Desligar()
        {
            Console.WriteLine("O celular está desligando...");
        }
        public void Carregar()
        {
            Console.WriteLine("O celular está carregando...");
        }
        public void MostrarStatus()
        {
            Console.WriteLine($"Marca: {Marca}");
            Console.WriteLine($"Celular Está: {(Bateria > 0 ? "Ligado" : "Desligado")}");
            Console.WriteLine($"Status da bateria: {Bateria}%");
        }
    }
}