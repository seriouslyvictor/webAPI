namespace PlaylistAPI.DTOs
{
    /// <summary>
    /// DTO para requisição de login
    /// </summary>
    public class LoginDTO
    {
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO para resposta de login (contém o token JWT)
    /// </summary>
    public class LoginResponseDTO
    {
        /// <summary>
        /// Token JWT para autenticação nas próximas requisições
        /// O app/front-end deve enviar este token no header Authorization
        /// </summary>
        public string Token { get; set; } = string.Empty;

        /// <summary>
        /// Informações básicas do usuário logado
        /// </summary>
        public UsuarioSimpleDTO Usuario { get; set; } = null!;

        /// <summary>
        /// Mensagem de sucesso
        /// </summary>
        public string Message { get; set; } = "Login realizado com sucesso";
    }

    /// <summary>
    /// DTO para registro de novo usuário
    /// Reutiliza o CreateUsuarioDTO
    /// </summary>
    public class RegisterDTO
    {
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
    }
}
