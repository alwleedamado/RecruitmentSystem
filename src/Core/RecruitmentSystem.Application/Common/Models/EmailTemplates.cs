namespace RecruitmentSystem.Application.Common.Models;

public static class EmailTemplates
{
    public static (string Subject, string Body) ApplicationStatusChanged(string applicantName, string jobTitle, string newStatus)
    {
        var subject = $"Update on your application for {jobTitle}";
        var body = $@"
            <p>Hi {applicantName},</p>
            <p>The status of your application for <strong>{jobTitle}</strong> has changed to
            <strong>{newStatus}</strong>.</p>
            <p>Thank you for your interest.</p>";
        return (subject, body);
    }

    public static (string Subject, string Body) WelcomeEmail(string applicantName)
    {
        var subject = "Welcome!";
        var body = $@"
            <p>Hi {applicantName},</p>
            <p>Your account has been created successfully. Good luck with your applications!</p>";
        return (subject, body);
    }
}
