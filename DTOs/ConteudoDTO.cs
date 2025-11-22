namespace PlaylistAPI.DTOs
{
    /// <summary>
    /// DTO completo de Conteúdo
    /// </summary>
    public class ConteudoDTO
    {
        public int ID { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;

        /// <summary>
        /// Informações do criador do conteúdo
        /// </summary>
        public CriadorSimpleDTO Criador { get; set; } = null!;
    }

    /// <summary>
    /// DTO para criar novo conteúdo
    /// </summary>
    public class CreateConteudoDTO
    {
        public string Titulo { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public int CriadorID { get; set; }
    }

    /// <summary>
    /// DTO para atualizar conteúdo existente
    /// </summary>
    public class UpdateConteudoDTO
    {
        public string Titulo { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public int CriadorID { get; set; }
    }
}
