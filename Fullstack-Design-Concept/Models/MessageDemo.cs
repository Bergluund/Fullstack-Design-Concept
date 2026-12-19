namespace Fullstack_Design_Concept.Models
{
    public class MessageDemo
    {
        public int Id { get; set; }
        public string SenderName { get; set; } = "";
        public string Text { get; set; } = "";
        public DateTime SentAt { get; set; }
        public bool IsRead { get; set; }

        public int RecipientId { get; set; }
    }
    

}
