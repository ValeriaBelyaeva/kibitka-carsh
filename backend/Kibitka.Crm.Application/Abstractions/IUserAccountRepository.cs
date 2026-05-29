using Kibitka.Crm.Domain.Entities;

namespace Kibitka.Crm.Application.Abstractions;

public interface IUserAccountRepository
{
    UserAccount? FindById(Guid id);

    UserAccount? FindByPhoneNumber(string phoneNumber);

    IReadOnlyCollection<UserAccount> GetAll();

    void Update(UserAccount user);
}
