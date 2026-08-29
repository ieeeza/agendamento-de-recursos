using FluentValidation;

namespace telegram_bot.Wrappers
{
    public class ValidarEntradasAgendamentosWrapper
    (
        IValidator<DateOnly> validatorDateOnly,
        IValidator<TimeOnly> validatorTimeOnly,
        IValidator<string> validatorString
    )
    {
        public IValidator<DateOnly> ValidadorDateOnly { get; } = validatorDateOnly;
        public IValidator<TimeOnly> ValidadorTimeOnly { get; } = validatorTimeOnly;
        public IValidator<string> ValidadorString { get; } = validatorString;
    }
}
