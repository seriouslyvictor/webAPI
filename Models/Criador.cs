namespace PlaylistAPI.Models
{
    /// <summary>
    /// Representa um criador de conteúdo (artista, canal, etc.)
    /// Um criador pode criar vários conteúdos (músicas, vídeos, etc.)
    /// </summary>
    public class Criador
    {
        /// <summary>
        /// Identificador único do criador (chave primária)
        /// Gerado automaticamente pelo banco de dados
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// Nome do criador
        /// Exemplos: "Artista Musical", "Canal do YouTube", "Podcaster"
        /// </summary>
        public string Nome { get; set; } = string.Empty;

        /// <summary>
        /// Coleção de conteúdos criados por este criador
        /// Relacionamento: Um criador pode ter VÁRIOS conteúdos (1:N)
        /// Navigation Property - permite acessar os conteúdos do criador
        /// </summary>
        public List<Conteudo> Conteudos { get; set; } = new List<Conteudo>();
    }
}
