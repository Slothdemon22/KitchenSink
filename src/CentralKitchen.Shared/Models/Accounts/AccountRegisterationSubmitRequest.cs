namespace CentralKitchen.Shared.Models.Accounts;

public class AccountRegisterationSubmitRequest
{
    public string? Comments { get; set; } = String.Empty;
    public string CaptchaResponse { get; set; } = String.Empty;
    public string Question { get; set; } = String.Empty;
}