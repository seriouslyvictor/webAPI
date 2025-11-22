using Microsoft.EntityFrameworkCore;
using PlaylistAPI.Models;

namespace PlaylistAPI.Data
{
    /// <summary>
    /// Contexto do banco de dados - Classe principal do Entity Framework
    ///
    /// EXPLICAÇÃO PEDAGÓGICA:
    /// O DbContext é como uma "ponte" entre seu código C# e o banco de dados.
    /// Ele gerencia:
    /// - Conexão com o banco de dados
    /// - Mapeamento de classes C# para tabelas SQL
    /// - Rastreamento de mudanças nos objetos
    /// - Execução de queries (SELECT, INSERT, UPDATE, DELETE)
    /// </summary>
    public class AppDbContext : DbContext
    {
        /// <summary>
        /// Construtor - recebe as opções de configuração do banco de dados
        /// Essas opções são injetadas automaticamente pelo ASP.NET Core
        /// </summary>
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // ===== DBSETS - REPRESENTAM AS TABELAS DO BANCO DE DADOS =====

        /// <summary>
        /// Tabela de Usuários
        /// Permite fazer queries como: Usuarios.Where(u => u.Email == "teste@email.com")
        /// </summary>
        public DbSet<Usuario> Usuarios { get; set; }

        /// <summary>
        /// Tabela de Criadores
        /// </summary>
        public DbSet<Criador> Criadores { get; set; }

        /// <summary>
        /// Tabela de Conteúdos
        /// </summary>
        public DbSet<Conteudo> Conteudos { get; set; }

        /// <summary>
        /// Tabela de Playlists
        /// </summary>
        public DbSet<Playlist> Playlists { get; set; }

        /// <summary>
        /// Tabela de ItemPlaylist (junção entre Playlist e Conteudo)
        /// </summary>
        public DbSet<ItemPlaylist> ItemPlaylists { get; set; }

        /// <summary>
        /// Método OnModelCreating - Configura o modelo do banco de dados
        ///
        /// EXPLICAÇÃO PEDAGÓGICA:
        /// Aqui definimos regras especiais que o Entity Framework não pode descobrir sozinho:
        /// - Chaves primárias compostas
        /// - Relacionamentos entre tabelas
        /// - Dados iniciais (seed data)
        /// - Restrições e validações
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== CONFIGURAÇÃO DA TABELA ITEMPLAYLIST =====

            /// <summary>
            /// Configuração da chave primária composta
            /// ItemPlaylist usa dois campos como chave primária (PlaylistID + ConteudoID)
            /// Isso garante que o mesmo conteúdo não seja adicionado duas vezes na mesma playlist
            /// </summary>
            modelBuilder.Entity<ItemPlaylist>()
                .HasKey(ip => new { ip.PlaylistID, ip.ConteudoID });

            /// <summary>
            /// Configuração do relacionamento: ItemPlaylist -> Playlist
            /// - Um ItemPlaylist pertence a UMA Playlist
            /// - Uma Playlist tem VÁRIOS ItemPlaylists
            /// - Se deletar uma Playlist, todos os ItemPlaylists relacionados são deletados (Cascade)
            /// </summary>
            modelBuilder.Entity<ItemPlaylist>()
                .HasOne(ip => ip.Playlist)
                .WithMany(p => p.ItemPlaylists)
                .HasForeignKey(ip => ip.PlaylistID)
                .OnDelete(DeleteBehavior.Cascade);

            /// <summary>
            /// Configuração do relacionamento: ItemPlaylist -> Conteudo
            /// - Um ItemPlaylist pertence a UM Conteudo
            /// - Um Conteudo tem VÁRIOS ItemPlaylists
            /// - Se deletar um Conteudo, todos os ItemPlaylists relacionados são deletados (Cascade)
            /// </summary>
            modelBuilder.Entity<ItemPlaylist>()
                .HasOne(ip => ip.Conteudo)
                .WithMany(c => c.ItemPlaylists)
                .HasForeignKey(ip => ip.ConteudoID)
                .OnDelete(DeleteBehavior.Cascade);

            // ===== CONFIGURAÇÃO DA TABELA PLAYLIST =====

            /// <summary>
            /// Configuração do relacionamento: Playlist -> Usuario
            /// - Uma Playlist pertence a UM Usuario
            /// - Um Usuario tem VÁRIAS Playlists
            /// - Se deletar um Usuario, todas as suas Playlists são deletadas (Cascade)
            /// </summary>
            modelBuilder.Entity<Playlist>()
                .HasOne(p => p.Usuario)
                .WithMany(u => u.Playlists)
                .HasForeignKey(p => p.UsuarioID)
                .OnDelete(DeleteBehavior.Cascade);

            // ===== CONFIGURAÇÃO DA TABELA CONTEUDO =====

            /// <summary>
            /// Configuração do relacionamento: Conteudo -> Criador
            /// - Um Conteudo pertence a UM Criador
            /// - Um Criador tem VÁRIOS Conteudos
            /// - Se deletar um Criador, todos os seus Conteudos são deletados (Cascade)
            /// </summary>
            modelBuilder.Entity<Conteudo>()
                .HasOne(c => c.Criador)
                .WithMany(cr => cr.Conteudos)
                .HasForeignKey(c => c.CriadorID)
                .OnDelete(DeleteBehavior.Cascade);

            // ===== DADOS INICIAIS (SEED DATA) PARA TESTES =====

            /// <summary>
            /// SEED DATA - Dados iniciais para facilitar os testes
            ///
            /// EXPLICAÇÃO PEDAGÓGICA:
            /// Quando o banco de dados for criado, ele já virá com alguns dados de exemplo.
            /// Isso facilita o aprendizado e os testes, sem precisar criar tudo manualmente.
            ///
            /// NOTA: Em produção, os dados iniciais geralmente são diferentes
            /// (usuário administrador, configurações padrão, etc.)
            /// </summary>

            // Seed: Criadores
            modelBuilder.Entity<Criador>().HasData(
                new Criador { ID = 1, Nome = "Artista Exemplo 1" },
                new Criador { ID = 2, Nome = "Canal de Podcast" },
                new Criador { ID = 3, Nome = "Banda Famosa" }
            );

            // Seed: Conteúdos
            modelBuilder.Entity<Conteudo>().HasData(
                new Conteudo { ID = 1, Titulo = "Música Relaxante", Tipo = "Música", CriadorID = 1 },
                new Conteudo { ID = 2, Titulo = "Episódio sobre Tecnologia", Tipo = "Podcast", CriadorID = 2 },
                new Conteudo { ID = 3, Titulo = "Rock Clássico", Tipo = "Música", CriadorID = 3 },
                new Conteudo { ID = 4, Titulo = "Música para Estudar", Tipo = "Música", CriadorID = 1 },
                new Conteudo { ID = 5, Titulo = "Entrevista Motivacional", Tipo = "Podcast", CriadorID = 2 }
            );

            // Seed: Usuários (com senhas simples para aprendizado)
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    ID = 1,
                    Nome = "João Silva",
                    Email = "joao@email.com",
                    Senha = "senha123" // NOTA: Em produção, use hash!
                },
                new Usuario
                {
                    ID = 2,
                    Nome = "Maria Santos",
                    Email = "maria@email.com",
                    Senha = "senha456" // NOTA: Em produção, use hash!
                }
            );

            // Seed: Playlists
            modelBuilder.Entity<Playlist>().HasData(
                new Playlist { ID = 1, Nome = "Minhas Favoritas", UsuarioID = 1 },
                new Playlist { ID = 2, Nome = "Para Estudar", UsuarioID = 1 },
                new Playlist { ID = 3, Nome = "Relaxamento", UsuarioID = 2 }
            );

            // Seed: ItemPlaylists (relacionamento entre playlists e conteúdos)
            modelBuilder.Entity<ItemPlaylist>().HasData(
                // Playlist "Minhas Favoritas" tem: Música Relaxante e Rock Clássico
                new ItemPlaylist { PlaylistID = 1, ConteudoID = 1 },
                new ItemPlaylist { PlaylistID = 1, ConteudoID = 3 },

                // Playlist "Para Estudar" tem: Música para Estudar e Música Relaxante
                new ItemPlaylist { PlaylistID = 2, ConteudoID = 4 },
                new ItemPlaylist { PlaylistID = 2, ConteudoID = 1 },

                // Playlist "Relaxamento" tem: Música Relaxante e Entrevista Motivacional
                new ItemPlaylist { PlaylistID = 3, ConteudoID = 1 },
                new ItemPlaylist { PlaylistID = 3, ConteudoID = 5 }
            );

            /// <summary>
            /// RESULTADO ESPERADO:
            /// Quando rodar a aplicação pela primeira vez, o banco terá:
            /// - 3 Criadores
            /// - 5 Conteúdos
            /// - 2 Usuários
            /// - 3 Playlists
            /// - 6 relações entre playlists e conteúdos
            ///
            /// Isso permite testar imediatamente sem precisar cadastrar tudo!
            /// </summary>
        }
    }
}
