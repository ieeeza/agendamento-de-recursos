using telegram_bot.DTOs.response;
using telegram_bot.Interface;
using telegram_bot.Models;

namespace telegram_bot.Services.Notebooks
{
    public class NotebooksService(IAuthApiServiceInterface authApiService) : INotebooksInterface
    {
        public async Task<ServiceResponse<List<NotebooksResponseDto>>> ObterNotebooksDisponiveis(long chatId, CancellationToken cancellationToken = default)
        {
            return await authApiService.GetAsync<List<NotebooksResponseDto>>(
                chatId,
                $"/api/Notebooks",
                cancellationToken
            );
        }

        public async Task<ServiceResponse<List<NotebooksResponseDto>>> ObterNotebooksDisponiveisAgendamentosDia(
            long chatId,
            DateOnly data,
            TimeOnly horarioIncio,
            TimeOnly horarioFim,
            CancellationToken cancellationToken = default)
        {
            string dataFormatada = data.ToString("yyyy-MM-dd");
            string horarioInicioFormatado = horarioIncio.ToString("HH:mm");
            string horarioFimFormatado = horarioFim.ToString("HH:mm");

            return await authApiService.GetAsync<List<NotebooksResponseDto>>(
                chatId,
                $"/api/Notebooks/disponivel/dia-unico?data={Uri.EscapeDataString(dataFormatada)}&horarioInicio={Uri.EscapeDataString(horarioInicioFormatado)}&horarioFim={Uri.EscapeDataString(horarioFimFormatado)}",
                cancellationToken
            );
        }
    }
}
