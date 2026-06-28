namespace BitTemplateTest.Shared.Infrastructure.Services.Contracts;

public interface IDateTimeProvider
{
    DateTimeOffset GetCurrentDateTime();
}
