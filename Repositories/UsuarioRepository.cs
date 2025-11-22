using Microsoft.EntityFrameworkCore;
using PlaylistAPI.Data;
using PlaylistAPI.Models;

namespace PlaylistAPI.Repositories
{
    /// <summary>
    /// Repositório para gerenciar operações de Usuario no banco de dados
    /// Segue o mesmo padrão do PlaylistRepository
    /// </summary>
    public class UsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtém todos os usuários do banco
        /// Inclui as playlists de cada usuário
        /// </summary>
        public List<Usuario> GetAllUsuarios()
        {
            try
            {
                var usuarios = _context.Usuarios
                    .Include(u => u.Playlists) // Carrega as playlists do usuário
                    .ToList();

                Console.WriteLine($"[UsuarioRepository] Recuperados {usuarios.Count} usuários");
                return usuarios;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UsuarioRepository] ERRO ao buscar usuários: {ex.Message}");
                return new List<Usuario>();
            }
        }

        /// <summary>
        /// Obtém um usuário específico pelo ID
        /// </summary>
        public Usuario? GetUsuarioByID(int id)
        {
            try
            {
                var usuario = _context.Usuarios
                    .Include(u => u.Playlists)
                    .FirstOrDefault(u => u.ID == id);

                if (usuario != null)
                {
                    Console.WriteLine($"[UsuarioRepository] Usuário ID {id} encontrado: {usuario.Nome}");
                }
                else
                {
                    Console.WriteLine($"[UsuarioRepository] Usuário ID {id} não encontrado");
                }

                return usuario;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UsuarioRepository] ERRO ao buscar usuário ID {id}: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Busca usuário por email (usado para login)
        /// </summary>
        public Usuario? GetUsuarioByEmail(string email)
        {
            try
            {
                var usuario = _context.Usuarios
                    .FirstOrDefault(u => u.Email == email);

                if (usuario != null)
                {
                    Console.WriteLine($"[UsuarioRepository] Usuário encontrado pelo email: {email}");
                }
                else
                {
                    Console.WriteLine($"[UsuarioRepository] Nenhum usuário com email: {email}");
                }

                return usuario;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UsuarioRepository] ERRO ao buscar usuário por email: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Adiciona um novo usuário ao banco
        /// </summary>
        public Usuario AddUsuario(Usuario usuario)
        {
            try
            {
                _context.Usuarios.Add(usuario);
                _context.SaveChanges();

                Console.WriteLine($"[UsuarioRepository] Novo usuário criado: ID {usuario.ID}, Nome: {usuario.Nome}");
                return usuario;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UsuarioRepository] ERRO ao adicionar usuário: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Atualiza um usuário existente
        /// </summary>
        public void UpdateUsuario(Usuario usuario)
        {
            try
            {
                _context.Usuarios.Update(usuario);
                _context.SaveChanges();

                Console.WriteLine($"[UsuarioRepository] Usuário ID {usuario.ID} atualizado");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UsuarioRepository] ERRO ao atualizar usuário: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Remove um usuário do banco
        /// NOTA: Devido ao Cascade Delete, também remove todas as playlists do usuário
        /// </summary>
        public bool DeleteUsuario(int id)
        {
            try
            {
                var usuario = _context.Usuarios.Find(id);

                if (usuario == null)
                {
                    Console.WriteLine($"[UsuarioRepository] Usuário ID {id} não encontrado para deletar");
                    return false;
                }

                _context.Usuarios.Remove(usuario);
                _context.SaveChanges();

                Console.WriteLine($"[UsuarioRepository] Usuário ID {id} deletado com sucesso");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UsuarioRepository] ERRO ao deletar usuário ID {id}: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Verifica se um email já está cadastrado (útil para validação no registro)
        /// </summary>
        public bool EmailExists(string email)
        {
            try
            {
                return _context.Usuarios.Any(u => u.Email == email);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UsuarioRepository] ERRO ao verificar email: {ex.Message}");
                return false;
            }
        }
    }
}
