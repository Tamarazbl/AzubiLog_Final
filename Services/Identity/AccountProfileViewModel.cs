namespace AzubiLog.Services.Identity;

public sealed class AccountProfileViewModel
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string School { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public string TrainingOccupation { get; set; } = string.Empty;
    public double WeeklyTargetHours { get; set; } = 40;
    public int AnnualVacationDays { get; set; } = 30;
}
