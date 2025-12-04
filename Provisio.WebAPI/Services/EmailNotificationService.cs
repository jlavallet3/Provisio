namespace Provisio.WebAPI.Services;

public class EmailNotificationService
{
    private readonly ILogger<EmailNotificationService> _logger;
    // In production, inject an email provider (SendGrid, MailKit, etc.)

    public EmailNotificationService(ILogger<EmailNotificationService> logger)
    {
        _logger = logger;
    }

    public async Task SendAnalysisCompleteNotificationAsync(int analyzedCount, string userEmail = "user@example.com")
    {
        _logger.LogInformation($"?? NOTIFICATION: Analysis complete for {analyzedCount} ticker(s).");
        
        // TODO: Replace with actual email sending
        // For now, just log it
        _logger.LogInformation($"Would send email to: {userEmail}");
        _logger.LogInformation($"Subject: Your Market Signals are Ready!");
        _logger.LogInformation($"Body: We've completed analyzing {analyzedCount} investments. View your results at: [Market Signals Page]");
        
        await Task.CompletedTask;
        
        // EXAMPLE with SendGrid (commented out):
        // var client = new SendGridClient(apiKey);
        // var from = new EmailAddress("noreply@provisio.com", "Provisio");
        // var to = new EmailAddress(userEmail);
        // var subject = "Your Market Signals are Ready!";
        // var htmlContent = $"<p>We've completed analyzing {analyzedCount} investments.</p>";
        // var msg = MailHelper.CreateSingleEmail(from, to, subject, "", htmlContent);
        // await client.SendEmailAsync(msg);
    }
}
