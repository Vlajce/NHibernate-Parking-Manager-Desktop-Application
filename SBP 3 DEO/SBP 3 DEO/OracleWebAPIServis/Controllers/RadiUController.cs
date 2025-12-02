using Microsoft.AspNetCore.Mvc;
using ParkingGarazaLibrary;
using ParkingGarazaLibrary.DTOS;

namespace OracleWebAPIServis.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RadiUController : ControllerBase
    {
        [HttpPut]
        [Route("ZaposliOperatera/{idsmene}/{idoperatera}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ZaposliOperatera([FromRoute] int idsmene, int idoperatera)
        {
            (bool isError, bool zaposlen, string? error) = await DTOManager.ZaposliOperateraAsync(idsmene, idoperatera);

            if (isError)
            {
                return BadRequest(error);
            }

            if (!zaposlen)
            {
                return BadRequest("Nije uspesno zaposlen operater.");
            }

            return Ok($"Uspešno zaposlen operater sa ID-em: {idoperatera}, u smeni: {idsmene}");
        }

        [HttpPut]
        [Route("OtpustiOperatera/{idsmene}/{idoperatera}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> OtpustiOperatera([FromRoute] int idsmene, int idoperatera)
        {
            (bool isError, bool otpusten, string? error) = await DTOManager.OtpustiOperateraAsync(idsmene, idoperatera);

            if (isError)
            {
                return BadRequest(error);
            }

            if (!otpusten)
            {
                return BadRequest("Nije uspesno otpusten operater.");
            }

            return Ok($"Uspešno otpusten operater sa ID-em: {idoperatera}, u smeni: {idsmene}");
        }
    }
}
