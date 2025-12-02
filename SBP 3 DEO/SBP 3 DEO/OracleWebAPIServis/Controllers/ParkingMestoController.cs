using Microsoft.AspNetCore.Mvc;
using ParkingGarazaLibrary;
using ParkingGarazaLibrary.DTOS;

namespace OracleWebAPIServis.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ParkingMestoController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSvaParkingMesta")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult VratiSvaParkingMesta()
        {
            (bool isError, var parking_mesta, string? error) = DTOManager.GetParkingMestaInfo();

            if (isError)
            {
                return BadRequest(error);
            }

            return Ok(parking_mesta);
        }

        [HttpGet]
        [Route("VratiSvaSlobodnaParkingMesta")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult VratiSvaSlobodnaParkingMesta()
        {
            (bool isError, var parking_mesta, string? error) = DTOManager.GetSlobodnaParkingMestaInfo();

            if (isError)
            {
                return BadRequest(error);
            }

            if (parking_mesta == null)
            {
                return Ok("Nema slobodnih parking mesta");
            }

            return Ok(parking_mesta);
        }

        [HttpGet]
        [Route("VratiParkingMesto/{id}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VratiParkingMesto(int id)
        {
            (bool isError, var parking_mesto, string? error) = await DTOManager.GetParkingMestoPregledAsync(id);
            if (isError)
            {
                return BadRequest(error);
            }

            return Ok(parking_mesto);
        }

        [HttpPost]
        [Route("DodajParkingMesto/{sprat}/{kategorija}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DodajParkingMesto([FromRoute] int sprat, string kategorija)
        {
            var data = await DTOManager.DodajParkingMestoAsync(sprat,kategorija);

            if (data.IsError)
            {
                return BadRequest(data.Error);
            }

            return Ok($"Uspešno dodato parking mesto.");
        }

        [HttpPut]
        [Route("AzurirajParkingMesto/{pmID}/{kategorija}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AzurirajParkingMesto([FromRoute] int pmID, string kategorija)
        {
            (bool isError, bool parkingmesto, string? error) = await DTOManager.AzurirajParkingMestoAsync(pmID,kategorija);

            if (isError)
            {
                return BadRequest(error);
            }

            if (!parkingmesto)
            {
                return BadRequest("Parking mesto nije validno.");
            }

            return Ok($"Uspešno ažurirano parking mesto sa ID-em: {pmID}, na Kategoriju: {kategorija}");
        }

        [HttpDelete]
        [Route("IzbrisiParkingMesto/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> IzbrisiParkingMesto(int id)
        {
            var data = await DTOManager.ObrisiParkingMestoAsync(id);

            if (data.IsError)
            {
                return BadRequest(data.Error);
            }

            return Ok($"Uspešno obrisano parking mesto sa ID-em: {id}");
        }
    }
}
