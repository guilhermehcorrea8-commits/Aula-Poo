using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace aula_13_05
{
    public class Animal
    {
        public string Nome { get; set; } = string.Empty;
        public string Especie { get; set; } = string.Empty;

        public void AnimalSom()
        {
            if (Especie.ToLower() == "cachorro")
            {
                Console.WriteLine($"{Nome} late: Au Au!");
            }
            else if (Especie.ToLower() == "gato")
            {
                Console.WriteLine($"{Nome} mia: Miau!");
            }
            else
            {
                Console.WriteLine($"{Nome} emite um som desconhecido.");
            }
        }

        public void EmitirSom()
        {
            Console.WriteLine($"{Nome} emite um som característico da espécie {Especie}.");
        }

    }
}