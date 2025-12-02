using Microsoft.AspNetCore.Mvc;
using ParkingGarazaLibrary;
using ParkingGarazaLibrary.DTOS;

namespace OracleWebAPIServis.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class VoziloController : ControllerBase
    {

        [HttpGet]
        [Route("VratiSvaVozila")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult VratiSvaVozila()
        {
            (bool isError, var vozila, string? error) = DTOManager.GetVozilaInfo();

            if (isError)
            {
                return BadRequest(error);
            }

            return Ok(vozila);
        }

        [HttpGet]
        [Route("VratiVozilo/{id}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VratiVozilo(int id)
        {
            (bool isError, var vozilo, string? error) = await DTOManager.GetVoziloAsync(id);
            if (isError)
            {
                return BadRequest(error);
            }

            return Ok(vozilo);
        }

        [HttpPost]
        [Route("DodajVozilo/{Regbr}/{Marka}/{Tip}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DodajVozilo([FromRoute] string Regbr, [FromRoute] string Marka, [FromRoute] string Tip)
        {

            var data = await DTOManager.DodajVoziloAsync(Regbr, Marka, Tip[0]);

            if (data.IsError)
            {
                return BadRequest(data.Error);
            }

            return Ok("Uspešno dodato vozilo.");
        }

        [HttpPut]
        [Route("AzurirajVozilo")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AzurirajVozilo([FromBody] VoziloView v)
        {
            (bool isError, var vozilo, string? error) = await DTOManager.AzurirajVoziloAsync(v);

            if (isError)
            {
                return BadRequest(error);
            }

            if (vozilo == null)
            {
                return BadRequest("Vozilo nije validno.");
            }

            return Ok($"Uspešno ažurirano vozilo sa ID-em: {vozilo.ID}, Marke: {vozilo.Marka}");
        }

        [HttpDelete]
        [Route("IzbrisiVozilo/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> IzbrisiVozilo(int id)
        {
            var data = await DTOManager.ObrisiVoziloAsync(id);

            if (data.IsError)
            {
                return BadRequest(data.Error);
            }

            return Ok($"Uspešno obrisano vozilo sa ID-em: {id}");
        }

    }
}
