using Kibitka.Crm.Application.Abstractions;
using Kibitka.Crm.Application.Dto.Public;
using Kibitka.Crm.Application.Exceptions;
using Kibitka.Crm.Application.Requests;
using Kibitka.Crm.Domain.Entities;

namespace Kibitka.Crm.Application.Services;

public sealed class WalletApplicationService
{
    private readonly IUserAccountRepository _userAccountRepository;

    public WalletApplicationService(IUserAccountRepository userAccountRepository)
    {
        _userAccountRepository = userAccountRepository ?? throw new ArgumentNullException(nameof(userAccountRepository));
    }

    public UserProfileDto GetProfile(Guid userId)
    {
        UserAccount user = _userAccountRepository.FindById(userId)
            ?? throw new EntityNotFoundException("User was not found.");

        return BuildProfile(user);
    }

    public UserProfileDto TopUp(TopUpWalletRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        UserAccount user = _userAccountRepository.FindById(request.UserId)
            ?? throw new EntityNotFoundException("User was not found.");

        user.TopUp(request.Amount);
        _userAccountRepository.Update(user);

        return BuildProfile(user);
    }

    private static UserProfileDto BuildProfile(UserAccount user)
    {
        return new UserProfileDto(
            user.Id,
            user.FullName,
            user.PhoneNumber,
            user.Balance,
            user.Status.ToString(),
            user.ActiveTripId is not null);
    }
}
