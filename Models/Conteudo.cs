namespace PlaylistAPI.Models
{
    /// <summary>
    /// Representa um conteúdo (música, vídeo, podcast, etc.)
    /// Um conteúdo é criado por um criador e pode aparecer em várias playlists
    /// </summary>
    public class Conteudo
    {
        /// <summary>
        /// Identificador único do conteúdo (chave primária)
        /// Gerado automaticamente pelo banco de dados
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// Título do conteúdo
        /// Exemplos: "Nome da Música", "Título do Vídeo", "Episódio do Podcast"
        /// </summary>
        public string Titulo { get; set; } = string.Empty;

        /// <summary>
        /// Tipo do conteúdo
        /// Exemplos: "Música", "Vídeo", "Podcast", "Audiobook"
        /// Permite categorizar diferentes tipos de mídia
        /// </summary>
        public string Tipo { get; set; } = string.Empty;

        /// <summary>
        /// ID do criador que criou este conteúdo (chave estrangeira)
        /// Relacionamento: Muitos conteúdos pertencem a UM criador (N:1)
        /// </summary>
        public int CriadorID { get; set; }

        /// <summary>
        /// Navigation Property - referência ao criador deste conteúdo
        /// Permite acessar informações do criador através do conteúdo
        /// Exemplo: conteudo.Criador.Nome
        /// </summary>
        public Criador Criador { get; set; } = null!;

        /// <summary>
        /// Coleção de ItemPlaylist que conectam este conteúdo às playlists
        /// Relacionamento Many-to-Many através da tabela ItemPlaylist
        /// Um conteúdo pode estar em VÁRIAS playlists
        /// </summary>
        public List<ItemPlaylist> ItemPlaylists { get; set; } = new List<ItemPlaylist>();
    }
}
