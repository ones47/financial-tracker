namespace AuthServer.Models
{
    public class TransactionLabel
    {
        public int Id { get; set; }
        public int? UserId { get; set; }  // Null for system labels
        public string LabelName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string IconName { get; set; } = string.Empty;
        public string ColorCode { get; set; } = "#6c757d";
        public bool IsSystem { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public User? User { get; set; }
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }

    public class CreateLabelRequest
    {
        public string LabelName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string IconName { get; set; } = string.Empty;
        public string ColorCode { get; set; } = "#6c757d";
    }

    public class LabelDto
    {
        public int Id { get; set; }
        public string LabelName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string IconName { get; set; } = string.Empty;
        public string ColorCode { get; set; } = string.Empty;
        public bool IsSystem { get; set; }
    }

    public class LabelResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public LabelDto? Label { get; set; }
        public List<LabelDto>? Labels { get; set; }
    }
}