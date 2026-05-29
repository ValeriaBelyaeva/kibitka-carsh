using Kibitka.Crm.Application.Abstractions;
using Kibitka.Crm.Application.Dto.Crm;
using Kibitka.Crm.Application.Exceptions;
using Kibitka.Crm.Application.Requests;
using Kibitka.Crm.Domain.Entities;
using Kibitka.Crm.Domain.Enums;
using Kibitka.Crm.Domain.Exceptions;

namespace Kibitka.Crm.Application.Services;

public sealed class DriverProfilesApplicationService
{
    private readonly IUserAccountRepository _userAccountRepository;
    private readonly IDriverProfileRepository _driverProfileRepository;
    private readonly IClock _clock;

    public DriverProfilesApplicationService(
        IUserAccountRepository userAccountRepository,
        IDriverProfileRepository driverProfileRepository,
        IClock clock)
    {
        _userAccountRepository = userAccountRepository ?? throw new ArgumentNullException(nameof(userAccountRepository));
        _driverProfileRepository = driverProfileRepository ?? throw new ArgumentNullException(nameof(driverProfileRepository));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
    }

    public IReadOnlyCollection<CrmDriverProfileDto> GetProfiles()
    {
        return _driverProfileRepository.GetAll().Select(BuildProfile).ToList();
    }

    public CrmDriverProfileDto GetProfile(Guid profileId)
    {
        DriverProfile profile = _driverProfileRepository.FindById(profileId)
            ?? throw new EntityNotFoundException("Driver profile was not found.");

        return BuildProfile(profile);
    }

    public CrmDriverProfileDto CreateProfile(CreateDriverProfileRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        _ = _userAccountRepository.FindById(request.UserId)
            ?? throw new EntityNotFoundException("User was not found.");

        DriverProfile? existingProfile = _driverProfileRepository.FindByUserId(request.UserId);

        if (existingProfile is not null)
            throw new BusinessRuleViolationException("User already has a driver profile.");

        var profile = new DriverProfile(
            Guid.NewGuid(),
            request.UserId,
            request.LicenseNumber,
            request.LicenseIssuedAt,
            request.LicenseExpiresAt,
            DriverProfileStatus.Pending);

        _driverProfileRepository.Add(profile);

        return BuildProfile(profile);
    }

    public CrmDriverProfileDto UpdateProfile(Guid profileId, UpdateDriverProfileRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        DriverProfile profile = _driverProfileRepository.FindById(profileId)
            ?? throw new EntityNotFoundException("Driver profile was not found.");

        profile.UpdateLicense(request.LicenseNumber, request.LicenseIssuedAt, request.LicenseExpiresAt);
        _driverProfileRepository.Update(profile);

        return BuildProfile(profile);
    }

    public CrmDriverProfileDto VerifyProfile(Guid profileId)
    {
        DriverProfile profile = _driverProfileRepository.FindById(profileId)
            ?? throw new EntityNotFoundException("Driver profile was not found.");

        profile.Verify(_clock.GetUtcNow());
        _driverProfileRepository.Update(profile);

        return BuildProfile(profile);
    }

    public CrmDriverProfileDto RejectProfile(Guid profileId, RejectDriverProfileRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        DriverProfile profile = _driverProfileRepository.FindById(profileId)
            ?? throw new EntityNotFoundException("Driver profile was not found.");

        profile.Reject(request.Reason);
        _driverProfileRepository.Update(profile);

        return BuildProfile(profile);
    }

    private static CrmDriverProfileDto BuildProfile(DriverProfile profile)
    {
        return new CrmDriverProfileDto(
            profile.Id,
            profile.UserId,
            profile.LicenseNumber,
            profile.LicenseIssuedAt.ToString("O"),
            profile.LicenseExpiresAt.ToString("O"),
            profile.Status.ToString(),
            profile.VerifiedAt?.ToUniversalTime().ToString("O"),
            profile.RejectionReason);
    }
}
