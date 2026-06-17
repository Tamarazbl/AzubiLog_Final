namespace AzubiLog.Services.Identity;

public interface IAccountProfileService
{
    Task<AccountProfileViewModel> GetProfileAsync(CancellationToken cancellationToken = default);
    Task<bool> UpdateProfileAsync(AccountProfileViewModel model, CancellationToken cancellationToken = default);
}
