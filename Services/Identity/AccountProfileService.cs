using AzubiLog.Models;
using Microsoft.AspNetCore.Identity;

namespace AzubiLog.Services.Identity;

public sealed class AccountProfileService(
    ICurrentUserService currentUserService,
    UserManager<ApplicationUser> userManager) : IAccountProfileService
{
    public async Task<AccountProfileViewModel> GetProfileAsync(CancellationToken cancellationToken = default)
    {
        var user = await currentUserService.GetRequiredUserAsync(cancellationToken);

        return new AccountProfileViewModel
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email ?? string.Empty,
            School = user.School,
            ClassName = user.ClassName,
            TrainingOccupation = user.TrainingOccupation,
            WeeklyTargetHours = user.WeeklyTargetHours,
            AnnualVacationDays = user.AnnualVacationDays
        };
    }

    public async Task<bool> UpdateProfileAsync(AccountProfileViewModel model, CancellationToken cancellationToken = default)
    {
        var user = await currentUserService.GetRequiredUserAsync(cancellationToken);

        user.FirstName = model.FirstName.Trim();
        user.LastName = model.LastName.Trim();
        user.School = model.School.Trim();
        user.ClassName = model.ClassName.Trim();
        user.TrainingOccupation = model.TrainingOccupation.Trim();
        user.WeeklyTargetHours = model.WeeklyTargetHours;
        user.AnnualVacationDays = model.AnnualVacationDays;

        var result = await userManager.UpdateAsync(user);
        return result.Succeeded;
    }
}
