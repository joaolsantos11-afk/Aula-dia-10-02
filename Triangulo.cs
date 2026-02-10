using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace aula_dia_10._02
{
    public class Triangulo
    {
        public int LadoAx { get; set; }
        public int LadoBx { get; set; }
        public int LadoCx { get; set; }

        public double CalcularAreaX()
        {
            double perimetro = (LadoAx + LadoBx + LadoCx) / 2.0;
            double area = Math.Sqrt(perimetro * (perimetro - LadoAx) * (perimetro - LadoBx) * (perimetro - LadoCx));
            return area;
        }
        
        public int LadoAy { get; set; }
        public int LadoBy { get; set; }
        public int LadoCy { get; set; }

        public double CalcularAreaY()
        {
            double perimetro = (LadoAy + LadoBy + LadoCy) / 2.0;
            double area = Math.Sqrt(perimetro * (perimetro - LadoAy) * (perimetro - LadoBy) * (perimetro - LadoCy));
            return area;
        }
        public void VerificarMaior()
        {
            if (CalcularAreaX() > CalcularAreaY())
            {
                Console.WriteLine("A área do triângulo 1 é maior.");
            }
            else
            {
                Console.WriteLine("A área do triângulo 2 é maior.");
            }
        }
    }
}