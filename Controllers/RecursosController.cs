using EcoTrackAPI.DTOs;
using EcoTrackAPI.Models;
using EcoTrackAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EcoTrackAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecursosController : ControllerBase
    {
        private readonly IRecursoRepository _repository;

        // Injeção de Dependência
        public RecursosController(IRecursoRepository repository)
        {
            _repository = repository;
        }

        // GET: api/Recursos
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_repository.GetAll());
        }

        // GET: api/Recursos/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var recurso = _repository.GetById(id);
            if (recurso == null) return NotFound("Recurso não encontrado.");

            return Ok(new
            {
                recurso.Id,
                recurso.Nome,
                Tipo = recurso.GetDetalhesConsumo(), // Polimorfismo aqui!
                recurso.Leituras
            });
        }

        // POST: api/Recursos/energia
        [HttpPost("energia")]
        public IActionResult CreateEnergia([FromBody] CreateEnergiaDto dto)
        {
            var energia = new Energia(dto.Nome, dto.Localizacao, dto.Voltagem);
            _repository.Add(energia);
            return Ok(energia);
        }

        // POST: api/Recursos/agua
        [HttpPost("agua")]
        public IActionResult CreateAgua([FromBody] CreateAguaDto dto)
        {
            var agua = new Agua(dto.Nome, dto.Localizacao, dto.Pressao);
            _repository.Add(agua);
            return Ok(agua);
        }

        // POST: api/Recursos/leitura (Simula sensor IoT enviando dados)
        [HttpPost("leitura")]
        public IActionResult AddLeitura([FromBody] CreateLeituraDto dto)
        {
            var leitura = new Leitura { RecursoId = dto.RecursoId, Valor = dto.Valor };
            try
            {
                _repository.AddLeitura(leitura);
                return Ok("Leitura registrada.");
            }
            catch
            {
                return BadRequest("Erro ao registrar leitura. Verifique o ID do recurso.");
            }
        }

        // PATCH: api/Recursos/5/nome
        [HttpPatch("{id}/nome")]
        public IActionResult UpdateNome(int id, [FromBody] UpdateNomeDto dto)
        {
            var recurso = _repository.GetById(id);
            if (recurso == null) return NotFound();

            recurso.Nome = dto.NovoNome;
            _repository.Update(recurso);
            return NoContent();
        }

        // DELETE: api/Recursos/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _repository.Delete(id);
            return NoContent();
        }

        // GET: api/Recursos/alertas?limite=100 (LINQ)
        [HttpGet("alertas")]
        public IActionResult GetAlertas([FromQuery] double limite)
        {
            var alertas = _repository.GetLeiturasAltas(limite);
            return Ok(alertas);
        }
    }
}