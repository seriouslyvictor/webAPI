using Microsoft.EntityFrameworkCore;
using PlaylistAPI.Data;
using PlaylistAPI.Models;

namespace PlaylistAPI.Repositories
{
    /// <summary>
    /// Repositório para gerenciar operações de Playlist no banco de dados
    ///
    /// EXPLICAÇÃO PEDAGÓGICA - PADRÃO REPOSITORY:
    /// O Repository Pattern separa a lógica de acesso a dados da lógica de negócio.
    /// Vantagens:
    /// - Código mais organizado e fácil de entender
    /// - Facilita testes (pode criar um repositório fake para testes)
    /// - Centraliza todas as operações de banco de dados em um só lugar
    /// - Se mudar o banco de dados, só precisa alterar o repository
    ///
    /// NOTA: Usamos MÉTODOS DE INSTÂNCIA (não static) conforme requisitado
    /// O DbContext é injetado no construtor, mantendo a conexão e estado
    /// </summary>
    public class PlaylistRepository
    {
        // Campo privado que mantém a referência ao contexto do banco de dados
        // Readonly = só pode ser atribuído no construtor
        private readonly AppDbContext _context;

        /// <summary>
        /// Construtor - recebe o DbContext via Dependency Injection
        ///
        /// EXPLICAÇÃO PEDAGÓGICA - DEPENDENCY INJECTION (DI):
        /// Em vez de criar o DbContext aqui dentro (new AppDbContext()),
        /// recebemos ele já criado pelo ASP.NET Core.
        /// Benefícios:
        /// - O ASP.NET Core gerencia a conexão (abre e fecha automaticamente)
        /// - Facilita testes (podemos injetar um banco de dados de teste)
        /// - Uma única instância é usada por requisição (mais eficiente)
        /// </summary>
        public PlaylistRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtém todas as playlists do banco de dados
        /// Inclui informações do usuário e dos conteúdos de cada playlist
        /// </summary>
        /// <returns>Lista com todas as playlists</returns>
        public List<Playlist> GetAllPlaylists()
        {
            try
            {
                // EXPLICAÇÃO DO CÓDIGO:
                // _context.Playlists - acessa a tabela de playlists
                // .Include(p => p.Usuario) - carrega também os dados do usuário (JOIN)
                // .Include(p => p.ItemPlaylists) - carrega os itens da playlist
                // .ThenInclude(ip => ip.Conteudo) - para cada item, carrega o conteúdo
                // .ThenInclude(c => c.Criador) - para cada conteúdo, carrega o criador
                // .ToList() - executa a query e converte para lista

                // NOTA PEDAGÓGICA:
                // Sem os .Include(), teríamos apenas os dados da Playlist
                // Com .Include(), fazemos "Eager Loading" = carrega tudo de uma vez
                // Alternativa seria "Lazy Loading", mas é mais complexo

                var playlists = _context.Playlists
                    .Include(p => p.Usuario)
                    .Include(p => p.ItemPlaylists)
                        .ThenInclude(ip => ip.Conteudo)
                            .ThenInclude(c => c.Criador)
                    .ToList();

                // Log simples para ajudar no aprendizado (ver o que está acontecendo)
                Console.WriteLine($"[PlaylistRepository] Recuperadas {playlists.Count} playlists do banco de dados");

                return playlists;
            }
            catch (Exception ex)
            {
                // TRATAMENTO DE ERROS:
                // Se algo der errado (banco offline, query inválida, etc.)
                // capturamos o erro, mostramos no console e retornamos lista vazia
                Console.WriteLine($"[PlaylistRepository] ERRO ao buscar playlists: {ex.Message}");
                return new List<Playlist>();
            }
        }

        /// <summary>
        /// Obtém uma playlist específica pelo ID
        /// </summary>
        /// <param name="id">ID da playlist a ser buscada</param>
        /// <returns>Playlist encontrada ou null se não existir</returns>
        public Playlist? GetPlaylistByID(int id)
        {
            try
            {
                // .FirstOrDefault() - retorna o primeiro elemento que atende a condição
                // Se não encontrar nada, retorna null
                // Alternativas:
                // - .First() - lança exceção se não encontrar
                // - .Single() - lança exceção se encontrar mais de um ou nenhum

                var playlist = _context.Playlists
                    .Include(p => p.Usuario)
                    .Include(p => p.ItemPlaylists)
                        .ThenInclude(ip => ip.Conteudo)
                            .ThenInclude(c => c.Criador)
                    .FirstOrDefault(p => p.ID == id);

                if (playlist != null)
                {
                    Console.WriteLine($"[PlaylistRepository] Playlist ID {id} encontrada: {playlist.Nome}");
                }
                else
                {
                    Console.WriteLine($"[PlaylistRepository] Playlist ID {id} não encontrada");
                }

                return playlist;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PlaylistRepository] ERRO ao buscar playlist ID {id}: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Adiciona uma nova playlist ao banco de dados
        /// </summary>
        /// <param name="playlist">Objeto playlist a ser adicionado</param>
        /// <returns>Playlist adicionada com ID gerado pelo banco</returns>
        public Playlist AddPlaylist(Playlist playlist)
        {
            try
            {
                // PASSOS PARA ADICIONAR:
                // 1. Add() - marca o objeto para ser inserido (ainda não salvou no banco)
                _context.Playlists.Add(playlist);

                // 2. SaveChanges() - executa a operação no banco de dados
                //    Aqui que o INSERT é realmente executado
                //    O ID é gerado automaticamente pelo banco
                _context.SaveChanges();

                Console.WriteLine($"[PlaylistRepository] Nova playlist criada: ID {playlist.ID}, Nome: {playlist.Nome}");

                return playlist;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PlaylistRepository] ERRO ao adicionar playlist: {ex.Message}");
                throw; // Re-lança a exceção para o controlador tratar
            }
        }

        /// <summary>
        /// Atualiza uma playlist existente no banco de dados
        /// </summary>
        /// <param name="playlist">Playlist com dados atualizados (deve ter ID válido)</param>
        public void UpdatePlaylist(Playlist playlist)
        {
            try
            {
                // PASSOS PARA ATUALIZAR:
                // 1. Update() - marca o objeto como modificado
                _context.Playlists.Update(playlist);

                // 2. SaveChanges() - executa o UPDATE no banco
                _context.SaveChanges();

                Console.WriteLine($"[PlaylistRepository] Playlist ID {playlist.ID} atualizada");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PlaylistRepository] ERRO ao atualizar playlist: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Remove uma playlist do banco de dados
        /// NOTA: Devido ao Cascade Delete, isso também remove todos os ItemPlaylists relacionados
        /// </summary>
        /// <param name="id">ID da playlist a ser removida</param>
        /// <returns>True se removeu com sucesso, False se não encontrou</returns>
        public bool DeletePlaylist(int id)
        {
            try
            {
                // Primeiro, buscamos a playlist
                var playlist = _context.Playlists.Find(id);

                if (playlist == null)
                {
                    Console.WriteLine($"[PlaylistRepository] Não foi possível deletar: Playlist ID {id} não encontrada");
                    return false;
                }

                // Remove a playlist
                _context.Playlists.Remove(playlist);

                // Salva as mudanças (executa DELETE)
                _context.SaveChanges();

                Console.WriteLine($"[PlaylistRepository] Playlist ID {id} deletada com sucesso");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PlaylistRepository] ERRO ao deletar playlist ID {id}: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Adiciona um conteúdo a uma playlist
        /// Cria um registro na tabela ItemPlaylist
        /// </summary>
        /// <param name="playlistId">ID da playlist</param>
        /// <param name="conteudoId">ID do conteúdo a ser adicionado</param>
        /// <returns>True se adicionou com sucesso, False se já existe ou erro</returns>
        public bool AddConteudoToPlaylist(int playlistId, int conteudoId)
        {
            try
            {
                // Verifica se a relação já existe
                var exists = _context.ItemPlaylists
                    .Any(ip => ip.PlaylistID == playlistId && ip.ConteudoID == conteudoId);

                if (exists)
                {
                    Console.WriteLine($"[PlaylistRepository] Conteúdo {conteudoId} já está na playlist {playlistId}");
                    return false;
                }

                // Cria novo ItemPlaylist
                var itemPlaylist = new ItemPlaylist
                {
                    PlaylistID = playlistId,
                    ConteudoID = conteudoId
                };

                _context.ItemPlaylists.Add(itemPlaylist);
                _context.SaveChanges();

                Console.WriteLine($"[PlaylistRepository] Conteúdo {conteudoId} adicionado à playlist {playlistId}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PlaylistRepository] ERRO ao adicionar conteúdo à playlist: {ex.Message}");
                return false;
            }
        }
    }
}
