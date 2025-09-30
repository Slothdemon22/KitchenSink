using CentralKitchen.Shared.Models.Accounts;
using Microsoft.AspNetCore.Identity.Data;

namespace CentralKitchen.API.Services
{
    public interface IEmail
    {
        Task SendEmail(string To, string Subject, string Body); 
        Task SendRegisterEmail(string To, string Subject, string Body, AccountRegisterationRequest accountRegisterationRequest); 
        Task SendConfirmationEmail(string To, string Subject, string Body, string ContactName); 
        Task SendCredentialsEmail(string To, string Subject, string Body, string ContactName); 
    }
}
