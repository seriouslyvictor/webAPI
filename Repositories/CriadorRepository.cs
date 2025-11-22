using Microsoft.EntityFrameworkCore;
using PlaylistAPI.Data;
using PlaylistAPI.Models;

namespace PlaylistAPI.Repositories
{
    /// <summary>
    /// Repositório para gerenciar operações de Criador no banco de dados
    /// </summary>
    public class CriadorRepository
    {
        private readonly AppDbContext _context;

        public CriadorRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtém todos os criadores do banco
        /// Inclui os conteúdos criados por cada criador
        /// </summary>
        public List<Criador> GetAllCriadores()
        {
            try
            {
                var criadores = _context.Criadores
                    .Include(cr => cr.Conteudos) // Carrega os conteúdos do criador
                    .ToList();

                Console.WriteLine($"[CriadorRepository] Recuperados {criadores.Count} criadores");
                return criadores;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CriadorRepository] ERRO ao buscar criadores: {ex.Message}");
                return new List<Criador>();
            }
        }

        /// <summary>
        /// Obtém um criador específico pelo ID
        /// </summary>
        public Criador? GetCriadorByID(int id)
        {
            try
            {
                var criador = _context.Criadores
                    .Include(cr => cr.Conteudos)
                    .FirstOrDefault(cr => cr.ID == id);

                if (criador != null)
                {
                    Console.WriteLine($"[CriadorRepository] Criador ID {id} encontrado: {criador.Nome}");
                }
                else
                {
                    Console.WriteLine($"[CriadorRepository] Criador ID {id} não encontrado");
                }

                return criador;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CriadorRepository] ERRO ao buscar criador ID {id}: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Adiciona um novo criador ao banco
        /// </summary>
        public Criador AddCriador(Criador criador)
        {
            try
            {
                _context.Criadores.Add(criador);
                _context.SaveChanges();

                Console.WriteLine($"[CriadorRepository] Novo criador criado: ID {criador.ID}, Nome: {criador.Nome}");
                return criador;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CriadorRepository] ERRO ao adicionar criador: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Atualiza um criador existente
        /// </summary>
        public void UpdateCriador(Criador criador)
        {
            try
            {
                _context.Criadores.Update(criador);
                _context.SaveChanges();

                Console.WriteLine($"[CriadorRepository] Criador ID {criador.ID} atualizado");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CriadorRepository] ERRO ao atualizar criador: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Remove um criador do banco
        /// NOTA: Devido ao Cascade Delete, também remove todos os conteúdos do criador
        /// </summary>
        public bool DeleteCriador(int id)
        {
            try
            {
                var criador = _context.Criadores.Find(id);

                if (criador == null)
                {
                    Console.WriteLine($"[CriadorRepository] Criador ID {id} não encontrado para deletar");
                    return false;
                }

                _context.Criadores.Remove(criador);
                _context.SaveChanges();

                Console.WriteLine($"[CriadorRepository] Criador ID {id} deletado com sucesso");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CriadorRepository] ERRO ao deletar criador ID {id}: {ex.Message}");
                return false;
            }
        }
    }
}
