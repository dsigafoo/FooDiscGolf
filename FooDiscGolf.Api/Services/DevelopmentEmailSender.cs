using FooDiscGolf.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace FooDiscGolf.Api.Services;

public class DevelopmentEmailSender : IEmailSender<ApplicationUser>
{
    private readonly ILogger<DevelopmentEmailSender> _logger;

    public DevelopmentEmailSender(
        ILogger<DevelopmentEmailSender> logger)
    {
        _logger = logger;
    }

    public Task SendConfirmationLinkAsync(
        ApplicationUser user,
        string email,
        string confirmationLink)
    {
        _logger.LogInformation(
            "EMAIL CONFIRMATION LINK for {Email}: {ConfirmationLink}",
            email,
            confirmationLink);

        return Task.CompletedTask;
    }

    public Task SendPasswordResetLinkAsync(
        ApplicationUser user,
        string email,
        string resetLink)
    {
        _logger.LogInformation(
            "PASSWORD RESET LINK for {Email}: {ResetLink}",
            email,
            resetLink);

        return Task.CompletedTask;
    }

    public Task SendPasswordResetCodeAsync(
        ApplicationUser user,
        string email,
        string resetCode)
    {
        _logger.LogInformation(
            "PASSWORD RESET CODE for {Email}: {ResetCode}",
            email,
            resetCode);

        return Task.CompletedTask;
    }
}
