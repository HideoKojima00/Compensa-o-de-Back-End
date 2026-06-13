using Desenvolvimento_de_API_de_Musicas.DTOs;
using Desenvolvimento_de_API_de_Musicas.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Desenvolvimento_de_API_de_Musicas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MusicaController : ControllerBase
    {
        private readonly IMusicaRepository _repository;

        public MusicaController(IMusicaRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult Listar()
        {
            return Ok(_repository.Listar());
        }

        [HttpGet("{id}")]
        public IActionResult BuscarPorId(Guid id)
        {
            var musica = _repository.BuscarPorId(id);

            if (musica == null)
                return NotFound("Música não encontrada.");

            return Ok(musica);
        }

        [HttpPost]
        public IActionResult Cadastrar(MusicaDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var musica = _repository.Cadastrar(dto);

            return CreatedAtAction(
                nameof(BuscarPorId),
                new { id = musica.IdMusica },
                musica);
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(Guid id, MusicaDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var musica = _repository.Atualizar(id, dto);

            if (musica == null)
                return NotFound("Música não encontrada.");

            return Ok(musica);
        }

        [HttpDelete("{id}")]
        public IActionResult Excluir(Guid id)
        {
            bool excluido = _repository.Excluir(id);

            if (!excluido)
                return NotFound("Música não encontrada.");

            return NoContent();

        }
    }
}