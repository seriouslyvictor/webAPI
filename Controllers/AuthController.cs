using Microsoft.AspNetCore.Mvc;
using PlaylistAPI.DTOs;
using PlaylistAPI.Repositories;
using PlaylistAPI.Models;

namespace PlaylistAPI.Controllers
{
    /// <summary>
    /// Controlador de Autenticação
    /// Gerencia operações de login e registro de usuários
    ///
    /// EXPLICAÇÃO PEDAGÓGICA - SIMPLIFICADO:
    /// Este controlador gerencia login e registro SEM tokens JWT.
    /// Simplesmente verifica email/senha e retorna os dados do usuário.
    ///
    /// IMPORTANTE: Isto é para aprendizado. Em produção você deve:
    /// - Usar autenticação apropriada (JWT, OAuth, etc.)
    /// - Criptografar senhas (BCrypt, Argon2)
    /// - Implementar proteção contra força bruta
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UsuarioRepository _usuarioRepository;

        public AuthController(UsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        /// <summary>
        /// Endpoint de Login Simplificado
        /// Verifica email e senha e retorna dados do usuário
        /// </summary>
        /// <param name="loginDto">Email e senha do usuário</param>
        /// <returns>Dados do usuário se login bem-sucedido</returns>
        /// <response code="200">Login realizado com sucesso</response>
        /// <response code="401">Email ou senha incorretos</response>
        /// <response code="400">Dados inválidos</response>
        [HttpPost("login")]
        [ProducesResponseType(typeof(UsuarioSimpleDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Login([FromBody] LoginDTO loginDto)
        {
            try
            {
                Console.WriteLine($"[AuthController] Tentativa de login para: {loginDto.Email}");

                // Validação básica
                if (string.IsNullOrEmpty(loginDto.Email) || string.IsNullOrEmpty(loginDto.Senha))
                {
                    return BadRequest(new { error = "Email e senha são obrigatórios" });
                }

                // Busca usuário pelo email
                var usuario = _usuarioRepository.GetUsuarioByEmail(loginDto.Email);

                if (usuario == null)
                {
                    Console.WriteLine($"[AuthController] Login falhou: usuário não encontrado");
                    return Unauthorized(new { error = "Email ou senha incorretos" });
                }

                // Verifica senha
                // NOTA PEDAGÓGICA: Comparação direta da senha (SEM criptografia)
                // Em produção, use: BCrypt.Verify(loginDto.Senha, usuario.SenhaHash)
                if (usuario.Senha != loginDto.Senha)
                {
                    Console.WriteLine($"[AuthController] Login falhou: senha incorreta");
                    return Unauthorized(new { error = "Email ou senha incorretos" });
                }

                Console.WriteLine($"[AuthController] Login bem-sucedido: {usuario.Email}");

                // Retorna dados do usuário (sem senha!)
                return Ok(new
                {
                    usuario = new UsuarioSimpleDTO
                    {
                        ID = usuario.ID,
                        Nome = usuario.Nome,
                        Email = usuario.Email
                    },
                    message = "Login realizado com sucesso"
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AuthController] ERRO no login: {ex.Message}");
                return StatusCode(500, new { error = "Erro interno no servidor" });
            }
        }

        /// <summary>
        /// Endpoint de Registro
        /// Cria uma nova conta de usuário
        /// </summary>
        /// <param name="registerDto">Nome, email e senha do novo usuário</param>
        /// <returns>Dados do usuário criado</returns>
        /// <response code="200">Registro realizado com sucesso</response>
        /// <response code="400">Email já cadastrado ou dados inválidos</response>
        [HttpPost("register")]
        [ProducesResponseType(typeof(UsuarioSimpleDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Register([FromBody] RegisterDTO registerDto)
        {
            try
            {
                Console.WriteLine($"[AuthController] Tentativa de registro para: {registerDto.Email}");

                // Validações básicas
                if (string.IsNullOrEmpty(registerDto.Nome) ||
                    string.IsNullOrEmpty(registerDto.Email) ||
                    string.IsNullOrEmpty(registerDto.Senha))
                {
                    return BadRequest(new { error = "Nome, email e senha são obrigatórios" });
                }

                // Validação de email
                if (!registerDto.Email.Contains("@"))
                {
                    return BadRequest(new { error = "Email inválido" });
                }

                // Validação de senha
                if (registerDto.Senha.Length < 6)
                {
                    return BadRequest(new { error = "A senha deve ter no mínimo 6 caracteres" });
                }

                // Verifica se email já existe
                if (_usuarioRepository.EmailExists(registerDto.Email))
                {
                    Console.WriteLine($"[AuthController] Registro falhou: email já cadastrado");
                    return BadRequest(new { error = "Este email já está cadastrado" });
                }

                // Cria novo usuário
                // NOTA PEDAGÓGICA: Senha em texto puro (SEM criptografia)
                // Em produção, use: BCrypt.HashPassword(registerDto.Senha)
                var novoUsuario = new Usuario
                {
                    Nome = registerDto.Nome,
                    Email = registerDto.Email,
                    Senha = registerDto.Senha
                };

                var usuarioCriado = _usuarioRepository.AddUsuario(novoUsuario);

                Console.WriteLine($"[AuthController] Registro bem-sucedido: {usuarioCriado.Email}");

                // Retorna dados do usuário criado (sem senha!)
                return Ok(new
                {
                    usuario = new UsuarioSimpleDTO
                    {
                        ID = usuarioCriado.ID,
                        Nome = usuarioCriado.Nome,
                        Email = usuarioCriado.Email
                    },
                    message = "Usuário registrado com sucesso"
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AuthController] ERRO no registro: {ex.Message}");
                return StatusCode(500, new { error = "Erro interno no servidor" });
            }
        }

        /// <summary>
        /// EXPLICAÇÃO PEDAGÓGICA - CÓDIGOS DE STATUS HTTP:
        ///
        /// 200 OK - Requisição bem-sucedida
        /// 201 Created - Recurso criado com sucesso
        /// 400 Bad Request - Dados enviados estão incorretos
        /// 401 Unauthorized - Credenciais inválidas
        /// 404 Not Found - Recurso não encontrado
        /// 500 Internal Server Error - Erro no servidor
        ///
        /// SIMPLIFICAÇÃO PEDAGÓGICA:
        /// Este controller NÃO usa tokens JWT.
        /// O app deve apenas salvar o ID do usuário após login bem-sucedido.
        ///
        /// Exemplo de uso no Android (Kotlin):
        /// ```
        /// // Login
        /// val loginRequest = LoginDTO(email = "user@example.com", senha = "123456")
        /// val response = apiService.login(loginRequest)
        /// if (response.isSuccessful) {
        ///     val usuarioId = response.body()?.usuario?.id
        ///     // Salvar ID do usuário no SharedPreferences
        ///     sharedPreferences.edit().putInt("usuarioId", usuarioId ?: 0).apply()
        /// }
        /// ```
        /// </summary>
    }
}
