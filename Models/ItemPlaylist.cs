namespace PlaylistAPI.Models
{
    /// <summary>
    /// Tabela de junção (Junction Table) para relacionamento Many-to-Many
    /// Conecta Playlists com Conteúdos
    ///
    /// EXPLICAÇÃO PEDAGÓGICA:
    /// - Uma PLAYLIST pode ter VÁRIOS conteúdos
    /// - Um CONTEÚDO pode estar em VÁRIAS playlists
    /// - Para isso, precisamos de uma tabela intermediária (ItemPlaylist)
    /// - Cada registro aqui representa "conteúdo X está na playlist Y"
    /// </summary>
    public class ItemPlaylist
    {
        /// <summary>
        /// ID da playlist (parte da chave primária composta)
        /// Aponta para qual playlist este item pertence
        /// </summary>
        public int PlaylistID { get; set; }

        /// <summary>
        /// Navigation Property - referência à playlist
        /// Permite acessar informações da playlist
        /// </summary>
        public Playlist Playlist { get; set; } = null!;

        /// <summary>
        /// ID do conteúdo (parte da chave primária composta)
        /// Aponta para qual conteúdo está na playlist
        /// </summary>
        public int ConteudoID { get; set; }

        /// <summary>
        /// Navigation Property - referência ao conteúdo
        /// Permite acessar informações do conteúdo
        /// </summary>
        public Conteudo Conteudo { get; set; } = null!;

        /// <summary>
        /// NOTA PEDAGÓGICA:
        /// A chave primária desta tabela é COMPOSTA (PlaylistID + ConteudoID)
        /// Isso significa que a combinação dos dois IDs deve ser única
        /// Configuraremos isso no DbContext usando Fluent API
        /// </summary>
    }
}
