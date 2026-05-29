namespace Kibitka.Crm.Application.Requests;

public sealed record TopUpWalletRequest(Guid UserId, decimal Amount);
