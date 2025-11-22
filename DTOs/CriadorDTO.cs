namespace PlaylistAPI.DTOs
{
    /// <summary>
    /// DTO completo de Criador
    /// </summary>
    public class CriadorDTO
    {
        public int ID { get; set; }
        public string Nome { get; set; } = string.Empty;

        /// <summary>
        /// Lista simplificada de conteúdos criados
        /// </summary>
        public List<ConteudoSimpleDTO> Conteudos { get; set; } = new List<ConteudoSimpleDTO>();
    }

    /// <summary>
    /// DTO simplificado de Criador (usado dentro de outras respostas)
    /// </summary>
    public class CriadorSimpleDTO
    {
        public int ID { get; set; }
        public string Nome { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO para criar novo criador
    /// </summary>
    public class CreateCriadorDTO
    {
        public string Nome { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO para atualizar criador existente
    /// </summary>
    public class UpdateCriadorDTO
    {
        public string Nome { get; set; } = string.Empty;
    }
}
