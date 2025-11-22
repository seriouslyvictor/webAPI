using Microsoft.EntityFrameworkCore;
using PlaylistAPI.Data;
using PlaylistAPI.Repositories;

/// <summary>
/// Program.cs - Ponto de entrada da aplicação
///
/// EXPLICAÇÃO PEDAGÓGICA:
/// Este arquivo configura TODA a aplicação:
/// 1. Registra serviços (DbContext, Repositories, etc.) - DEPENDENCY INJECTION
/// 2. Configura Swagger para documentação
/// 3. Define o pipeline de requisições (middleware)
/// 4. Inicia o servidor
/// </summary>

var builder = WebApplication.CreateBuilder(args);

// ===== 1. CONFIGURAÇÃO DO BANCO DE DADOS =====

/// <summary>
/// Registra o DbContext com SQLite
///
/// EXPLICAÇÃO:
/// - AddDbContext registra o AppDbContext no container de DI
/// /// - UseSqlite configura o Entity Framework para usar SQLite
/// - A connection string vem do appsettings.json
/// - O banco de dados será um arquivo local: PlaylistDB.db
/// </summary>
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ===== 2. REGISTRAR REPOSITORIES (Dependency Injection) =====

/// <summary>
/// Registra os repositories como serviços
///
/// EXPLICAÇÃO PEDAGÓGICA - DEPENDENCY INJECTION:
/// AddScoped = cria UMA instância por requisição HTTP
/// - Quando um controller precisa de PlaylistRepository, o ASP.NET cria automaticamente
/// - A mesma instância é reutilizada durante toda a requisição
/// - No fim da requisição, a instância é descartada
///
/// ALTERNATIVAS:
/// - AddSingleton: UMA instância para toda a aplicação (NÃO usar com DbContext!)
/// - AddTransient: cria NOVA instância toda vez que for requisitado
/// </summary>
builder.Services.AddScoped<PlaylistRepository>();
builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<ConteudoRepository>();
builder.Services.AddScoped<CriadorRepository>();

// ===== 3. CONFIGURAÇÃO DE CONTROLLERS =====

/// <summary>
/// Registra os controllers da aplicação
/// </summary>
builder.Services.AddControllers();

// ===== 4. CONFIGURAÇÃO DO SWAGGER =====

/// <summary>
/// Swagger = Ferramenta de documentação da API
///
/// EXPLICAÇÃO PEDAGÓGICA:
/// O Swagger gera uma interface web interativa onde você pode:
/// - Ver todos os endpoints da API
/// - Testar os endpoints diretamente no navegador
/// - Ver exemplos de requisições e respostas
///
/// Acesse em: http://localhost:PORTA/swagger
/// </summary>
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ===== 5. CONFIGURAÇÃO DE CORS =====

/// <summary>
/// CORS = Cross-Origin Resource Sharing
///
/// EXPLICAÇÃO PEDAGÓGICA - POR QUE PRECISAMOS DE CORS:
/// Por segurança, navegadores bloqueiam requisições de origens diferentes.
/// Exemplo: Se seu frontend roda em http://localhost:3000
///          e a API roda em http://localhost:5000
///          O navegador bloqueia as requisições.
///
/// CORS permite que você configure quais origens podem acessar sua API.
///
/// IMPORTANTE PARA ANDROID:
/// Apps Android não têm restrição de CORS, mas é bom configurar
/// para permitir testes via navegador e apps web.
/// </summary>
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()      // Permite qualquer origem (para desenvolvimento)
              .AllowAnyMethod()       // Permite GET, POST, PUT, DELETE, etc.
              .AllowAnyHeader();      // Permite qualquer header
    });
});

// ===== 6. BUILD DA APLICAÇÃO =====

/// <summary>
/// Constrói a aplicação com todas as configurações acima
/// </summary>
var app = builder.Build();

// ===== 7. PIPELINE DE MIDDLEWARE =====

/// <summary>
/// EXPLICAÇÃO PEDAGÓGICA - MIDDLEWARE:
/// Middleware são "camadas" que processam cada requisição.
/// A ordem importa! Cada requisição passa por estes middlewares na ordem definida:
///
/// Requisição → CORS → HTTPS → Controllers → Resposta
/// </summary>

// 7.1 Swagger (apenas em desenvolvimento)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Playlist API v1");
        options.RoutePrefix = string.Empty; // Swagger na raiz: http://localhost:PORTA/
    });
}

// 7.2 CORS
app.UseCors("AllowAll");

// 7.3 Redirecionamento HTTPS
app.UseHttpsRedirection();

// 7.4 Mapeia os controllers
app.MapControllers();

// ===== 8. CRIAR BANCO DE DADOS AUTOMATICAMENTE =====

/// <summary>
/// Garante que o banco de dados seja criado
///
/// EXPLICAÇÃO PEDAGÓGICA:
/// Na primeira vez que rodar a aplicação, o banco não existe.
/// Este código cria o banco de dados automaticamente com os dados iniciais (seed data).
///
/// NOTA: Em produção, você usaria Migrations em vez de EnsureCreated.
/// Mas para aprendizado, EnsureCreated é mais simples.
/// </summary>
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Cria o banco de dados se não existir
    dbContext.Database.EnsureCreated();

    Console.WriteLine("========================================");
    Console.WriteLine("✅ Banco de dados verificado/criado!");
    Console.WriteLine("========================================");
}

// ===== 9. INICIA O SERVIDOR =====

/// <summary>
/// Mensagem de boas-vindas
/// </summary>
Console.WriteLine();
Console.WriteLine("🎵 PLAYLIST API - Projeto Pedagógico");
Console.WriteLine("========================================");
Console.WriteLine("📚 API para gerenciamento de playlists");
Console.WriteLine("💾 Banco de Dados: SQLite");
Console.WriteLine("📖 Documentação: Swagger UI");
Console.WriteLine("========================================");
Console.WriteLine();
Console.WriteLine("🌐 Para acessar o Swagger:");
Console.WriteLine("   https://localhost:{PORT}/");
Console.WriteLine();
Console.WriteLine("📱 Todos os endpoints estão abertos!");
Console.WriteLine("   Sem necessidade de autenticação");
Console.WriteLine("========================================");
Console.WriteLine();

app.Run();

/// <summary>
/// RESUMO PEDAGÓGICO - O QUE ACONTECE QUANDO RODAR:
///
/// 1. ✅ Aplicação inicia
/// 2. ✅ Conecta ao banco de dados SQLite (PlaylistDB.db)
/// 3. ✅ Cria o banco se não existir (com dados iniciais)
/// 4. ✅ Inicia o servidor web
/// 5. ✅ Swagger fica disponível na raiz do site
/// 6. ✅ Todos os endpoints ficam disponíveis em /api/*
///
/// CREDENCIAIS DE TESTE (dados iniciais):
/// Email: joao@email.com
/// Senha: senha123
///
/// Email: maria@email.com
/// Senha: senha456
/// </summary>
