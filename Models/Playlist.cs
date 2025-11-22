namespace PlaylistAPI.Models
{
    /// <summary>
    /// Representa uma playlist criada por um usuário
    /// Uma playlist contém vários conteúdos organizados pelo usuário
    /// </summary>
    public class Playlist
    {
        /// <summary>
        /// Identificador único da playlist (chave primária)
        /// Gerado automaticamente pelo banco de dados
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// Nome da playlist
        /// Exemplos: "Músicas para Estudar", "Favoritas 2024", "Workout Mix"
        /// </summary>
        public string Nome { get; set; } = string.Empty;

        /// <summary>
        /// ID do usuário que criou esta playlist (chave estrangeira)
        /// Relacionamento: Muitas playlists pertencem a UM usuário (N:1)
        /// </summary>
        public int UsuarioID { get; set; }

        /// <summary>
        /// Navigation Property - referência ao usuário que criou esta playlist
        /// Permite acessar informações do usuário através da playlist
        /// Exemplo: playlist.Usuario.Nome
        /// </summary>
        public Usuario Usuario { get; set; } = null!;

        /// <summary>
        /// Coleção de ItemPlaylist que conectam esta playlist aos conteúdos
        /// Relacionamento Many-to-Many através da tabela ItemPlaylist
        /// Uma playlist pode ter VÁRIOS conteúdos
        /// </summary>
        public List<ItemPlaylist> ItemPlaylists { get; set; } = new List<ItemPlaylist>();
    }
}
