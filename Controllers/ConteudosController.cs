using Microsoft.AspNetCore.Mvc;
using PlaylistAPI.DTOs;
using PlaylistAPI.Models;
using PlaylistAPI.Repositories;

namespace PlaylistAPI.Controllers
{
    /// <summary>
    /// Controlador de Conteúdos
    /// Gerencia operações CRUD de conteúdos (músicas, vídeos, podcasts, etc.)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ConteudosController : ControllerBase
    {
        private readonly ConteudoRepository _conteudoRepository;

        public ConteudosController(ConteudoRepository conteudoRepository)
        {
            _conteudoRepository = conteudoRepository;
        }

        /// <summary>
        /// GET /api/conteudos
        /// Retorna todos os conteúdos
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<ConteudoDTO>), StatusCodes.Status200OK)]
        public IActionResult GetAll()
        {
            try
            {
                var conteudos = _conteudoRepository.GetAllConteudos();

                var conteudoDTOs = conteudos.Select(c => new ConteudoDTO
                {
                    ID = c.ID,
                    Titulo = c.Titulo,
                    Tipo = c.Tipo,
                    Criador = new CriadorSimpleDTO
                    {
                        ID = c.Criador.ID,
                        Nome = c.Criador.Nome
                    }
                }).ToList();

                return Ok(conteudoDTOs);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ConteudosController] ERRO: {ex.Message}");
                return StatusCode(500, new { error = "Erro ao buscar conteúdos" });
            }
        }

        /// <summary>
        /// GET /api/conteudos/{id}
        /// Retorna um conteúdo específico
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ConteudoDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetById(int id)
        {
            try
            {
                var conteudo = _conteudoRepository.GetConteudoByID(id);

                if (conteudo == null)
                {
                    return NotFound(new { error = $"Conteúdo com ID {id} não encontrado" });
                }

                var conteudoDTO = new ConteudoDTO
                {
                    ID = conteudo.ID,
                    Titulo = conteudo.Titulo,
                    Tipo = conteudo.Tipo,
                    Criador = new CriadorSimpleDTO
                    {
                        ID = conteudo.Criador.ID,
                        Nome = conteudo.Criador.Nome
                    }
                };

                return Ok(conteudoDTO);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ConteudosController] ERRO: {ex.Message}");
                return StatusCode(500, new { error = "Erro ao buscar conteúdo" });
            }
        }

        /// <summary>
        /// POST /api/conteudos
        /// Cria um novo conteúdo
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ConteudoDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Create([FromBody] CreateConteudoDTO createDto)
        {
            try
            {
                if (string.IsNullOrEmpty(createDto.Titulo) || string.IsNullOrEmpty(createDto.Tipo))
                {
                    return BadRequest(new { error = "Título e tipo são obrigatórios" });
                }

                var conteudo = new Conteudo
                {
                    Titulo = createDto.Titulo,
                    Tipo = createDto.Tipo,
                    CriadorID = createDto.CriadorID
                };

                var conteudoCriado = _conteudoRepository.AddConteudo(conteudo);

                // Busca novamente para incluir o criador
                var conteudoCompleto = _conteudoRepository.GetConteudoByID(conteudoCriado.ID);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = conteudoCriado.ID },
                    new ConteudoDTO
                    {
                        ID = conteudoCompleto!.ID,
                        Titulo = conteudoCompleto.Titulo,
                        Tipo = conteudoCompleto.Tipo,
                        Criador = new CriadorSimpleDTO
                        {
                            ID = conteudoCompleto.Criador.ID,
                            Nome = conteudoCompleto.Criador.Nome
                        }
                    }
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ConteudosController] ERRO: {ex.Message}");
                return StatusCode(500, new { error = "Erro ao criar conteúdo" });
            }
        }

        /// <summary>
        /// PUT /api/conteudos/{id}
        /// Atualiza um conteúdo existente
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Update(int id, [FromBody] UpdateConteudoDTO updateDto)
        {
            try
            {
                var conteudo = _conteudoRepository.GetConteudoByID(id);

                if (conteudo == null)
                {
                    return NotFound(new { error = $"Conteúdo com ID {id} não encontrado" });
                }

                conteudo.Titulo = updateDto.Titulo;
                conteudo.Tipo = updateDto.Tipo;
                conteudo.CriadorID = updateDto.CriadorID;

                _conteudoRepository.UpdateConteudo(conteudo);

                return Ok(new { message = "Conteúdo atualizado com sucesso" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ConteudosController] ERRO: {ex.Message}");
                return StatusCode(500, new { error = "Erro ao atualizar conteúdo" });
            }
        }

        /// <summary>
        /// DELETE /api/conteudos/{id}
        /// Remove um conteúdo
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            try
            {
                var sucesso = _conteudoRepository.DeleteConteudo(id);

                if (!sucesso)
                {
                    return NotFound(new { error = $"Conteúdo com ID {id} não encontrado" });
                }

                return Ok(new { message = "Conteúdo removido com sucesso" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ConteudosController] ERRO: {ex.Message}");
                return StatusCode(500, new { error = "Erro ao deletar conteúdo" });
            }
        }
    }
}
