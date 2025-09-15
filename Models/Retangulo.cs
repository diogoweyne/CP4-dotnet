using GeoMasterAPI.Interfaces;

namespace GeoMasterAPI.Models
{
    public class Retangulo : ICalculos2D
    {
        public double Largura { get; set; }
        public double Altura { get; set; }

        public double CalcularArea() => Largura * Altura;
        public double CalcularPerimetro() => 2 * (Largura + Altura);
    }
}
