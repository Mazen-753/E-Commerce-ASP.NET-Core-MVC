using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;

namespace Utility
{
    public class EmailSender : IEmailSender
    {
        private readonly IConfiguration configuration;

        public EmailSender(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public Task SendEmailAsync(string email, string subject, string message)
        {
            var emailConfig = configuration.GetSection("EmailSender");
            var client = new SmtpClient(emailConfig["Host"], int.Parse(emailConfig["Port"]))
            {
                EnableSsl = bool.Parse(emailConfig["EnableSSL"]),
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(emailConfig["Username"], emailConfig["Password"])
            };

            var mailMassage = new MailMessage(
                from: emailConfig["Username"],
                to: email,
                subject,
                message)
            { IsBodyHtml = true };
            return client.SendMailAsync(mailMassage);
        }
    }
}
