using authAPI.CookiesAuth.Interface;
using authAPI.Funcionario.DTOs;
using authAPI.Funcionario.DTOs.request;
using authAPI.Funcionario.Helpers;
using authAPI.Funcionario.Interface;
using authAPI.Models;
using authAPI.Tokens.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace authAPI.Funcionario
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class FuncionarioController
    (
        TokenHelpers tokenHelpers,
        IFuncionarioInterface funcionarioInterface,
        ICookiesAuthInterface cookiesAuthService,
        IConfiguration configuration
    ) : ControllerBase
    {
        private const string LoginChallengeCookieName = "loginChallenge";
        private const string LoginChallengeRememberCookieName = "loginChallengeRemember";

        [HttpGet("email")]
        public async Task<ActionResult<ServiceResponse<FuncionarioDataDto>>> BuscarFuncionarioAdministrador(string email, string admin)
        {
            return Ok(await funcionarioInterface.BuscarFuncionarioAdministrador(email, admin));
        }

        [HttpGet("session")]
        public async Task<ActionResult<ServiceResponse<FuncionarioRespostaPublicaDto>>> BuscarFuncionarioSessao()
        {
            string? funcionarioIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(funcionarioIdClaim, out int funcionarioId))
                return Unauthorized(new ServiceResponse<FuncionarioRespostaPublicaDto>
                {
                    Dados = null,
                    Mensagem = "Sessão inválida.",
                    Sucesso = false
                });

            return Ok(await funcionarioInterface.BuscarFuncionarioSessao(funcionarioId));
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<ServiceResponse<FuncionarioRespostaPublicaDto>>> BuscarFuncionarioPelasCredenciais([FromBody] FuncionarioCredenciaisDto funcionarioCredenciais)
        {
            ServiceResponse<FuncionarioRespostaDto> resultado = await funcionarioInterface.BuscarFuncionarioPelasCredenciais(funcionarioCredenciais);

            if (resultado.Sucesso && !string.IsNullOrWhiteSpace(resultado.Dados?.LoginChallengeToken))
            {
                cookiesAuthService.AdicionarCookieDesafioLogin(
                    resultado.Dados.LoginChallengeToken,
                    funcionarioCredenciais.ManterConectado
                );
            }
            else if (resultado.Sucesso && resultado.Dados?.TokenResponse is not null)
            {
                cookiesAuthService.AdicionarCookiesAutenticacao(
                    resultado.Dados.TokenResponse.AccessToken,
                    resultado.Dados.TokenResponse.RefreshToken,
                    funcionarioCredenciais.ManterConectado
                );
            }

            return Ok(CriarRespostaPublica(resultado));
        }

        [AllowAnonymous]
        [HttpPost("cadastrar")]
        public async Task<ActionResult<ServiceResponse<string>>> CriarFuncionario(FuncionarioCriarDto novoFuncionario)
        {
            return Ok(await funcionarioInterface.CriarFuncionario(novoFuncionario));
        }

        [HttpPost("atualizar/funcionario/{email}")]
        public async Task<ActionResult<ServiceResponse<FuncionarioModel>>> AtualizarFuncionario(string email, [FromBody] FuncionarioAtualizarDto funcionarioAtualizar)
        {
            return Ok(await funcionarioInterface.AtualizarFuncionario(email, funcionarioAtualizar));
        }

        [HttpPost("atualizar/funcionario")]
        public async Task<ActionResult<ServiceResponse<string>>> AtualizarFuncionarioAdmin(FuncionarioModel funcionarioAtualizado, string emailAdmin)
        {
            return Ok(await funcionarioInterface.AtualizarFuncionarioAdmin(funcionarioAtualizado, emailAdmin));
        }

        [HttpPost("atualizar/senha")]
        public async Task<ActionResult<ServiceResponse<FuncionarioModel>>> AtualizarSenhaFuncionarioAdmin([FromBody] FuncionarioCredenciaisDto funcionarioCredenciais)
        {
            return Ok(await funcionarioInterface.AtualizarSenhaFuncionarioAdmin(funcionarioCredenciais));
        }

        [HttpPost("atualizar/estado/{email}")]
        public async Task<ActionResult<ServiceResponse<FuncionarioModel>>> InativaOuAtivaFuncionario(string email, string escolha)
        {
            return Ok(await funcionarioInterface.InativaOuAtivaFuncionario(email, escolha));
        }

        [AllowAnonymous]
        [HttpPost("password/tokenSend/{email}")]
        public async Task<ActionResult<ServiceResponse<FuncionarioModel>>> EnviarTokenResetarSenhaFuncionario(string email)
        {
            return Ok(await funcionarioInterface.EnviarTokenResetarSenhaFuncionario(email));
        }

        [AllowAnonymous]
        [HttpPost("password/reset")]
        public async Task<ActionResult<ServiceResponse<string>>> ResetarSenhaFuncionario([FromBody] FuncionarioResetarSenhaDto funcionarioResetarSenha)
        {
            return Ok(await funcionarioInterface.ResetarSenhaFuncionario(funcionarioResetarSenha));
        }

        [AllowAnonymous]
        [HttpGet("verificar-integridade/{email}/{token}")]
        public async Task<ActionResult<ServiceResponse<FuncionarioRespostaPublicaDto>>> FuncionarioVerificarTokenSeisDigitos(string email, string token)
        {
            string? loginChallengeToken = Request.Cookies[LoginChallengeCookieName];

            if (string.IsNullOrWhiteSpace(loginChallengeToken))
                return Unauthorized(new ServiceResponse<FuncionarioRespostaPublicaDto>
                {
                    Dados = null,
                    Mensagem = "Desafio de login não encontrado. Faça login novamente.",
                    Sucesso = false
                });

            ServiceResponse<FuncionarioRespostaDto> resultado = await funcionarioInterface.FuncionarioVerificarTokenSeisDigitos(
                email,
                token,
                loginChallengeToken
            );

            if (resultado.Sucesso && resultado.Dados?.TokenResponse is not null)
            {
                cookiesAuthService.AdicionarCookiesAutenticacao(
                    resultado.Dados.TokenResponse.AccessToken,
                    resultado.Dados.TokenResponse.RefreshToken,
                    Request.Cookies[LoginChallengeRememberCookieName] == "true"
                );
            }

            return Ok(CriarRespostaPublica(resultado));
        }

        [AllowAnonymous]
        [HttpPost("verificar-integridade/reenviar")]
        public async Task<ActionResult<ServiceResponse<bool>>> FuncionarioReenviarTokenSeisDigitos([FromBody] string email)
        {
            string? loginChallengeToken = Request.Cookies[LoginChallengeCookieName];

            if (string.IsNullOrWhiteSpace(loginChallengeToken))
                return Unauthorized(new ServiceResponse<bool>
                {
                    Dados = false,
                    Mensagem = "Desafio de login não encontrado. Faça login novamente.",
                    Sucesso = false
                });

            return Ok(await funcionarioInterface.FuncionarioReenviarTokenSeisDigitos(email, loginChallengeToken));
        }

        [AllowAnonymous]
        [HttpGet("verificar/email/{email}/{token}")]
        public async Task<ActionResult> VerificarEmailFuncionario(string email, string token)
        {
            ServiceResponse<bool> resultado = await funcionarioInterface.VerificarEmailFuncionario(email, token);

            if (!resultado.Sucesso)
            {
                string AlertaNaoEncontradoPaginaURL = $"{FrontendUrl}/?Autenticado=false";
                return Redirect(AlertaNaoEncontradoPaginaURL);
            }

            string AlertaAutenticadoPaginaURL = $"{FrontendUrl}/?Autenticado=true";

            return Redirect(AlertaAutenticadoPaginaURL);
        }

        [AllowAnonymous]
        [HttpGet("verificar/{email}/{token}")]
        public async Task<ActionResult> VerificarTokenFuncionario(string email, string token)
        {
            if (!await tokenHelpers.VerificarTokenFuncionario(email, token, TokenPurposeEnum.PasswordReset))
            {
                string NotFoundPaginaURL = $"{FrontendUrl}/?Autenticado=false";
                return Redirect(NotFoundPaginaURL);
            }
            string encodedEmail = Uri.EscapeDataString(email);
            string encodedToken = Uri.EscapeDataString(token);
            string URL = $"{FrontendUrl}/ResetarSenha.html?email={encodedEmail}&token={encodedToken}";

            return Redirect(URL);
        }

        private string FrontendUrl => configuration["Application:FrontendUrl"]?.TrimEnd('/')
            ?? throw new InvalidOperationException("Application:FrontendUrl is not configured.");

        private static ServiceResponse<FuncionarioRespostaPublicaDto> CriarRespostaPublica(ServiceResponse<FuncionarioRespostaDto> resultado)
        {
            return new ServiceResponse<FuncionarioRespostaPublicaDto>
            {
                Dados = resultado.Dados is null
                    ? null
                    : new FuncionarioRespostaPublicaDto
                    {
                        Id = resultado.Dados.Id,
                        Name = resultado.Dados.Name,
                        IsAdmin = resultado.Dados.IsAdmin
                    },
                Mensagem = resultado.Mensagem,
                Sucesso = resultado.Sucesso
            };
        }
    }
}
