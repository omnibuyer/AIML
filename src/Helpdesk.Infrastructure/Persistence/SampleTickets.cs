using Helpdesk.Core.Entities;
using Helpdesk.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Infrastructure.Persistence;

/// <summary>
/// Sample data for local development. Kept out of the migrations so that deploying them
/// never puts fake tickets in a real queue.
/// </summary>
public static class SampleTickets
{
    public static void Seed(DbContext db)
    {
        if (db.Set<Ticket>().Any())
            return;

        const string aiDraft =
            "Hi Jordan,\n\nSorry you're still locked out. We're looking into it and will get back to you shortly.";

        db.AddRange(
            new Ticket
            {
                Subject = "Can't log in to my account",
                Body = "Hi, I reset my password this morning but I still can't log in. Can you help?",
                SenderEmail = "jordan@example.com",
                SenderName = "Jordan Lee",
                ThreadId = "sample-thread-1",
                MessageId = "sample-message-1",
                Category = Category.AccountLogin,
                NoKbMatch = true,
                ReceivedAt = DateTimeOffset.UtcNow.AddHours(-3),
                Summary = "Still locked out after resetting their password.",
                Draft = new Draft
                {
                    Body = aiDraft,
                    OriginalAiBody = aiDraft,
                    IsAiGenerated = true
                }
            },
            new Ticket
            {
                Subject = "Question about my invoice",
                Body = "Hello, I think I was charged twice this month. Could you check?",
                SenderEmail = "sam@example.com",
                SenderName = "Sam Rivera",
                ThreadId = "sample-thread-2",
                MessageId = "sample-message-2",
                ReceivedAt = DateTimeOffset.UtcNow.AddHours(-1)
            });

        db.SaveChanges();
    }
}
