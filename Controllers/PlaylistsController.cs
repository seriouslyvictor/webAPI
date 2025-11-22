using Microsoft.AspNetCore.Mvc;
using PlaylistAPI.DTOs;
using PlaylistAPI.Models;
using PlaylistAPI.Repositories;

namespace PlaylistAPI.Controllers
{
    /// <summary>
    /// Controlador de Playlists
    /// Gerencia todas as operações CRUD de playlists
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class PlaylistsController : ControllerBase
    {
        private readonly PlaylistRepository _playlistRepository;
        private readonly ConteudoRepository _conteudoRepository;

        public PlaylistsController(
            PlaylistRepository playlistRepository,
            ConteudoRepository conteudoRepository)
        {
            _playlistRepository = playlistRepository;
            _conteudoRepository = conteudoRepository;
        }

        /// <summary>
        /// GET /api/playlists
        /// Retorna todas as playlists do sistema
        /// </summary>
        /// <returns>Lista de playlists</returns>
        /// <response code="200">Lista de playlists retornada com sucesso</response>
        [HttpGet]
        [ProducesResponseType(typeof(List<PlaylistDTO>), StatusCodes.Status200OK)]
        public IActionResult GetAll()
        {
            try
            {
                // Busca todas as playlists do repository
                var playlists = _playlistRepository.GetAllPlaylists();

                // Converte de Model para DTO
                var playlistDTOs = playlists.Select(p => new PlaylistDTO
                {
                    ID = p.ID,
                    Nome = p.Nome,
                    Usuario = new UsuarioSimpleDTO
                    {
                        ID = p.Usuario.ID,
                        Nome = p.Usuario.Nome,
                        Email = p.Usuario.Email
                    },
                    Conteudos = p.ItemPlaylists.Select(ip => new ConteudoDTO
                    {
                        ID = ip.Conteudo.ID,
                        Titulo = ip.Conteudo.Titulo,
                        Tipo = ip.Conteudo.Tipo,
                        Criador = new CriadorSimpleDTO
                        {
                            ID = ip.Conteudo.Criador.ID,
                            Nome = ip.Conteudo.Criador.Nome
                        }
                    }).ToList()
                }).ToList();

                return Ok(playlistDTOs);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PlaylistsController] ERRO ao buscar playlists: {ex.Message}");
                return StatusCode(500, new { error = "Erro ao buscar playlists" });
            }
        }

        /// <summary>
        /// GET /api/playlists/{id}
        /// Retorna uma playlist específica pelo ID
        /// </summary>
        /// <param name="id">ID da playlist</param>
        /// <returns>Dados da playlist</returns>
        /// <response code="200">Playlist encontrada</response>
        /// <response code="404">Playlist não encontrada</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(PlaylistDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetById(int id)
        {
            try
            {
                var playlist = _playlistRepository.GetPlaylistByID(id);

                if (playlist == null)
                {
                    return NotFound(new { error = $"Playlist com ID {id} não encontrada" });
                }

                // Converte para DTO
                var playlistDTO = new PlaylistDTO
                {
                    ID = playlist.ID,
                    Nome = playlist.Nome,
                    Usuario = new UsuarioSimpleDTO
                    {
                        ID = playlist.Usuario.ID,
                        Nome = playlist.Usuario.Nome,
                        Email = playlist.Usuario.Email
                    },
                    Conteudos = playlist.ItemPlaylists.Select(ip => new ConteudoDTO
                    {
                        ID = ip.Conteudo.ID,
                        Titulo = ip.Conteudo.Titulo,
                        Tipo = ip.Conteudo.Tipo,
                        Criador = new CriadorSimpleDTO
                        {
                            ID = ip.Conteudo.Criador.ID,
                            Nome = ip.Conteudo.Criador.Nome
                        }
                    }).ToList()
                };

                return Ok(playlistDTO);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PlaylistsController] ERRO ao buscar playlist: {ex.Message}");
                return StatusCode(500, new { error = "Erro ao buscar playlist" });
            }
        }

        /// <summary>
        /// POST /api/playlists
        /// Cria uma nova playlist
        /// </summary>
        /// <param name="createDto">Dados da nova playlist</param>
        /// <returns>Playlist criada</returns>
        /// <response code="201">Playlist criada com sucesso</response>
        /// <response code="400">Dados inválidos</response>
        [HttpPost]
        [ProducesResponseType(typeof(PlaylistSimpleDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Create([FromBody] CreatePlaylistDTO createDto)
        {
            try
            {
                // Validação básica
                if (string.IsNullOrEmpty(createDto.Nome))
                {
                    return BadRequest(new { error = "Nome da playlist é obrigatório" });
                }

                if (createDto.UsuarioID <= 0)
                {
                    return BadRequest(new { error = "ID do usuário é obrigatório" });
                }

                // Cria o model a partir do DTO
                var playlist = new Playlist
                {
                    Nome = createDto.Nome,
                    UsuarioID = createDto.UsuarioID
                };

                // Salva no banco
                var playlistCriada = _playlistRepository.AddPlaylist(playlist);

                // Retorna 201 Created com a playlist criada
                // CreatedAtAction retorna o location header apontando para o novo recurso
                return CreatedAtAction(
                    nameof(GetById),
                    new { id = playlistCriada.ID },
                    new PlaylistSimpleDTO
                    {
                        ID = playlistCriada.ID,
                        Nome = playlistCriada.Nome
                    }
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PlaylistsController] ERRO ao criar playlist: {ex.Message}");
                return StatusCode(500, new { error = "Erro ao criar playlist" });
            }
        }

        /// <summary>
        /// PUT /api/playlists/{id}
        /// Atualiza uma playlist existente
        /// </summary>
        /// <param name="id">ID da playlist a ser atualizada</param>
        /// <param name="updateDto">Novos dados da playlist</param>
        /// <returns>Confirmação de atualização</returns>
        /// <response code="200">Playlist atualizada com sucesso</response>
        /// <response code="404">Playlist não encontrada</response>
        /// <response code="400">Dados inválidos</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Update(int id, [FromBody] UpdatePlaylistDTO updateDto)
        {
            try
            {
                // Validação básica
                if (string.IsNullOrEmpty(updateDto.Nome))
                {
                    return BadRequest(new { error = "Nome da playlist é obrigatório" });
                }

                // Busca a playlist existente
                var playlist = _playlistRepository.GetPlaylistByID(id);

                if (playlist == null)
                {
                    return NotFound(new { error = $"Playlist com ID {id} não encontrada" });
                }

                // Atualiza os dados
                playlist.Nome = updateDto.Nome;

                // Salva no banco
                _playlistRepository.UpdatePlaylist(playlist);

                return Ok(new { message = "Playlist atualizada com sucesso", id = playlist.ID });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PlaylistsController] ERRO ao atualizar playlist: {ex.Message}");
                return StatusCode(500, new { error = "Erro ao atualizar playlist" });
            }
        }

        /// <summary>
        /// DELETE /api/playlists/{id}
        /// Remove uma playlist
        /// </summary>
        /// <param name="id">ID da playlist a ser removida</param>
        /// <returns>Confirmação de remoção</returns>
        /// <response code="200">Playlist removida com sucesso</response>
        /// <response code="404">Playlist não encontrada</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            try
            {
                var sucesso = _playlistRepository.DeletePlaylist(id);

                if (!sucesso)
                {
                    return NotFound(new { error = $"Playlist com ID {id} não encontrada" });
                }

                return Ok(new { message = "Playlist removida com sucesso" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PlaylistsController] ERRO ao deletar playlist: {ex.Message}");
                return StatusCode(500, new { error = "Erro ao deletar playlist" });
            }
        }

        /// <summary>
        /// POST /api/playlists/{id}/conteudos/{conteudoId}
        /// Adiciona um conteúdo a uma playlist
        /// </summary>
        /// <param name="id">ID da playlist</param>
        /// <param name="conteudoId">ID do conteúdo a ser adicionado</param>
        /// <returns>Confirmação de adição</returns>
        /// <response code="200">Conteúdo adicionado com sucesso</response>
        /// <response code="404">Playlist ou conteúdo não encontrado</response>
        /// <response code="400">Conteúdo já está na playlist</response>
        [HttpPost("{id}/conteudos/{conteudoId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult AddConteudo(int id, int conteudoId)
        {
            try
            {
                // Verifica se a playlist existe
                var playlist = _playlistRepository.GetPlaylistByID(id);
                if (playlist == null)
                {
                    return NotFound(new { error = $"Playlist com ID {id} não encontrada" });
                }

                // Verifica se o conteúdo existe
                var conteudo = _conteudoRepository.GetConteudoByID(conteudoId);
                if (conteudo == null)
                {
                    return NotFound(new { error = $"Conteúdo com ID {conteudoId} não encontrado" });
                }

                // Adiciona o conteúdo à playlist
                var sucesso = _playlistRepository.AddConteudoToPlaylist(id, conteudoId);

                if (!sucesso)
                {
                    return BadRequest(new { error = "Este conteúdo já está na playlist" });
                }

                return Ok(new { message = "Conteúdo adicionado à playlist com sucesso" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PlaylistsController] ERRO ao adicionar conteúdo: {ex.Message}");
                return StatusCode(500, new { error = "Erro ao adicionar conteúdo à playlist" });
            }
        }

        /// <summary>
        /// EXPLICAÇÃO PEDAGÓGICA - ENDPOINTS ABERTOS:
        ///
        /// Todos os endpoints estão abertos (sem autenticação).
        /// Em produção, você deveria proteger estes endpoints.
        ///
        /// Para um projeto mais completo, você pode:
        /// 1. Verificar se o usuário está logado antes de permitir operações
        /// 2. Validar se o usuário é dono da playlist antes de modificar
        /// 3. Implementar roles (admin, user, etc.)
        /// </summary>
    }
}
