using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace aula_13_05
{
    public class Triangulo
    {
        public double Lado1 { get; set; }
        public double Lado2 { get; set; }
        public double Lado3 { get; set; }

        public double CalcularPerimetro()
        {
            return (Lado1 + Lado2 + Lado3) / 2.0;
            
        }

        public double CalcularArea()
        {
            double semiPerimetro = CalcularPerimetro();
            return Math.Sqrt(semiPerimetro * (semiPerimetro - Lado1) * (semiPerimetro - Lado2) * (semiPerimetro - Lado3));
        }
    }
}