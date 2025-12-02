using Microsoft.AspNetCore.Mvc;
using ParkingGarazaLibrary;
using ParkingGarazaLibrary.DTOS;

namespace OracleWebAPIServis.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OperaterController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSveOperatere")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult VratiSveOperatere()
        {
            (bool isError, var operateri, string? error) = DTOManager.GetOperateriInfo();

            if (isError)
            {
                return BadRequest(error);
            }

            return Ok(operateri);
        }

        [HttpGet]
        [Route("VratiTrenutneOperatere")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult VratiTrenutneOperatere()
        {
            (bool isError, var operateri, string? error) = DTOManager.GetPregledTrenutniOperater();

            if (isError)
            {
                return BadRequest(error);
            }

            return Ok(operateri);
        }

        [HttpGet]
        [Route("VratiOperatera/{id}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VratiOperatera(int id)
        {
            (bool isError, var operater, string? error) = await DTOManager.GetOperaterAsync(id);
            if (isError)
            {
                return BadRequest(error);
            }
            if (operater == null)
            {
                return BadRequest("Nije pronadjen operater sa zadatim ID-em");
            }

            return Ok(operater);
        }

        [HttpGet]
        [Route("VratiSlobodneOperatere/{idsmene}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VratiSlobodneOperatere(int idsmene)
        {
            (bool isError, var slobodni_operateri, string? error) = await DTOManager.GetSlobodniOperateriAsync(idsmene);
            if (isError)
            {
                return BadRequest(error);
            }

            return Ok(slobodni_operateri);
        }

        [HttpGet]
        [Route("VratiOperatereUSmeni/{idsmene}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VratiOperatereUSmeni(int idsmene)
        {
            (bool isError, var operater_u_smeni, string? error) = await DTOManager.GetOperateriUSmeniAsync(idsmene);
            if (isError)
            {
                return BadRequest(error);
            }

            return Ok(operater_u_smeni);
        }

        [HttpPost]
        [Route("DodajOperatera")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DodajOperatera([FromBody] OperaterView op)
        {
            var data = await DTOManager.DodajOperateraAsync(op);

            if (data.IsError)
            {
                return BadRequest(data.Error);
            }

            return Ok($"Uspešno dodat operater.");
        }

        [HttpPut]
        [Route("AzurirajOperatera")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AzurirajOperatera([FromBody] OperaterView op)
        {
            (bool isError, var operater, string? error) = await DTOManager.AzurirajOperateraAsync(op);

            if (isError)
            {
                return BadRequest(error);
            }

            if (operater == null)
            {
                return BadRequest("Operater nije validan.");
            }

            return Ok($"Uspešno ažuriran operater sa ID-em: {operater.ID}, koji se zove: {operater.LicnoIme} , {operater.Prezime}");
        }

        [HttpDelete]
        [Route("IzbrisiOperatera/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> IzbrisiOperatera(int id)
        {
            var data = await DTOManager.ObrisiOperateraAsync(id);

            if (data.IsError)
            {
                return BadRequest(data.Error);
            }

            return Ok($"Uspešno obrisan operater sa ID-em: {id}");
        }
    }
}
