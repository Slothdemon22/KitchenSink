using System.Net;
using System.Net.Mail;
using CentralKitchen.Shared.Models.Accounts;
using MimeKit;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Identity.Data;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace CentralKitchen.API.Services
{
    public class Email : IEmail
    {
        private readonly IConfiguration _Configuration;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public Email(IConfiguration configuration, IWebHostEnvironment webHostEnvironment)
        {
            _Configuration = configuration;
            _webHostEnvironment = webHostEnvironment;
        }

        //Email Without Template
        public async Task SendEmail(string To, string Subject, string Body)
        {
            var emailMessage = new MimeMessage();
            emailMessage.From.Add(MailboxAddress.Parse(_Configuration.GetValue<string>("EmailConfiguration:Email")));
            emailMessage.To.Add(MailboxAddress.Parse(To));
            emailMessage.Subject = Subject;
            emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Html)
            {
                Text = Body
            };


            using (var client = new SmtpClient())
            {
                var Email = _Configuration.GetValue<string>("EmailConfiguration:Email");
                var Password = _Configuration.GetValue<string>("EmailConfiguration:Password");
                var Host = _Configuration.GetValue<string>("EmailConfiguration:Host");
                var Port = _Configuration.GetValue<int>("EmailConfiguration:Port");

                await client.ConnectAsync(Host, Port,
                    MailKit.Security.SecureSocketOptions.StartTls); // Connect to the server with TLS
                client.AuthenticationMechanisms.Remove("XOAUTH2"); // Remove OAuth2 if using basic authentication
                await client.AuthenticateAsync(Email, Password);

                await client.SendAsync(emailMessage);
                await client.DisconnectAsync(true);
            }
        }

        //Email with Template
        public async Task SendRegisterEmail(string To, string Subject, string Body,
            AccountRegisterationRequest accountRegisterationRequest)
        {
            var emailMessage = new MimeMessage();
            emailMessage.From.Add(MailboxAddress.Parse(_Configuration.GetValue<string>("EmailConfiguration:Email")));
            emailMessage.To.Add(MailboxAddress.Parse(To));

            try
            {
                string filePath = "wwwroot/assets/emails/RegisterSuccessful.html";
                string htmlContent = await File.ReadAllTextAsync(filePath);
                htmlContent = htmlContent.Replace("@username", accountRegisterationRequest.ContactName)
                    .Replace("@mobileNumber", accountRegisterationRequest.MobileNumber);

                emailMessage.Subject = Subject;
                emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Html)
                {
                    Text = htmlContent
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return;
            }


            using (var client = new SmtpClient())
            {
                var Email = _Configuration.GetValue<string>("EmailConfiguration:Email");
                var Password = _Configuration.GetValue<string>("EmailConfiguration:Password");
                var Host = _Configuration.GetValue<string>("EmailConfiguration:Host");
                var Port = _Configuration.GetValue<int>("EmailConfiguration:Port");

                await client.ConnectAsync(Host, Port,
                    MailKit.Security.SecureSocketOptions.StartTls); // Connect to the server with TLS
                client.AuthenticationMechanisms.Remove("XOAUTH2"); // Remove OAuth2 if using basic authentication
                await client.AuthenticateAsync(Email, Password);

                await client.SendAsync(emailMessage);
                await client.DisconnectAsync(true);
            }
        }

        public async Task SendConfirmationEmail(string To, string Subject, string Body, string ContactName)
        {
            var emailMessage = new MimeMessage();
            emailMessage.From.Add(MailboxAddress.Parse(_Configuration.GetValue<string>("EmailConfiguration:Email")));
            emailMessage.To.Add(MailboxAddress.Parse(To));

            try
            {
                string filePath = "wwwroot/assets/emails/EmailConfirmation.html";
                string htmlContent = await File.ReadAllTextAsync(filePath);
                htmlContent = htmlContent.Replace("@userName", ContactName)
                    .Replace("@confirmationLink", Body);

                emailMessage.Subject = Subject;
                emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Html)
                {
                    Text = htmlContent
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return;
            }


            using (var client = new SmtpClient())
            {
                var Email = _Configuration.GetValue<string>("EmailConfiguration:Email");
                var Password = _Configuration.GetValue<string>("EmailConfiguration:Password");
                var Host = _Configuration.GetValue<string>("EmailConfiguration:Host");
                var Port = _Configuration.GetValue<int>("EmailConfiguration:Port");

                await client.ConnectAsync(Host, Port,
                    MailKit.Security.SecureSocketOptions.StartTls); // Connect to the server with TLS
                client.AuthenticationMechanisms.Remove("XOAUTH2"); // Remove OAuth2 if using basic authentication
                await client.AuthenticateAsync(Email, Password);

                await client.SendAsync(emailMessage);
                await client.DisconnectAsync(true);
            }
        }


        public async Task SendCredentialsEmail(string To, string Subject, string Body, string ContactName)
        {
            var emailMessage = new MimeMessage();
            emailMessage.From.Add(MailboxAddress.Parse(_Configuration.GetValue<string>("EmailConfiguration:Email")));
            emailMessage.To.Add(MailboxAddress.Parse(To));

            try
            {
                string filePath = "wwwroot/assets/emails/EmailCredentials.html";
                string htmlContent = await File.ReadAllTextAsync(filePath);
                htmlContent = htmlContent.Replace("@userName", ContactName)
                    .Replace("@password", "aABC123!!!")
                    .Replace("@login", "https://centralkitchen.us/login");

                emailMessage.Subject = Subject;
                emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Html)
                {
                    Text = htmlContent
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return;
            }


            using (var client = new SmtpClient())
            {
                var Email = _Configuration.GetValue<string>("EmailConfiguration:Email");
                var Password = _Configuration.GetValue<string>("EmailConfiguration:Password");
                var Host = _Configuration.GetValue<string>("EmailConfiguration:Host");
                var Port = _Configuration.GetValue<int>("EmailConfiguration:Port");

                await client.ConnectAsync(Host, Port,
                    MailKit.Security.SecureSocketOptions.StartTls); // Connect to the server with TLS
                client.AuthenticationMechanisms.Remove("XOAUTH2"); // Remove OAuth2 if using basic authentication
                await client.AuthenticateAsync(Email, Password);

                await client.SendAsync(emailMessage);
                await client.DisconnectAsync(true);
            }
        }
    }
}