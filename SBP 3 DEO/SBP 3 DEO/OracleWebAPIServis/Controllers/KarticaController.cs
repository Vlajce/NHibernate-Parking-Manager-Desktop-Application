
using Microsoft.AspNetCore.Mvc;
using ParkingGarazaLibrary;
using ParkingGarazaLibrary.DTOS;

namespace OracleWebAPIServis.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class KarticaController : ControllerBase
    {
        [HttpGet]
        [Route("VratiPretplatneKarte")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult VratiPretplanteKarte()
        {
            (bool isError, var pretplatnekartice, string? error) = DTOManager.GetPretplatneKarteInfo();

            if (isError)
            {
                return BadRequest(error);
            }

            return Ok(pretplatnekartice);
        }

        [HttpGet]
        [Route("VratiPretplatnuKartu/{id}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VratiPretplatnuKartu(int id)
        {
            (bool isError, var pretplatnaKarta, string? error) = await DTOManager.GetPretplatnaPregledAsync(id);
            if (isError)
            {
                return BadRequest(error);
            }

            return Ok(pretplatnaKarta);
        }

        [HttpPost]
        [Route("DodajPretplatnu")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DodajPretplatnu([FromBody] PretplatnaBasicView p)
        {
            var data = await DTOManager.DodajPretplatnuKartuAsync(p);

            if (data.IsError)
            {
                return BadRequest(data.Error);
            }

            return Ok($"Uspešno dodata pretplatna karta.");
        }

        [HttpPut]
        [Route("AzurirajPretplatnu/{OpId}/{KartaId}/{NovoPmId}/{DatumOd}/{DatumDo}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AzurirajPretplatnu([FromRoute] int OpId,int KartaId , int NovoPmId, DateTime DatumOd, DateTime DatumDo)
        {
            (bool isError, var pretplatna, string? error) = await DTOManager.AzurirajPretplatnuAsync(OpId, KartaId, NovoPmId, DatumOd, DatumDo);

            if (isError)
            {
                return BadRequest(error);
            }

            return Ok($"Uspešno ažurirana pretplatna. VremeOd: {DatumOd}, VremeDo: {DatumDo}");
        }

        [HttpDelete]
        [Route("IzbrisiPretplatnuKartu/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> IzbrisiPretplatnuKartu(int id)
        {
            var data = await DTOManager.ObrisiPretplatnuKartuAsync(id);

            if (data.IsError)
            {
                return BadRequest(data.Error);
            }

            return Ok($"Uspešno obrisana pretplatna karta sa ID-em: {id}");
        }

        [HttpGet]
        [Route("VratiPojedinacneKarte")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult VratiPojedinacneKarte()
        {
            (bool isError, var pojedinacnekartice, string? error) = DTOManager.GetPojedinacneKarteInfo();

            if (isError)
            {
                return BadRequest(error);
            }

            return Ok(pojedinacnekartice);
        }

        [HttpGet]
        [Route("VratiPojedinacnuKartu/{id}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VratiPojedinacnuKartu(int id)
        {
            (bool isError, var pojedinacnakarta, string? error) = await DTOManager.GetPojedinacnaPregledAsync(id);
            if (isError)
            {
                return BadRequest(error);
            }

            return Ok(pojedinacnakarta);
        }

        [HttpPost]
        [Route("DodajPojedinacnu")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DodajPojedinacnu([FromBody] PojedinacnaBasicView p)
        {
            var data = await DTOManager.DodajPojedinacnuKartuAsync(p);

            if (data.IsError)
            {
                return BadRequest(data.Error);
            }

            return Ok($"Uspešno dodata pojedinacna karta.");
        }

        [HttpPut]
        [Route("AzurirajPojedinacnu/{OpId}/{KartaId}/{VoziloId}/{NovoPmId}/{VremeUlaska}/{VremeIzlaska}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AzurirajPojedinacnuAsync([FromRoute] int OpId, int KartaId,int VoziloId, int NovoPmId, DateTime VremeUlaska, DateTime VremeIzlaska)
        {
            (bool isError, var pojedinacna, string? error) = await DTOManager.AzurirajPojedinacnuKartuAsync(OpId, KartaId, VoziloId, NovoPmId, VremeUlaska, VremeIzlaska);

            if (isError)
            {
                return BadRequest(error);
            }

            return Ok($"Uspešno ažurirana pojedinacna karta. VremeOd: {VremeUlaska}, VremeDo: {VremeIzlaska}");
        }

        [HttpDelete]
        [Route("IzbrisiPojedinacnuKartu/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> IzbrisiPojedinacnuKartu(int id)
        {
            var data = await DTOManager.ObrisiPojedinacnuKartuAsync(id);

            if (data.IsError)
            {
                return BadRequest(data.Error);
            }

            return Ok($"Uspešno obrisana pojedinacna karta sa ID-em: {id}");
        }
    }
}
