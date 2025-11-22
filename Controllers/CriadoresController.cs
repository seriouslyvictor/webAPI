using Microsoft.AspNetCore.Mvc;
using PlaylistAPI.DTOs;
using PlaylistAPI.Models;
using PlaylistAPI.Repositories;

namespace PlaylistAPI.Controllers
{
    /// <summary>
    /// Controlador de Criadores
    /// Gerencia operações CRUD de criadores de conteúdo
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class CriadoresController : ControllerBase
    {
        private readonly CriadorRepository _criadorRepository;

        public CriadoresController(CriadorRepository criadorRepository)
        {
            _criadorRepository = criadorRepository;
        }

        /// <summary>
        /// GET /api/criadores
        /// Retorna todos os criadores
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<CriadorDTO>), StatusCodes.Status200OK)]
        public IActionResult GetAll()
        {
            try
            {
                var criadores = _criadorRepository.GetAllCriadores();

                var criadorDTOs = criadores.Select(cr => new CriadorDTO
                {
                    ID = cr.ID,
                    Nome = cr.Nome,
                    Conteudos = cr.Conteudos.Select(c => new ConteudoSimpleDTO
                    {
                        ID = c.ID,
                        Titulo = c.Titulo,
                        Tipo = c.Tipo
                    }).ToList()
                }).ToList();

                return Ok(criadorDTOs);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CriadoresController] ERRO: {ex.Message}");
                return StatusCode(500, new { error = "Erro ao buscar criadores" });
            }
        }

        /// <summary>
        /// GET /api/criadores/{id}
        /// Retorna um criador específico
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CriadorDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetById(int id)
        {
            try
            {
                var criador = _criadorRepository.GetCriadorByID(id);

                if (criador == null)
                {
                    return NotFound(new { error = $"Criador com ID {id} não encontrado" });
                }

                var criadorDTO = new CriadorDTO
                {
                    ID = criador.ID,
                    Nome = criador.Nome,
                    Conteudos = criador.Conteudos.Select(c => new ConteudoSimpleDTO
                    {
                        ID = c.ID,
                        Titulo = c.Titulo,
                        Tipo = c.Tipo
                    }).ToList()
                };

                return Ok(criadorDTO);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CriadoresController] ERRO: {ex.Message}");
                return StatusCode(500, new { error = "Erro ao buscar criador" });
            }
        }

        /// <summary>
        /// POST /api/criadores
        /// Cria um novo criador
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(CriadorSimpleDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Create([FromBody] CreateCriadorDTO createDto)
        {
            try
            {
                if (string.IsNullOrEmpty(createDto.Nome))
                {
                    return BadRequest(new { error = "Nome do criador é obrigatório" });
                }

                var criador = new Criador
                {
                    Nome = createDto.Nome
                };

                var criadorCriado = _criadorRepository.AddCriador(criador);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = criadorCriado.ID },
                    new CriadorSimpleDTO
                    {
                        ID = criadorCriado.ID,
                        Nome = criadorCriado.Nome
                    }
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CriadoresController] ERRO: {ex.Message}");
                return StatusCode(500, new { error = "Erro ao criar criador" });
            }
        }

        /// <summary>
        /// PUT /api/criadores/{id}
        /// Atualiza um criador existente
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Update(int id, [FromBody] UpdateCriadorDTO updateDto)
        {
            try
            {
                var criador = _criadorRepository.GetCriadorByID(id);

                if (criador == null)
                {
                    return NotFound(new { error = $"Criador com ID {id} não encontrado" });
                }

                criador.Nome = updateDto.Nome;
                _criadorRepository.UpdateCriador(criador);

                return Ok(new { message = "Criador atualizado com sucesso" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CriadoresController] ERRO: {ex.Message}");
                return StatusCode(500, new { error = "Erro ao atualizar criador" });
            }
        }

        /// <summary>
        /// DELETE /api/criadores/{id}
        /// Remove um criador
        /// ATENÇÃO: Isso também remove todos os conteúdos do criador (Cascade Delete)
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            try
            {
                var sucesso = _criadorRepository.DeleteCriador(id);

                if (!sucesso)
                {
                    return NotFound(new { error = $"Criador com ID {id} não encontrado" });
                }

                return Ok(new { message = "Criador removido com sucesso" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CriadoresController] ERRO: {ex.Message}");
                return StatusCode(500, new { error = "Erro ao deletar criador" });
            }
        }
    }
}
