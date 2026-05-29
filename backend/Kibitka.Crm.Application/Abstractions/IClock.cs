namespace Kibitka.Crm.Application.Abstractions;

public interface IClock
{
    DateTimeOffset GetUtcNow();
}
