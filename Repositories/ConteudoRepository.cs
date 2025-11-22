using Microsoft.EntityFrameworkCore;
using PlaylistAPI.Data;
using PlaylistAPI.Models;

namespace PlaylistAPI.Repositories
{
    /// <summary>
    /// Repositório para gerenciar operações de Conteudo no banco de dados
    /// </summary>
    public class ConteudoRepository
    {
        private readonly AppDbContext _context;

        public ConteudoRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtém todos os conteúdos do banco
        /// Inclui informações do criador de cada conteúdo
        /// </summary>
        public List<Conteudo> GetAllConteudos()
        {
            try
            {
                var conteudos = _context.Conteudos
                    .Include(c => c.Criador) // Carrega informações do criador
                    .ToList();

                Console.WriteLine($"[ConteudoRepository] Recuperados {conteudos.Count} conteúdos");
                return conteudos;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ConteudoRepository] ERRO ao buscar conteúdos: {ex.Message}");
                return new List<Conteudo>();
            }
        }

        /// <summary>
        /// Obtém um conteúdo específico pelo ID
        /// </summary>
        public Conteudo? GetConteudoByID(int id)
        {
            try
            {
                var conteudo = _context.Conteudos
                    .Include(c => c.Criador)
                    .FirstOrDefault(c => c.ID == id);

                if (conteudo != null)
                {
                    Console.WriteLine($"[ConteudoRepository] Conteúdo ID {id} encontrado: {conteudo.Titulo}");
                }
                else
                {
                    Console.WriteLine($"[ConteudoRepository] Conteúdo ID {id} não encontrado");
                }

                return conteudo;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ConteudoRepository] ERRO ao buscar conteúdo ID {id}: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Busca conteúdos por tipo (Música, Podcast, etc.)
        /// </summary>
        public List<Conteudo> GetConteudosByTipo(string tipo)
        {
            try
            {
                var conteudos = _context.Conteudos
                    .Include(c => c.Criador)
                    .Where(c => c.Tipo == tipo)
                    .ToList();

                Console.WriteLine($"[ConteudoRepository] Encontrados {conteudos.Count} conteúdos do tipo '{tipo}'");
                return conteudos;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ConteudoRepository] ERRO ao buscar conteúdos por tipo: {ex.Message}");
                return new List<Conteudo>();
            }
        }

        /// <summary>
        /// Adiciona um novo conteúdo ao banco
        /// </summary>
        public Conteudo AddConteudo(Conteudo conteudo)
        {
            try
            {
                _context.Conteudos.Add(conteudo);
                _context.SaveChanges();

                Console.WriteLine($"[ConteudoRepository] Novo conteúdo criado: ID {conteudo.ID}, Título: {conteudo.Titulo}");
                return conteudo;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ConteudoRepository] ERRO ao adicionar conteúdo: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Atualiza um conteúdo existente
        /// </summary>
        public void UpdateConteudo(Conteudo conteudo)
        {
            try
            {
                _context.Conteudos.Update(conteudo);
                _context.SaveChanges();

                Console.WriteLine($"[ConteudoRepository] Conteúdo ID {conteudo.ID} atualizado");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ConteudoRepository] ERRO ao atualizar conteúdo: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Remove um conteúdo do banco
        /// NOTA: Devido ao Cascade Delete, também remove todos os ItemPlaylists relacionados
        /// </summary>
        public bool DeleteConteudo(int id)
        {
            try
            {
                var conteudo = _context.Conteudos.Find(id);

                if (conteudo == null)
                {
                    Console.WriteLine($"[ConteudoRepository] Conteúdo ID {id} não encontrado para deletar");
                    return false;
                }

                _context.Conteudos.Remove(conteudo);
                _context.SaveChanges();

                Console.WriteLine($"[ConteudoRepository] Conteúdo ID {id} deletado com sucesso");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ConteudoRepository] ERRO ao deletar conteúdo ID {id}: {ex.Message}");
                return false;
            }
        }
    }
}
