using authAPI.Email;
using authAPI.Exceptions;
using authAPI.Funcionario.DTOs;
using authAPI.Funcionario.DTOs.request;
using authAPI.Funcionario.Helpers;
using authAPI.Funcionario.Interface;
using authAPI.Funcionario.Validadores;
using authAPI.Jwt;
using authAPI.Models;
using authAPI.RefreshToken;
using authAPI.RefreshToken.Interface;
using authAPI.Security;
using authAPI.Tokens;
using authAPI.Tokens.Enums;
using authAPI.Tokens.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;

namespace authAPI.Funcionario
{
    public class FuncionarioService
    (
        EmailService emailService,
        JwtService jwtService,
        IFuncionarioRepositoryInterface funcionarioRepository,
        IRefreshTokenRepository refreshTokenRepository,
        ITokensRepositoryInterface tokenRepository,
        IConfiguration configuration,
        CurrentUserService currentUserService
    ) : IFuncionarioInterface
    {
        private readonly DateTime today = DateTime.UtcNow;
        private const int LoginChallengeExpireMinutes = 10;
        private string? AllowedEmailDomain => configuration["Application:AllowedEmailDomain"];
        private string ApiPublicUrl => configuration["Application:ApiPublicUrl"]?.TrimEnd('/')
            ?? throw new InvalidOperationException("Application:ApiPublicUrl is not configured.");

        public async Task<ServiceResponse<FuncionarioDataDto>> BuscarFuncionarioAdministrador(string email, string emailAdministrador)
        {
            await currentUserService.EnsureAdmin();

            FuncionarioModel? funcionario = await funcionarioRepository.BuscarUsuarioPorEmail(email);

            if (funcionario == null)
            {
                return new ServiceResponse<FuncionarioDataDto>
                {
                    Dados = null,
                    Mensagem = "Funcionário não encontrado!",
                    Sucesso = true
                };
            }

            FuncionarioDataDto funcionarioData = new()
            {
                Id = funcionario.Id,
                Name = funcionario.Name,
                IsAdmin = funcionario.IsAdmin,
                EmailVerified = funcionario.EmailVerified,
                Ativo = funcionario.Ativo,
                DataCriacao = funcionario.DataCriacao,
                DataAlteracao = funcionario.DataAlteracao
            };

            return new ServiceResponse<FuncionarioDataDto>
            {
                Dados = funcionarioData,
                Mensagem = "Funcionário encontrado com sucesso!",
                Sucesso = true
            };

        }
        public async Task<ServiceResponse<FuncionarioRespostaPublicaDto>> BuscarFuncionarioSessao(int funcionarioId)
        {
            FuncionarioModel funcionario = await funcionarioRepository.BuscarUsuarioPorID(funcionarioId)
                ?? throw new NotFoundException("Funcionário não encontrado!");

            if (PrecisaValidarLogin(funcionario))
                throw new UnauthorizedException("É necessário validar o login. Por favor, verifique seu e-mail para obter o código de verificação.");

            if (!funcionario.Ativo)
                throw new UnauthorizedException("Acesso negado. Funcionário inativo.");

            return new ServiceResponse<FuncionarioRespostaPublicaDto>
            {
                Dados = new FuncionarioRespostaPublicaDto
                {
                    Id = funcionario.Id,
                    Name = funcionario.Name,
                    IsAdmin = funcionario.IsAdmin
                },
                Mensagem = "Sessão encontrada com sucesso!",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<FuncionarioRespostaDto>> BuscarFuncionarioPelasCredenciais([FromBody] FuncionarioCredenciaisDto funcionarioCredenciais)
        {
            await ValidarEntradaUnicaFuncionario.ValidarEmail(funcionarioCredenciais.Name, AllowedEmailDomain);
            await ValidarEntradaUnicaFuncionario.ValidarSenha(funcionarioCredenciais.Password);

            FuncionarioModel? funcionario = await funcionarioRepository.BuscarUsuarioPorEmail(funcionarioCredenciais.Name)
                ?? throw new NotFoundException("Funcionário não encontrado!");

            if (!BCrypt.Net.BCrypt.Verify(funcionarioCredenciais.Password, funcionario.PasswordHash))
                throw new NotFoundException("Funcionário não encontrado!");

            if (!funcionario.Ativo)
                throw new UnauthorizedException("Acesso negado. Funcionário inativo.");

            if (!funcionario.EmailVerified)
            {
                await EnviarTokenVerificacaoEmail(funcionario);

                return new ServiceResponse<FuncionarioRespostaDto>
                {
                    Dados = null,
                    Mensagem = "Email não verificado! Por favor, verifique seu email para autenticar sua conta.",
                    Sucesso = false
                };

            }

            if (PrecisaValidarLogin(funcionario))
            {
                string loginChallengeToken = await CriarDesafioLogin(funcionario);
                await FuncionarioReenviarTokenSeisDigitos(funcionario.Name);

                return new ServiceResponse<FuncionarioRespostaDto>
                {
                    Dados = new FuncionarioRespostaDto
                    {
                        Id = funcionario.Id,
                        Name = funcionario.Name,
                        IsAdmin = funcionario.IsAdmin,
                        LoginChallengeToken = loginChallengeToken
                    },
                    Mensagem = "Funcionário autenticado com sucesso! Por favor, verifique seu email para autenticar sua conta.",
                    Sucesso = true
                };
            }

            FuncionarioRespostaDto dados = await CriarRespostaAutenticada(funcionario);

            return new ServiceResponse<FuncionarioRespostaDto>
            {
                Dados = dados,
                Mensagem = "Funcionário autenticado com sucesso!",
                Sucesso = true,
            };
        }
        public async Task<ServiceResponse<string>> CriarFuncionario(FuncionarioCriarDto novoFuncionario)
        {
            await ValidarNovoFuncionario.ValidarEntradasNovoFuncionario(novoFuncionario, AllowedEmailDomain);

            FuncionarioModel? funcionario = await funcionarioRepository.BuscarUsuarioPorEmail(novoFuncionario.Email);

            if (funcionario != null)
                return new ServiceResponse<string>
                {
                    Dados = null,
                    Mensagem = "Email já cadastrado!",
                    Sucesso = false
                };

            FuncionarioModel funcionarioNovoModel = new()
            {
                Name = novoFuncionario.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(novoFuncionario.Password),
                IsAdmin = false

            };

            await funcionarioRepository.CriarFuncionario(funcionarioNovoModel);

            FuncionarioModel userCreated = await funcionarioRepository.BuscarUsuarioPorEmail(funcionarioNovoModel.Name)
                ?? throw new NotFoundException("Funcionário não encontrado!");

            await EnviarTokenVerificacaoEmail(userCreated);

            return new ServiceResponse<string>
            {
                Dados = null,
                Mensagem = "Funcionário criado com sucesso! Por favor verifique seu email para autenticar sua conta.",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<FuncionarioModel>> AtualizarFuncionario(string email, [FromBody] FuncionarioAtualizarDto funcionarioAtualizar)
        {
            await currentUserService.EnsureAdmin();

            FuncionarioModel? funcionario = await funcionarioRepository.BuscarUsuarioPorEmail(email)
                ?? throw new NotFoundException("Funcionário não encontrado!");

            funcionario.IsAdmin = funcionarioAtualizar.IsAdmin;
            funcionario.Ativo = funcionarioAtualizar.Ativo;

            await funcionarioRepository.AtualizarUsuario(funcionario);

            return new ServiceResponse<FuncionarioModel>
            {
                Dados = null,
                Mensagem = "Atualizado com sucesso",
                Sucesso = true
            };

        }
        public async Task<ServiceResponse<string>> AtualizarFuncionarioAdmin(FuncionarioModel funcionarioAtualizado, string emailAdmin)
        {

            await ValidarFuncionarioAtualizado.ValidarEntradasFuncionarioAtualizado(funcionarioAtualizado, AllowedEmailDomain);
            await currentUserService.EnsureAdmin();

            FuncionarioModel? funcionario = await funcionarioRepository.BuscarUsuarioPorEmail(funcionarioAtualizado.Name)
                ?? throw new NotFoundException("Funcionário não encontrado!");

            funcionario.Ativo = funcionarioAtualizado.Ativo;
            funcionario.IsAdmin = funcionarioAtualizado.IsAdmin;
            funcionario.DataAlteracao = DateTime.UtcNow;

            await funcionarioRepository.AtualizarUsuario(funcionario);

            return new ServiceResponse<string>
            {
                Dados = null,
                Mensagem = "Atualizado com sucesso",
                Sucesso = true
            };

        }
        public async Task<ServiceResponse<string>> AtualizarSenhaFuncionarioAdmin([FromBody] FuncionarioCredenciaisDto funcionarioCredenciais)
        {
            if (funcionarioCredenciais == null)
                throw new BadRequestException("Dados de entrada inválidos!");

            await currentUserService.EnsureAdmin();
            await ValidarEntradaUnicaFuncionario.ValidarSenha(funcionarioCredenciais.Password);

            FuncionarioModel? funcionario = await funcionarioRepository.BuscarUsuarioPorEmail(funcionarioCredenciais.Name)
                ?? throw new NotFoundException("Funcionário não encontrado!");

            funcionario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(funcionarioCredenciais.Password);
            funcionario.DataAlteracao = DateTime.UtcNow;

            await funcionarioRepository.AtualizarUsuario(funcionario);
            await refreshTokenRepository.RevogarTokensAtivosDoFuncionario(funcionario.Id, "Senha alterada por administrador");

            return new ServiceResponse<string>
            {
                Dados = null,
                Mensagem = "Senha atualizada com sucesso!",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<string>> InativaOuAtivaFuncionario(string email, string escolha)
        {
            await currentUserService.EnsureAdmin();
            await ValidarEntradaUnicaFuncionario.ValidarEmail(email, AllowedEmailDomain);

            FuncionarioModel currentUser = await currentUserService.GetRequiredUser();
            if (escolha == "desativar" && string.Equals(currentUser.Name, email, StringComparison.OrdinalIgnoreCase))
                throw new BadRequestException("Não é permitido desativar o próprio usuário administrador.");

            FuncionarioModel? funcionario = await funcionarioRepository.BuscarUsuarioPorEmail(email)
                ?? throw new NotFoundException("Funcionário não encontrado!");

            if (escolha == "ativar")
            {
                funcionario.Ativo = true;
                await funcionarioRepository.AtualizarUsuario(funcionario);
            }
            else if (escolha == "desativar")
            {
                funcionario.Ativo = false;
                await funcionarioRepository.AtualizarUsuario(funcionario);
                await refreshTokenRepository.RevogarTokensAtivosDoFuncionario(funcionario.Id, "Funcionário desativado");
            }
            else
            {
                return new ServiceResponse<string>
                {
                    Dados = null,
                    Mensagem = "Escolha inválida! Use 'ativar' ou 'desativar'.",
                    Sucesso = false
                };
            }

            return new ServiceResponse<string>
            {
                Dados = null,
                Mensagem = $"Funcionário {(funcionario.Ativo ? "ativado" : "desativado")} com sucesso!",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<FuncionarioModel>> EnviarTokenResetarSenhaFuncionario(string email)
        {
            await ValidarEntradaUnicaFuncionario.ValidarEmail(email, AllowedEmailDomain);

            FuncionarioModel? funcionario = await funcionarioRepository.BuscarUsuarioPorEmail(email);

            if (funcionario is null)
                return new ServiceResponse<FuncionarioModel>
                {
                    Dados = null,
                    Mensagem = "Se o email estiver cadastrado, as instruções de redefinição serão enviadas.",
                    Sucesso = true
                };

            string rawToken = TokenHelpers.GerarToken32Digitos();

            TokensModel newToken = new()
            {
                UserId = funcionario.Id,
                Token = jwtService.GerarHashToken(rawToken),
                Purpose = TokenPurposeEnum.PasswordReset,
                TokenExpiration = today.AddHours(1)
            };

            await tokenRepository.InactivateTokenByUserId(funcionario.Id, TokenPurposeEnum.PasswordReset);
            await tokenRepository.CreateToken(newToken);

            await emailService.EnviarEmail(
                [funcionario.Name],
                "Redefinição de senha",
                CriarCorpoEmail.GerarCorpoRedefinirSenha(funcionario.Name, rawToken, ApiPublicUrl)
            );

            return new ServiceResponse<FuncionarioModel>
            {
                Dados = null,
                Mensagem = "Se o email estiver cadastrado, as instruções de redefinição serão enviadas.",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<string>> ResetarSenhaFuncionario([FromBody] FuncionarioResetarSenhaDto funcionarioResetarSenha)
        {
            if (funcionarioResetarSenha == null)
                throw new BadRequestException("Os dados não podem ser nulos");

            await ValidarEntradaUnicaFuncionario.ValidarSenha(funcionarioResetarSenha.Password);

            FuncionarioModel? funcionario = await funcionarioRepository.BuscarUsuarioPorEmail(funcionarioResetarSenha.Name)
                ?? throw new NotFoundException("Funcionário não encontrado!");

            TokensModel token = await tokenRepository.GetTokenActiveByUserId(funcionario.Id, TokenPurposeEnum.PasswordReset) ??
                throw new NotFoundException("Token não encontrado");

            if (token.TokenExpiration < DateTime.UtcNow)
            {
                await EnviarTokenResetarSenhaFuncionario(funcionarioResetarSenha.Name);

                return new ServiceResponse<string>
                {
                    Dados = null,
                    Mensagem = "Token expirado! Um novo token foi enviado para o email do funcionário.",
                    Sucesso = false
                };
            }

            if (token.Token != jwtService.GerarHashToken(funcionarioResetarSenha.Token))
                throw new UnauthorizedException("Token inválido.");

            funcionario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(funcionarioResetarSenha.Password);
            funcionario.DataAlteracao = DateTime.UtcNow;

            await funcionarioRepository.AtualizarUsuario(funcionario);
            await tokenRepository.InactivateTokenByUserId(funcionario.Id, TokenPurposeEnum.PasswordReset);
            await refreshTokenRepository.RevogarTokensAtivosDoFuncionario(funcionario.Id, "Senha redefinida");

            return new ServiceResponse<string>
            {
                Dados = null,
                Mensagem = "Senha redefinida com sucesso!",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<bool>> VerificarEmailFuncionario(string email, string token)
        {
            await ValidarEntradaUnicaFuncionario.ValidarEmail(email, AllowedEmailDomain);
            await ValidarEntradaUnicaFuncionario.ValidarToken(token);

            FuncionarioModel? funcionario = await funcionarioRepository.BuscarUsuarioPorEmail(email);
            if (funcionario == null)
                return new ServiceResponse<bool>
                {
                    Dados = false,
                    Mensagem = "Funcionário não encontrado.",
                    Sucesso = false
                };

            if (funcionario.EmailVerified)
                return new ServiceResponse<bool>
                {
                    Dados = true,
                    Mensagem = "Email já verificado.",
                    Sucesso = true
                };

            TokensModel? userToken = await tokenRepository.GetTokenActiveByUserId(funcionario.Id, TokenPurposeEnum.EmailVerification);

            if (userToken == null || userToken.Token != jwtService.GerarHashToken(token) || userToken.TokenExpiration < DateTime.UtcNow)
                return new ServiceResponse<bool>
                {
                    Dados = false,
                    Mensagem = "Token inválido ou expirado.",
                    Sucesso = false
                };

            funcionario.EmailVerified = true;
            funcionario.LastVerify = DateTime.UtcNow;
            funcionario.DataAlteracao = DateTime.UtcNow;

            await funcionarioRepository.AtualizarUsuario(funcionario);
            await tokenRepository.InactivateTokenByUserId(funcionario.Id, TokenPurposeEnum.EmailVerification);

            return new ServiceResponse<bool>
            {
                Dados = true,
                Mensagem = "Email verificado com sucesso!",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<FuncionarioRespostaDto>> FuncionarioVerificarTokenSeisDigitos(
            string email,
            string token,
            string loginChallengeToken
        )
        {
            await ValidarEntradaUnicaFuncionario.ValidarEmail(email, AllowedEmailDomain);
            await ValidarEntradaUnicaFuncionario.ValidarToken(token);

            FuncionarioModel funcionario = await ValidarDesafioLogin(email, loginChallengeToken);

            TokensModel? userToken = await tokenRepository.GetTokenActiveByUserId(funcionario.Id, TokenPurposeEnum.LoginVerification);

            if (userToken is null)
                return new ServiceResponse<FuncionarioRespostaDto>
                {
                    Dados = null,
                    Mensagem = "Token não encontrado. Solicite um novo código.",
                    Sucesso = false
                };

            if (userToken.TokenExpiration < DateTime.UtcNow)
            {
                await FuncionarioReenviarTokenSeisDigitos(email, loginChallengeToken);

                return new ServiceResponse<FuncionarioRespostaDto>
                {
                    Dados = null,
                    Mensagem = "Token expirado! Um novo token foi enviado para o email do funcionário.",
                    Sucesso = false
                };
            }

            if (userToken.Token != jwtService.GerarHashToken(token))
                return new ServiceResponse<FuncionarioRespostaDto>
                {
                    Dados = null,
                    Mensagem = "Token inválido.",
                    Sucesso = false
                };

            funcionario.LastVerify = DateTime.UtcNow;

            await funcionarioRepository.AtualizarUsuario(funcionario);
            await tokenRepository.InactivateTokenByUserId(funcionario.Id, TokenPurposeEnum.LoginVerification);
            await tokenRepository.InactivateTokenByUserId(funcionario.Id, TokenPurposeEnum.LoginChallenge);

            return new ServiceResponse<FuncionarioRespostaDto>
            {
                Dados = await CriarRespostaAutenticada(funcionario),
                Mensagem = "Token verificado com sucesso!",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<bool>> FuncionarioReenviarTokenSeisDigitos(string email, string? loginChallengeToken = null)
        {
            await ValidarEntradaUnicaFuncionario.ValidarEmail(email, AllowedEmailDomain);

            FuncionarioModel funcionario = string.IsNullOrWhiteSpace(loginChallengeToken)
                ? await funcionarioRepository.BuscarUsuarioPorEmail(email)
                    ?? throw new NotFoundException("Funcionário não encontrado!")
                : await ValidarDesafioLogin(email, loginChallengeToken);

            string rawToken = RandomNumberGenerator.GetInt32(0, 1000000).ToString("D6");
            TokensModel newToken = new()
            {
                UserId = funcionario.Id,
                Token = jwtService.GerarHashToken(rawToken),
                Purpose = TokenPurposeEnum.LoginVerification,
                TokenExpiration = DateTime.UtcNow.AddMinutes(30),
            };

            await tokenRepository.InactivateTokenByUserId(funcionario.Id, TokenPurposeEnum.LoginVerification);
            await tokenRepository.CreateToken(newToken);

            await emailService.EnviarEmail
            (
                [funcionario.Name],
                "Verificação de login",
                CriarCorpoEmail.GerarCorpoLoginVerificacaoAutenticacao(rawToken)
            );

            return new ServiceResponse<bool>
            {
                Dados = true,
                Mensagem = "Token enviado com sucesso!",
                Sucesso = true
            };
        }

        private static bool PrecisaValidarLogin(FuncionarioModel funcionario)
        {
            return !funcionario.LastVerify.HasValue ||
                funcionario.LastVerify.Value.AddDays(15) < DateTime.UtcNow;
        }

        private async Task<string> CriarDesafioLogin(FuncionarioModel funcionario)
        {
            string loginChallengeToken = jwtService.GerarRefreshToken();

            TokensModel token = new()
            {
                UserId = funcionario.Id,
                Token = jwtService.GerarHashToken(loginChallengeToken),
                Purpose = TokenPurposeEnum.LoginChallenge,
                TokenExpiration = DateTime.UtcNow.AddMinutes(LoginChallengeExpireMinutes)
            };

            await tokenRepository.InactivateTokenByUserId(funcionario.Id, TokenPurposeEnum.LoginChallenge);
            await tokenRepository.CreateToken(token);

            return loginChallengeToken;
        }

        private async Task<FuncionarioModel> ValidarDesafioLogin(string email, string loginChallengeToken)
        {
            FuncionarioModel funcionario = await funcionarioRepository.BuscarUsuarioPorEmail(email)
                ?? throw new NotFoundException("Funcionário não encontrado!");

            if (!funcionario.Ativo)
                throw new UnauthorizedException("Acesso negado. Funcionário inativo.");

            TokensModel? token = await tokenRepository.GetTokenActiveByUserId(
                funcionario.Id,
                TokenPurposeEnum.LoginChallenge
            ) ?? throw new UnauthorizedException("Desafio de login inválido. Faça login novamente.");

            if (token.TokenExpiration < DateTime.UtcNow)
            {
                await tokenRepository.InactivateTokenByUserId(funcionario.Id, TokenPurposeEnum.LoginChallenge);
                throw new UnauthorizedException("Desafio de login expirado. Faça login novamente.");
            }

            string loginChallengeHash = jwtService.GerarHashToken(loginChallengeToken);

            if (!string.Equals(token.Token, loginChallengeHash, StringComparison.Ordinal))
                throw new UnauthorizedException("Desafio de login inválido. Faça login novamente.");

            return funcionario;
        }

        private async Task<FuncionarioRespostaDto> CriarRespostaAutenticada(FuncionarioModel funcionario)
        {
            await refreshTokenRepository.RevogarTokensAtivosDoFuncionario(
                funcionario.Id,
                "Novo login realizado"
            );

            string accessToken = jwtService.GerarWebToken(funcionario);
            string refreshToken = jwtService.GerarRefreshToken();

            RefreshTokenModel refreshTokenEntity = new()
            {
                FuncionarioId = funcionario.Id,
                TokenHash = jwtService.GerarHashToken(refreshToken),
                ExpiresAt = jwtService.GetRefreshTokenExpiration()
            };

            await refreshTokenRepository.CriarRefreshToken(refreshTokenEntity);

            return new FuncionarioRespostaDto
            {
                Id = funcionario.Id,
                Name = funcionario.Name,
                IsAdmin = funcionario.IsAdmin,
                TokenResponse = new()
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    ExpiresIn = jwtService.GetExpiresInSeconds()
                }
            };
        }

        private async Task EnviarTokenVerificacaoEmail(FuncionarioModel funcionario)
        {
            string rawToken = TokenHelpers.GerarToken32Digitos();
            TokensModel newToken = new()
            {
                UserId = funcionario.Id,
                Token = jwtService.GerarHashToken(rawToken),
                Purpose = TokenPurposeEnum.EmailVerification,
                TokenExpiration = DateTime.UtcNow.AddHours(1)
            };

            await tokenRepository.InactivateTokenByUserId(funcionario.Id, TokenPurposeEnum.EmailVerification);
            await tokenRepository.CreateToken(newToken);

            await EnviarEmailVerificacao(funcionario, rawToken);
        }

        private async Task EnviarEmailVerificacao(FuncionarioModel funcionario, string token)
        {
            await emailService.EnviarEmail(
                [funcionario.Name],
                "Verificação de email",
                CriarCorpoEmail.GerarCorpoVerificacaoEmail(funcionario.Name, token, ApiPublicUrl)
            );
        }
    }
}
