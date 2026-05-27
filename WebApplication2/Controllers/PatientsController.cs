using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.DTOs;
using WebApplication2.Models;
using WebApplication2.Services;
using WebApplication2.Exceptions;
namespace WebApplication2.Controllers
{
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly IDbService _dbService;
        public PatientsController(IDbService dbService)
        {
            this._dbService = dbService;
        }
        
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery]string? search = null)
        {
            var result = await _dbService.getAllPatients(search); 
            return Ok(result);
        }

        [HttpPost]
        [Route("/{pesel}/bedassigments")]
        public async Task<IActionResult> Post([FromQuery] string pesel ,[FromBody] UpdateBedAssigmentsDto patient)
        {
            try
            {
                var result = _dbService.UpdatePatient(pesel, patient);
                return Ok(result);
            }
            catch (NotFoundException e)
            {
                return NotFound(e.Message);
            }
        }
        
        
    }
}
