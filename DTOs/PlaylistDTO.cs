namespace PlaylistAPI.DTOs
{
    /// <summary>
    /// DTO (Data Transfer Object) para retornar informações de Playlist pela API
    ///
    /// EXPLICAÇÃO PEDAGÓGICA - POR QUE USAR DTOs?
    ///
    /// 1. EVITAR REFERÊNCIAS CIRCULARES:
    ///    Usuario -> Playlist -> Usuario (loop infinito no JSON)
    ///
    /// 2. EXPOR APENAS DADOS NECESSÁRIOS:
    ///    Não queremos enviar senhas, IDs internos, etc.
    ///
    /// 3. SIMPLIFICAR RESPOSTA DA API:
    ///    A resposta JSON fica mais limpa e fácil de usar no front-end/app
    ///
    /// 4. SEPARAÇÃO DE RESPONSABILIDADES:
    ///    Model = representa o banco de dados
    ///    DTO = representa a comunicação da API
    /// </summary>
    public class PlaylistDTO
    {
        public int ID { get; set; }
        public string Nome { get; set; } = string.Empty;

        /// <summary>
        /// Informações básicas do usuário dono da playlist
        /// </summary>
        public UsuarioSimpleDTO Usuario { get; set; } = null!;

        /// <summary>
        /// Lista de conteúdos na playlist
        /// </summary>
        public List<ConteudoDTO> Conteudos { get; set; } = new List<ConteudoDTO>();
    }

    /// <summary>
    /// DTO para criar uma nova playlist (não precisa de ID, será gerado pelo banco)
    /// </summary>
    public class CreatePlaylistDTO
    {
        /// <summary>
        /// Nome da playlist
        /// Exemplo: "Minhas Favoritas"
        /// </summary>
        public string Nome { get; set; } = string.Empty;

        /// <summary>
        /// ID do usuário que está criando a playlist
        /// Normalmente vem do token JWT do usuário logado
        /// </summary>
        public int UsuarioID { get; set; }
    }

    /// <summary>
    /// DTO para atualizar uma playlist existente
    /// </summary>
    public class UpdatePlaylistDTO
    {
        /// <summary>
        /// Novo nome da playlist
        /// </summary>
        public string Nome { get; set; } = string.Empty;
    }
}
