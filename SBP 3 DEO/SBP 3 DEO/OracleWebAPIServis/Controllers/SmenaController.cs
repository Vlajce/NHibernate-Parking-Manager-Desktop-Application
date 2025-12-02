using Microsoft.AspNetCore.Mvc;
using ParkingGarazaLibrary;
using ParkingGarazaLibrary.DTOS;

namespace OracleWebAPIServis.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SmenaController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSveSmene")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult VratiSveSmene()
        {
            (bool isError, var smene, string? error) = DTOManager.GetSmeneInfo();

            if (isError)
            {
                return BadRequest(error);
            }

            return Ok(smene);
        }

        [HttpGet]
        [Route("VratiSveKontrolore")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VratiSveKontrolore()
        {
            (bool isError, var kontrolori, string? error) = await DTOManager.GetKontroloriInfoAsync();

            if (isError)
            {
                return BadRequest(error);
            }

            return Ok(kontrolori);
        }


        [HttpGet]
        [Route("VratiSmenu/{id}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VratiSmenu(int id)
        {
            (bool isError, var smena, string? error) = await DTOManager.GetSmenaAsync(id);
            if (isError)
            {
                return BadRequest(error);
            }

            return Ok(smena);
        }

        [HttpGet]
        [Route("VratiKontroloraSmene/{id}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VratiKontroloraSmene(int id)
        {
            (bool isError, var kontrolor, string? error) = await DTOManager.GetSmenaKontrolorAsync(id);
            if (isError)
            {
                return BadRequest(error);
            }

            return Ok(kontrolor);
        }

        [HttpPost]
        [Route("DodajSmenu")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DodajSmenu([FromBody] SmenaBasicView sb)
        {
            var data = await DTOManager.DodajSmenuAsync(sb);

            if (data.IsError)
            {
                return BadRequest(data.Error);
            }

            return Ok($"Uspešno dodata smena.");
        }

        [HttpPut]
        [Route("AzurirajSmenu")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AzurirajSmenu([FromBody] SmenaBasicView sb)
        {
            (bool isError, var smena, string? error) = await DTOManager.AzurirajSmenuAsync(sb);

            if (isError)
            {
                return BadRequest(error);
            }

            if (smena == null)
            {
                return BadRequest("Smena nije validna.");
            }

            return Ok($"Uspešno ažurirana smena sa ID-em: {smena.IdSmene}, Koja vazi od: {smena.VremeDo} , do {smena.VremeDo} ");
        }

        [HttpDelete]
        [Route("IzbrisiSmenu/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> IzbrisiSmenu(int id)
        {
            var data = await DTOManager.ObrisiSmenuAsync(id);

            if (data.IsError)
            {
                return BadRequest(data.Error);
            }

            return Ok($"Uspešno obrisana smena sa ID-em: {id}");
        }
    }
}
