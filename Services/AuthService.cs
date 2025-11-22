using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using PlaylistAPI.Models;
using PlaylistAPI.Repositories;
using PlaylistAPI.DTOs;

namespace PlaylistAPI.Services
{
    /// <summary>
    /// Serviço de Autenticação - Gerencia login e geração de tokens JWT
    ///
    /// EXPLICAÇÃO PEDAGÓGICA - O QUE É JWT?
    ///
    /// JWT = JSON Web Token
    /// É um "passe" digital que prova que o usuário está autenticado.
    ///
    /// FUNCIONAMENTO:
    /// 1. Usuário faz login (envia email e senha)
    /// 2. API valida as credenciais
    /// 3. API gera um TOKEN JWT contendo informações do usuário
    /// 4. Usuário guarda este token
    /// 5. Em cada requisição seguinte, usuário envia o token no header
    /// 6. API valida o token e permite o acesso
    ///
    /// VANTAGENS:
    /// - Stateless (servidor não precisa guardar sessões)
    /// - Seguro (assinado digitalmente)
    /// - Funciona perfeitamente com apps mobile e SPAs
    /// - Pode conter informações (claims) sobre o usuário
    ///
    /// ESTRUTURA DO TOKEN:
    /// xxxxx.yyyyy.zzzzz
    /// - xxxxx = Header (algoritmo de assinatura)
    /// - yyyyy = Payload (dados do usuário)
    /// - zzzzz = Signature (assinatura para garantir autenticidade)
    /// </summary>
    public class AuthService
    {
        private readonly UsuarioRepository _usuarioRepository;
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Construtor - recebe dependências via Dependency Injection
        /// </summary>
        /// <param name="usuarioRepository">Repository para acessar dados de usuários</param>
        /// <param name="configuration">Configuração da aplicação (contém chave secreta do JWT)</param>
        public AuthService(UsuarioRepository usuarioRepository, IConfiguration configuration)
        {
            _usuarioRepository = usuarioRepository;
            _configuration = configuration;
        }

        /// <summary>
        /// Realiza o login do usuário
        /// Valida email e senha, e retorna um token JWT se credenciais forem válidas
        /// </summary>
        /// <param name="loginDto">Email e senha do usuário</param>
        /// <returns>Resposta com token JWT ou null se login falhar</returns>
        public LoginResponseDTO? Login(LoginDTO loginDto)
        {
            try
            {
                Console.WriteLine($"[AuthService] Tentativa de login para: {loginDto.Email}");

                // 1. Busca o usuário pelo email
                var usuario = _usuarioRepository.GetUsuarioByEmail(loginDto.Email);

                // 2. Verifica se usuário existe
                if (usuario == null)
                {
                    Console.WriteLine($"[AuthService] Login falhou: usuário não encontrado");
                    return null;
                }

                // 3. Valida a senha
                // NOTA PEDAGÓGICA: Em produção, compararíamos o HASH da senha
                // Exemplo: BCrypt.Verify(loginDto.Senha, usuario.SenhaHash)
                if (usuario.Senha != loginDto.Senha)
                {
                    Console.WriteLine($"[AuthService] Login falhou: senha incorreta");
                    return null;
                }

                // 4. Credenciais válidas! Gera o token JWT
                var token = GerarTokenJWT(usuario);

                Console.WriteLine($"[AuthService] Login bem-sucedido para: {usuario.Email}");

                // 5. Retorna a resposta com o token
                return new LoginResponseDTO
                {
                    Token = token,
                    Usuario = new UsuarioSimpleDTO
                    {
                        ID = usuario.ID,
                        Nome = usuario.Nome,
                        Email = usuario.Email
                    },
                    Message = "Login realizado com sucesso"
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AuthService] ERRO no login: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Registra um novo usuário no sistema
        /// </summary>
        /// <param name="registerDto">Dados do novo usuário</param>
        /// <returns>Resposta com token JWT ou null se falhar</returns>
        public LoginResponseDTO? Register(RegisterDTO registerDto)
        {
            try
            {
                Console.WriteLine($"[AuthService] Tentativa de registro para: {registerDto.Email}");

                // 1. Verifica se o email já está cadastrado
                if (_usuarioRepository.EmailExists(registerDto.Email))
                {
                    Console.WriteLine($"[AuthService] Registro falhou: email já cadastrado");
                    return null;
                }

                // 2. Cria o novo usuário
                // NOTA PEDAGÓGICA: Em produção, a senha deveria ser criptografada aqui
                // Exemplo: usuario.Senha = BCrypt.HashPassword(registerDto.Senha)
                var novoUsuario = new Usuario
                {
                    Nome = registerDto.Nome,
                    Email = registerDto.Email,
                    Senha = registerDto.Senha // SIMPLIFICAÇÃO PEDAGÓGICA: senha em texto puro
                };

                // 3. Salva no banco de dados
                var usuarioCriado = _usuarioRepository.AddUsuario(novoUsuario);

                // 4. Gera token JWT para o novo usuário
                var token = GerarTokenJWT(usuarioCriado);

                Console.WriteLine($"[AuthService] Registro bem-sucedido para: {usuarioCriado.Email}");

                // 5. Retorna resposta com token (usuário já fica logado após registro)
                return new LoginResponseDTO
                {
                    Token = token,
                    Usuario = new UsuarioSimpleDTO
                    {
                        ID = usuarioCriado.ID,
                        Nome = usuarioCriado.Nome,
                        Email = usuarioCriado.Email
                    },
                    Message = "Usuário registrado com sucesso"
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AuthService] ERRO no registro: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Gera um token JWT para o usuário autenticado
        ///
        /// EXPLICAÇÃO PEDAGÓGICA - COMO FUNCIONA:
        /// 1. Define CLAIMS (informações sobre o usuário)
        /// 2. Define quando o token expira
        /// 3. Assina o token com uma chave secreta
        /// 4. Retorna o token como string
        /// </summary>
        /// <param name="usuario">Usuário autenticado</param>
        /// <returns>Token JWT como string</returns>
        private string GerarTokenJWT(Usuario usuario)
        {
            // 1. CLAIMS - Informações que vão dentro do token
            // Claims são pares chave-valor que descrevem o usuário
            var claims = new[]
            {
                // Claim com ID do usuário
                new Claim("id", usuario.ID.ToString()),

                // Claim com email do usuário
                new Claim("email", usuario.Email),

                // Claim com nome do usuário
                new Claim("nome", usuario.Nome),

                // Claim padrão JWT para identificação única
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // 2. CHAVE SECRETA - Usada para assinar o token
            // A chave vem do appsettings.json
            // IMPORTANTE: Em produção, esta chave deve ser complexa e segura!
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? "ChaveSecretaPadraoMuitoSegura123!@#")
            );

            // 3. CREDENCIAIS DE ASSINATURA
            // Usa o algoritmo HMAC SHA-256 (padrão da indústria)
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 4. CRIA O TOKEN
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"], // Quem emitiu o token
                audience: _configuration["Jwt:Audience"], // Para quem o token é destinado
                claims: claims, // Informações do usuário
                expires: DateTime.Now.AddHours(24), // Token válido por 24 horas
                signingCredentials: credentials // Assinatura digital
            );

            // 5. CONVERTE O TOKEN PARA STRING
            // Esta string é o que será enviado para o cliente
            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            Console.WriteLine($"[AuthService] Token JWT gerado para usuário ID {usuario.ID}");

            return tokenString;
        }

        /// <summary>
        /// NOTA PEDAGÓGICA - COMO O APP MOBILE/FRONTEND USA O TOKEN:
        ///
        /// 1. Após login/registro, guarda o token:
        ///    localStorage.setItem('token', tokenRecebido) // Web
        ///    SharedPreferences // Android
        ///
        /// 2. Em cada requisição, envia o token no header:
        ///    Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
        ///
        /// 3. A API valida automaticamente (configurado no Program.cs)
        ///
        /// 4. Se token for válido, a requisição é autorizada
        ///    Se inválido/expirado, retorna 401 Unauthorized
        /// </summary>
    }
}
