using System;
using System.Collections.Generic;
using System.Text;

namespace PentagonLauncher.Backend.Services
{
    public interface IEmailSender
    {
        Task SendAsync(
                string recipientEmail,
                string subject,
                string body,
                CancellationToken cancellationToken = default);
    }
}
