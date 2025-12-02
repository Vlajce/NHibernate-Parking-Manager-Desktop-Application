using Microsoft.AspNetCore.Mvc;
using ParkingGarazaLibrary;
using ParkingGarazaLibrary.DTOS;

namespace OracleWebAPIServis.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class VlasnikController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSveVlasnike")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult VratiSveVlasnike()
        {
            (bool isError, var vlasnici, string? error) = DTOManager.GetVlasnikInfo();

            if (isError)
            {
                return BadRequest(error);
            }

            return Ok(vlasnici);
        }

        [HttpGet]
        [Route("VratiVlasnika/{id}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VratiVlasnika(int id)
        {
            (bool isError, var vlasnik, string? error) = await DTOManager.GetVlasnikPregledAsync(id);
            if (isError)
            {
                return BadRequest(error);
            }

            return Ok(vlasnik);
        }

        [HttpPost]
        [Route("DodajVlasnika/{JMBG}/{Ime}/{Prezime}/{DatumRodj}/{voziloID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DodajVlasnika([FromRoute] string JMBG, string Ime, string Prezime, DateTime DatumRodj, int voziloID)
        {
            var data = await DTOManager.DodajVlasnikaAsync(JMBG, Ime, Prezime, DatumRodj, voziloID);

            if (data.IsError)
            {
                return BadRequest(data.Error);
            }

            return Ok($"Uspešno dodat vlasnik.");
        }


        [HttpPut]
        [Route("AzurirajVlasnika")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AzurirajVlasnika([FromBody] VlasnikView v)
        {
            (bool isError, var vlasnik, string? error) = await DTOManager.AzurirajVlasnikaAsync(v);

            if (isError)
            {
                return BadRequest(error);
            }

            if (vlasnik == null)
            {
                return BadRequest("Vlasnik nije validan.");
            }

            return Ok($"Uspešno ažuriran vlasnik sa ID-em: {vlasnik.ID}, koji se zove: {vlasnik.LicnoIme} , {vlasnik.Prezime}");
        }

        [HttpDelete]
        [Route("IzbrisiVlasnika/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> IzbrisiVlasnika(int id)
        {
            var data = await DTOManager.ObrisiVlasnikaAsync(id);

            if (data.IsError)
            {
                return BadRequest(data.Error);
            }

            return Ok($"Uspešno obrisan vlasnik sa ID-em: {id}");
        }
    }
}
