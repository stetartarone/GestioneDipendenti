using GestioneDipendenti.Models;
using Microsoft.AspNetCore.Mvc;
using GestioneDipendenti.Repositories;

namespace GestioneDipendenti.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImpiegatoController : ControllerBase
    {
        private readonly InterfacciaImpiegatoRepository _interfacciaImpiegatoRepository;
        public ImpiegatoController(InterfacciaImpiegatoRepository interfacciaImpiegatoRepository)
        {
            _interfacciaImpiegatoRepository = interfacciaImpiegatoRepository;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Impiegato>>> GetAllmpiegatoAsync()
        {
            var allimpiegati = await _interfacciaImpiegatoRepository.GetAllAsync();
            return Ok(allimpiegati);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Impiegato>> GetImpiegatoById(int id)
        {
            var impiegato = await _interfacciaImpiegatoRepository.GetByIdAsync(id);
            if (impiegato == null)
            {
                return NotFound();
            }
            return Ok(impiegato);
        }
        //Cancellazione di un impiegato
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteImpiegatoById(int id)
        {
            await _interfacciaImpiegatoRepository.DeleteImpiegatoAsync(id);
            return NoContent();
        }
        //Modifica di un impiegato
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateImpiegato(int id, Impiegato impiegato)
        {
            if (id != impiegato.Id)
            {
                return BadRequest();
            }
            if (ModelState.IsValid == false)
            {
                return BadRequest();
            }
            await _interfacciaImpiegatoRepository.UpdateImpiegatoAsync(impiegato);
            return CreatedAtAction(nameof(GetImpiegatoById), new { id = impiegato.Id }, impiegato);
        }
        //Creazione di un impiegato
        [HttpPost]
        public async Task<ActionResult<Impiegato>> CreateImpiegato(Impiegato impiegato)
        {
            if(ModelState.IsValid == false)
            {
                return BadRequest();
            }
            await _interfacciaImpiegatoRepository.AddImpiegatoAsync(impiegato);
            return CreatedAtAction(nameof(GetImpiegatoById), new { id = impiegato.Id }, impiegato);
        }
    }
}
