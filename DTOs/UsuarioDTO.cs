namespace PlaylistAPI.DTOs
{
    /// <summary>
    /// DTO completo de Usuário (sem a senha!)
    /// </summary>
    public class UsuarioDTO
    {
        public int ID { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // NOTA: Não incluímos a senha por segurança!

        /// <summary>
        /// Lista simplificada de playlists do usuário
        /// </summary>
        public List<PlaylistSimpleDTO> Playlists { get; set; } = new List<PlaylistSimpleDTO>();
    }

    /// <summary>
    /// DTO simplificado de Usuário (usado dentro de outras respostas)
    /// </summary>
    public class UsuarioSimpleDTO
    {
        public int ID { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO para criar/registrar um novo usuário
    /// </summary>
    public class CreateUsuarioDTO
    {
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO para atualizar informações do usuário
    /// </summary>
    public class UpdateUsuarioDTO
    {
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        // Se quiser alterar a senha, pode adicionar aqui
    }
}
