using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace aula_13_05
{
    public class Carro
    {
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public double Velocidade { get; set; }

        public void Acelerar()
        {
            Velocidade += 10;
            Console.WriteLine($"Acelerando... Velocidade atual: {Velocidade} km/h");
        }

        public void Frear()
        {
            Velocidade -= 10;
            Console.WriteLine($"Freando... Velocidade atual: {Velocidade} km/h");
        }
        public void ExibirVelocidade()
        {
            Console.WriteLine($"Marca: {Marca}");
            Console.WriteLine($"Modelo: {Modelo}");
            Console.WriteLine($"Velocidade: {Velocidade} km/h");
        }
    }
}