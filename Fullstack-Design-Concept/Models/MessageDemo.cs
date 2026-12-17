namespace Fullstack_Design_Concept.Models
{
    public class MessageDemo
    {
        public int Id { get; set; }
        public string SenderName { get; set; } = "";
        public string Text { get; set; } = "";
        public DateTime SentAt { get; set; }
        public bool IsRead { get; set; }
    }
    public static class SampleMessages
    {
        public static List<MessageDemo> Messages = new()
    {
        new() { Id = 1, SenderName = "Emma Lind", SentAt = new DateTime(2026, 12, 17, 9, 12, 0), IsRead = false,
            Text = "Hi! I saw your Cat adoption app and would love to help with the frontend. Are you still looking for people?" },
        new() { Id = 2, SenderName = "Omar Haddad", SentAt = new DateTime(2026, 12, 16, 18, 40, 0), IsRead = false,
            Text = "Your profile matches what we need for our Budget tracker. Do you have time for a quick chat this week?" },
        new() { Id = 3, SenderName = "Sara Nilsson", SentAt = new DateTime(2026, 12, 15, 14, 5, 0), IsRead = true,
            Text = "Thanks for joining the Study planner project! Our first meeting is on Monday at 10." },
        new() { Id = 4, SenderName = "Jonas Berg", SentAt = new DateTime(2026, 12, 12, 11, 30, 0), IsRead = true,
            Text = "Great work on the design so far. Could you share the logo files with the rest of the team?" }
    };
    }


}
