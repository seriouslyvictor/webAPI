# 🎵 Playlist API - Projeto Pedagógico

API RESTful **simplificada** para gerenciamento de playlists desenvolvida em C# com ASP.NET Core, Entity Framework e SQLite.

## 📋 Sobre o Projeto

Este projeto é uma API educacional que demonstra conceitos fundamentais de desenvolvimento web backend:
- **CRUD Completo** para todas as entidades
- **Login e Registro** simplificados (sem tokens)
- **Repository Pattern** com métodos de instância
- **Entity Framework Core** com SQLite
- **Documentação Swagger** interativa
- **CORS** configurado para apps mobile e web

> **Nota Pedagógica:** Esta API foi simplificada para facilitar o aprendizado. Todos os endpoints estão abertos (sem autenticação por token). Para produção, você deve implementar autenticação apropriada.

## 🏗️ Arquitetura

```
PlaylistAPI/
├── Models/              # Entidades do banco de dados
│   ├── Usuario.cs
│   ├── Playlist.cs
│   ├── Conteudo.cs
│   ├── Criador.cs
│   └── ItemPlaylist.cs
├── Data/                # DbContext e configuração do banco
│   └── AppDbContext.cs
├── Repositories/        # Padrão Repository (métodos de instância)
│   ├── PlaylistRepository.cs
│   ├── UsuarioRepository.cs
│   ├── ConteudoRepository.cs
│   └── CriadorRepository.cs
├── DTOs/                # Data Transfer Objects
│   ├── PlaylistDTO.cs
│   ├── UsuarioDTO.cs
│   ├── ConteudoDTO.cs
│   ├── CriadorDTO.cs
│   ├── AuthDTO.cs
│   └── CommonDTOs.cs
├── Controllers/         # Controladores da API
│   ├── AuthController.cs        (Login/Registro simplificado)
│   ├── PlaylistsController.cs
│   ├── UsuariosController.cs
│   ├── ConteudosController.cs
│   └── CriadoresController.cs
└── Program.cs           # Configuração e ponto de entrada
```

## 🗄️ Modelo de Dados (ER)

```
┌─────────────┐       ┌──────────────┐       ┌────────────┐
│  Usuario    │1    N │  Playlist    │ N   N │  Conteudo  │
├─────────────┤───────┤──────────────┤───────┼────────────┤
│ ID          │       │ ID           │       │ ID         │
│ Nome        │       │ Nome         │       │ Titulo     │
│ Email       │       │ UsuarioID    │       │ Tipo       │
│ Senha       │       │              │       │ CriadorID  │
└─────────────┘       └──────────────┘       └────────────┘
                              │                      │
                              │                      │ N
                              │                      │
                              │                      │ 1
                              │              ┌────────────┐
                              │              │  Criador   │
                              │              ├────────────┤
                      ┌───────┴────────┐     │ ID         │
                      │ ItemPlaylist   │     │ Nome       │
                      ├────────────────┤     └────────────┘
                      │ PlaylistID (PK)│
                      │ ConteudoID (PK)│
                      └────────────────┘
```

## 🚀 Como Executar

### Pré-requisitos
- **.NET SDK 9.0** ou superior
- Editor de código (Visual Studio, VS Code, Rider)

### Passos

1. **Clone ou navegue até o diretório do projeto**
   ```bash
   cd webAPI
   ```

2. **Restaure os pacotes NuGet**
   ```bash
   dotnet restore
   ```

3. **Execute a aplicação**
   ```bash
   dotnet run
   ```

4. **Acesse o Swagger UI**
   - Abra seu navegador em: `http://localhost:5077/`
   - A documentação interativa da API estará disponível
   - **Todos os endpoints estão abertos - não precisa autenticação!**

5. **O banco de dados é criado automaticamente**
   - Na primeira execução, o arquivo `PlaylistDB.db` será criado
   - Dados iniciais (seed data) são inseridos automaticamente

## 📚 Testando a API no Swagger

### Passo a Passo Simples:

1. **Acesse** `http://localhost:5077/` no navegador
2. **Todos os endpoints estão disponíveis imediatamente!**
3. **Teste qualquer endpoint** clicando em "Try it out"

**Exemplos:**

**Ver todas as playlists:**
- Expanda `GET /api/playlists`
- Clique "Try it out" → "Execute"

**Criar nova playlist:**
- Expanda `POST /api/playlists`
- Clique "Try it out"
- Digite:
  ```json
  {
    "nome": "Minha Playlist",
    "usuarioID": 1
  }
  ```
- Clique "Execute"

**Fazer login (opcional - apenas retorna dados do usuário):**
- Expanda `POST /api/auth/login`
- Clique "Try it out"
- Use:
  ```json
  {
    "email": "joao@email.com",
    "senha": "senha123"
  }
  ```
- Clique "Execute"

## 📱 Usando no Android (ou qualquer app mobile)

### Fluxo Simplificado

#### 1. Login (Opcional)

**Requisição:**
```http
POST http://localhost:5077/api/auth/login
Content-Type: application/json

{
  "email": "joao@email.com",
  "senha": "senha123"
}
```

**Resposta:**
```json
{
  "usuario": {
    "id": 1,
    "nome": "João Silva",
    "email": "joao@email.com"
  },
  "message": "Login realizado com sucesso"
}
```

#### 2. Usar a API

**Não precisa de tokens!** Apenas faça as requisições normalmente:

```http
GET http://localhost:5077/api/playlists
```

```http
POST http://localhost:5077/api/playlists
Content-Type: application/json

{
  "nome": "Nova Playlist",
  "usuarioID": 1
}
```

### Exemplo Android (Retrofit + Kotlin)

```kotlin
// Definir a interface da API
interface PlaylistAPI {
    @POST("auth/login")
    suspend fun login(@Body credentials: LoginDTO): LoginResponseDTO

    @GET("playlists")
    suspend fun getPlaylists(): List<PlaylistDTO>

    @POST("playlists")
    suspend fun createPlaylist(@Body playlist: CreatePlaylistDTO): PlaylistDTO
}

// Usar no código
val api = Retrofit.Builder()
    .baseUrl("http://10.0.2.2:5077/api/")  // Use 10.0.2.2 no emulador Android
    .addConverterFactory(GsonConverterFactory.create())
    .build()
    .create(PlaylistAPI::class.java)

// Login (opcional - apenas para validar credenciais)
val loginResponse = api.login(LoginDTO("joao@email.com", "senha123"))
val usuarioId = loginResponse.usuario.id

// Salvar ID do usuário
sharedPreferences.edit().putInt("usuarioId", usuarioId).apply()

// Usar API diretamente
val playlists = api.getPlaylists()
```

## 🔗 Endpoints Disponíveis

### Autenticação (Não obrigatória)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| POST | `/api/auth/login` | Validar email e senha |
| POST | `/api/auth/register` | Registrar novo usuário |

### Playlists (Aberto - sem autenticação)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/playlists` | Listar todas as playlists |
| GET | `/api/playlists/{id}` | Buscar playlist por ID |
| POST | `/api/playlists` | Criar nova playlist |
| PUT | `/api/playlists/{id}` | Atualizar playlist |
| DELETE | `/api/playlists/{id}` | Deletar playlist |
| POST | `/api/playlists/{id}/conteudos/{conteudoId}` | Adicionar conteúdo à playlist |

### Usuários (Aberto - sem autenticação)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/usuarios` | Listar todos os usuários |
| GET | `/api/usuarios/{id}` | Buscar usuário por ID |
| PUT | `/api/usuarios/{id}` | Atualizar usuário |
| DELETE | `/api/usuarios/{id}` | Deletar usuário |

### Conteúdos (Aberto - sem autenticação)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/conteudos` | Listar todos os conteúdos |
| GET | `/api/conteudos/{id}` | Buscar conteúdo por ID |
| POST | `/api/conteudos` | Criar novo conteúdo |
| PUT | `/api/conteudos/{id}` | Atualizar conteúdo |
| DELETE | `/api/conteudos/{id}` | Deletar conteúdo |

### Criadores (Aberto - sem autenticação)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/criadores` | Listar todos os criadores |
| GET | `/api/criadores/{id}` | Buscar criador por ID |
| POST | `/api/criadores` | Criar novo criador |
| PUT | `/api/criadores/{id}` | Atualizar criador |
| DELETE | `/api/criadores/{id}` | Deletar criador |

## 🧪 Dados de Teste (Seed Data)

### Usuários
- **Email:** `joao@email.com` | **Senha:** `senha123`
- **Email:** `maria@email.com` | **Senha:** `senha456`

### Criadores
1. Artista Exemplo 1
2. Canal de Podcast
3. Banda Famosa

### Conteúdos
1. Música Relaxante (Música)
2. Episódio sobre Tecnologia (Podcast)
3. Rock Clássico (Música)
4. Música para Estudar (Música)
5. Entrevista Motivacional (Podcast)

### Playlists
1. **Minhas Favoritas** (João) - contém: Música Relaxante, Rock Clássico
2. **Para Estudar** (João) - contém: Música para Estudar, Música Relaxante
3. **Relaxamento** (Maria) - contém: Música Relaxante, Entrevista Motivacional

## 🔒 Segurança (Notas Pedagógicas)

**⚠️ IMPORTANTE - Este projeto é SIMPLIFICADO para fins educacionais:**

### O que foi simplificado:
1. **Sem autenticação por token** - Todos os endpoints estão abertos
2. **Senhas em texto puro** - Não usa criptografia (BCrypt, etc.)
3. **Sem validação de proprietário** - Qualquer um pode modificar qualquer playlist
4. **Sem proteção contra força bruta**

### Para produção, você DEVE adicionar:
1. **Autenticação JWT/OAuth** - Proteger endpoints sensíveis
2. **Hash de senhas** - BCrypt, Argon2, etc.
3. **Validação de proprietário** - Verificar se o usuário é dono do recurso
4. **HTTPS obrigatório** - Nunca usar HTTP em produção
5. **Rate Limiting** - Proteger contra ataques
6. **Validação robusta** - Sanitizar todos os inputs

### O que já está protegido:
- ✅ **SQL Injection** - Entity Framework protege automaticamente
- ✅ **CORS** - Configurado para desenvolvimento
- ✅ **Validação básica** - Campos obrigatórios, formato de email, etc.

## 🛠️ Tecnologias Utilizadas

- **ASP.NET Core 9.0** - Framework web
- **Entity Framework Core 9.0** - ORM
- **SQLite** - Banco de dados
- **Swashbuckle (Swagger)** - Documentação da API
- **C# 12** - Linguagem de programação

## 📖 Conceitos Demonstrados

### 1. **Repository Pattern**
Separação da lógica de acesso a dados em classes repository com métodos de instância.

### 2. **Dependency Injection**
Todos os repositories são injetados via DI container do ASP.NET Core.

### 3. **DTOs (Data Transfer Objects)**
Separação entre modelos de domínio e objetos de transferência.

### 4. **RESTful API**
Endpoints seguem convenções REST (GET, POST, PUT, DELETE).

### 5. **Entity Framework Relationships**
- One-to-Many: Usuario → Playlist, Criador → Conteudo
- Many-to-Many: Playlist ↔ Conteudo (via ItemPlaylist)

### 6. **Fluent API**
Configuração de relacionamentos usando Fluent API no DbContext.

### 7. **Seed Data**
Dados iniciais automáticos para facilitar testes.

## 🔧 Configuração

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=PlaylistDB.db"
  }
}
```

## 📝 Códigos de Status HTTP

- **200 OK** - Requisição bem-sucedida
- **201 Created** - Recurso criado com sucesso
- **400 Bad Request** - Dados inválidos
- **401 Unauthorized** - Credenciais inválidas (apenas em /api/auth/login)
- **404 Not Found** - Recurso não encontrado
- **500 Internal Server Error** - Erro no servidor

## 🎓 Próximos Passos Para Aprendizado

1. **Adicionar validação de proprietário** - Verificar se usuário é dono antes de modificar
2. **Implementar JWT** - Adicionar autenticação por token
3. **Hash de senhas** - Usar BCrypt para criptografar senhas
4. **Paginação** - Limitar resultados em listas grandes
5. **Filtros e busca** - Adicionar endpoints de pesquisa
6. **Upload de imagens** - Adicionar fotos para playlists/conteúdos
7. **Testes unitários** - Criar testes para repositories e controllers

## 🤝 Contribuindo

Este é um projeto educacional. Sinta-se à vontade para:
- Adicionar novos recursos
- Melhorar a documentação
- Sugerir melhorias
- Reportar bugs

## 📧 Contato

Para dúvidas sobre o projeto, consulte a documentação inline no código-fonte.
Todos os arquivos contêm comentários pedagógicos detalhados.

## 📄 Licença

Projeto de código aberto para fins educacionais.

---

**Desenvolvido com 💙 para aprendizado de ASP.NET Core Web APIs**

**Versão Simplificada - Sem JWT - Ideal para iniciantes!**
