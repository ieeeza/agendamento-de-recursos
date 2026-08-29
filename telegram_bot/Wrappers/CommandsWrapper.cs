using telegram_bot.Commands;

namespace telegram_bot.Wrappers
{
    public class CommandsWrapper(
        StartCommand startCommand,
        AutenticarCommand autenticarCommand,
        MeusAgendamentosCommand meusAgendamentosCommand,
        AgendarSalaCommand agendarSalaCommand,
        AgendarNotebookCommand agendarNotebookCommand
    )
    {
        public StartCommand StartCommand { get; } = startCommand;
        public AutenticarCommand AutenticarCommand { get; } = autenticarCommand;
        public MeusAgendamentosCommand MeusAgendamentosCommand { get; } = meusAgendamentosCommand;
        public AgendarSalaCommand AgendarSalaCommand { get; } = agendarSalaCommand;
        public AgendarNotebookCommand AgendarNotebookCommand { get; } = agendarNotebookCommand;
    }
}
