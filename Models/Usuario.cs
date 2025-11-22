namespace PlaylistAPI.Models
{
    /// <summary>
    /// Representa um usuário no sistema
    /// Um usuário pode criar várias playlists
    /// </summary>
    public class Usuario
    {
        /// <summary>
        /// Identificador único do usuário (chave primária)
        /// Gerado automaticamente pelo banco de dados
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// Nome completo do usuário
        /// Exemplo: "João Silva"
        /// </summary>
        public string Nome { get; set; } = string.Empty;

        /// <summary>
        /// Email do usuário (também usado para login)
        /// Deve ser único no sistema
        /// Exemplo: "joao@email.com"
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Senha do usuário
        /// NOTA PEDAGÓGICA: Em produção, esta senha deveria ser criptografada (hash)
        /// usando algoritmos como BCrypt, mas mantemos simples para aprendizado
        /// </summary>
        public string Senha { get; set; } = string.Empty;

        /// <summary>
        /// Coleção de playlists criadas por este usuário
        /// Relacionamento: Um usuário pode ter VÁRIAS playlists (1:N)
        /// Navigation Property - permite acessar as playlists do usuário via Entity Framework
        /// </summary>
        public List<Playlist> Playlists { get; set; } = new List<Playlist>();
    }
}
