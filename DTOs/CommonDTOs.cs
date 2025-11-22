namespace PlaylistAPI.DTOs
{
    /// <summary>
    /// DTOs simplificados compartilhados para evitar referências circulares
    /// </summary>

    /// <summary>
    /// Versão simplificada de Playlist (sem conteúdos nem usuário completo)
    /// Usado quando listamos playlists dentro de um usuário
    /// </summary>
    public class PlaylistSimpleDTO
    {
        public int ID { get; set; }
        public string Nome { get; set; } = string.Empty;
    }

    /// <summary>
    /// Versão simplificada de Conteúdo (sem criador completo)
    /// Usado quando listamos conteúdos dentro de um criador
    /// </summary>
    public class ConteudoSimpleDTO
    {
        public int ID { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO genérico para mensagens de resposta
    /// </summary>
    public class MessageResponseDTO
    {
        public string Message { get; set; } = string.Empty;
        public bool Success { get; set; }
    }

    /// <summary>
    /// DTO para erros
    /// </summary>
    public class ErrorResponseDTO
    {
        public string Error { get; set; } = string.Empty;
        public int StatusCode { get; set; }
    }
}
