using GeoMasterAPI.Interfaces;

namespace GeoMasterAPI.Models
{
    public class Circulo : ICalculos2D
    {
        public double Raio { get; set; }

        public double CalcularArea() => Math.PI * Math.Pow(Raio, 2);
        public double CalcularPerimetro() => 2 * Math.PI * Raio;
    }
}
