using Microsoft.AspNetCore.Mvc;
using PlaylistAPI.DTOs;
using PlaylistAPI.Models;
using PlaylistAPI.Repositories;

namespace PlaylistAPI.Controllers
{
    /// <summary>
    /// Controlador de Usuários
    /// Gerencia operações CRUD de usuários
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly UsuarioRepository _usuarioRepository;

        public UsuariosController(UsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        /// <summary>
        /// GET /api/usuarios
        /// Retorna todos os usuários
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<UsuarioDTO>), StatusCodes.Status200OK)]
        public IActionResult GetAll()
        {
            try
            {
                var usuarios = _usuarioRepository.GetAllUsuarios();

                var usuarioDTOs = usuarios.Select(u => new UsuarioDTO
                {
                    ID = u.ID,
                    Nome = u.Nome,
                    Email = u.Email,
                    Playlists = u.Playlists.Select(p => new PlaylistSimpleDTO
                    {
                        ID = p.ID,
                        Nome = p.Nome
                    }).ToList()
                }).ToList();

                return Ok(usuarioDTOs);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UsuariosController] ERRO: {ex.Message}");
                return StatusCode(500, new { error = "Erro ao buscar usuários" });
            }
        }

        /// <summary>
        /// GET /api/usuarios/{id}
        /// Retorna um usuário específico
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(UsuarioDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetById(int id)
        {
            try
            {
                var usuario = _usuarioRepository.GetUsuarioByID(id);

                if (usuario == null)
                {
                    return NotFound(new { error = $"Usuário com ID {id} não encontrado" });
                }

                var usuarioDTO = new UsuarioDTO
                {
                    ID = usuario.ID,
                    Nome = usuario.Nome,
                    Email = usuario.Email,
                    Playlists = usuario.Playlists.Select(p => new PlaylistSimpleDTO
                    {
                        ID = p.ID,
                        Nome = p.Nome
                    }).ToList()
                };

                return Ok(usuarioDTO);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UsuariosController] ERRO: {ex.Message}");
                return StatusCode(500, new { error = "Erro ao buscar usuário" });
            }
        }

        /// <summary>
        /// PUT /api/usuarios/{id}
        /// Atualiza um usuário existente
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Update(int id, [FromBody] UpdateUsuarioDTO updateDto)
        {
            try
            {
                var usuario = _usuarioRepository.GetUsuarioByID(id);

                if (usuario == null)
                {
                    return NotFound(new { error = $"Usuário com ID {id} não encontrado" });
                }

                // Atualiza os dados
                usuario.Nome = updateDto.Nome;
                usuario.Email = updateDto.Email;

                _usuarioRepository.UpdateUsuario(usuario);

                return Ok(new { message = "Usuário atualizado com sucesso" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UsuariosController] ERRO: {ex.Message}");
                return StatusCode(500, new { error = "Erro ao atualizar usuário" });
            }
        }

        /// <summary>
        /// DELETE /api/usuarios/{id}
        /// Remove um usuário
        /// ATENÇÃO: Isso também remove todas as playlists do usuário (Cascade Delete)
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            try
            {
                var sucesso = _usuarioRepository.DeleteUsuario(id);

                if (!sucesso)
                {
                    return NotFound(new { error = $"Usuário com ID {id} não encontrado" });
                }

                return Ok(new { message = "Usuário removido com sucesso" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UsuariosController] ERRO: {ex.Message}");
                return StatusCode(500, new { error = "Erro ao deletar usuário" });
            }
        }
    }
}
