using Microsoft.AspNetCore.Mvc;
using PapaiNoelApi.Models;
using PapaiNoelApi.Repositories;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace PapaiNoelApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartasController : ControllerBase
    {
        private readonly ICartaCartasRepository _repository;

        public CartasController(ICartaCartasRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var cartas = await _repository.GetAllAsync();
            return Ok(cartas);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var carta = await _repository.GetByIdAsync(id);
            if (carta == null)
                return NotFound(new { Mensagem = "Carta não encontrada." });

            return Ok(carta);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CartaCartas carta)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var added = await _repository.AddAsync(carta);

            return CreatedAtAction(nameof(GetById), new { id = added.Id }, added);
        }
    }
}