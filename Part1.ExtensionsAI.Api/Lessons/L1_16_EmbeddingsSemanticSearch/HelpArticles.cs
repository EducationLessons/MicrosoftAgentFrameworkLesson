namespace Part1.ExtensionsAI.Api.Lessons.L1_16_EmbeddingsSemanticSearch;

public static class HelpArticles
{
    public static readonly HelpArticle[] All =
    [
        new("Reset your password", "Open the sign-in page, choose Forgot password, and follow the link that we send to your email address."),
        new("Connect to the office Wi-Fi", "Select the network Office-Staff and sign in with your work account. Guests use the network Office-Guest."),
        new("Work from home with the VPN", "Start the VPN app before you open internal websites or shared folders from outside the office."),
        new("Request a new laptop", "Laptops are replaced every four years. Ask your manager to approve the request in the hardware shop."),
        new("Fix error E-4012 when printing", "The printer has lost its connection to the print server. Restart the printer and send the document again."),
        new("Fix error E-4021 when printing", "The paper tray is empty or not closed. Add paper, close the tray, and press OK on the printer."),
        new("Share a calendar with a colleague", "Open the calendar settings, choose Share, and select who can see or change your appointments."),
        new("Report a suspicious email", "Do not open links or attachments. Choose Report phishing in the mail app, and the security team checks the message.")
    ];
}

public record HelpArticle(string Title, string Text);
