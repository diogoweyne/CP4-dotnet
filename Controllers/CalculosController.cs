using GeoMasterAPI.Models;
using GeoMasterAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace GeoMasterAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class CalculosController : ControllerBase
    {
        private readonly ICalculadoraService _service;

        
        public CalculosController(ICalculadoraService service)
        {
            _service = service;
        }

        /// Calcula a área de um círculo
        [HttpPost("area/circulo")]
        public IActionResult CalcularAreaCirculo([FromBody] Circulo circulo)
        {
            if (circulo.Raio <= 0)
                return BadRequest("Erro: o raio deve ser maior que zero.");

            return Ok(_service.CalcularArea(circulo));
        }

        
        /// Calcula a área de um retângulo
        [HttpPost("area/retangulo")]
        public IActionResult CalcularAreaRetangulo([FromBody] Retangulo retangulo)
        {
            if (retangulo.Largura <= 0 || retangulo.Altura <= 0)
                return BadRequest("Erro: largura e altura devem ser maiores que zero.");

            return Ok(_service.CalcularArea(retangulo));
        }

      
        /// Calcula o volume de uma esfera
        [HttpPost("volume/esfera")]
        public IActionResult CalcularVolumeEsfera([FromBody] Esfera esfera)
        {
            if (esfera.Raio <= 0)
                return BadRequest("Erro: o raio deve ser maior que zero.");

            return Ok(_service.CalcularVolume(esfera));
        }
    }
}
