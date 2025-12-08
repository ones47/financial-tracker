namespace AuthServer.Models
{
    /// <summary>
    /// The transaction label.
    /// </summary>
    public class TransactionLabel
    {
        /// <summary>
        /// Gets or sets the ID.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the user ID.
        /// </summary>
        public int? UserId { get; set; }

        /// <summary>
        /// Gets or sets the label name.
        /// </summary>
        public string LabelName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the icon name.
        /// </summary>
        public string IconName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the color code.
        /// </summary>
        public string ColorCode { get; set; } = "#6c757d";

        /// <summary>
        /// Gets or sets a value indicating whether the label is a system label.
        /// </summary>
        public bool IsSystem { get; set; }

        /// <summary>
        /// Gets or sets the created at date.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the user.
        /// </summary>
        public User? User { get; set; }

        /// <summary>
        /// Gets or sets the transactions.
        /// </summary>
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }

    /// <summary>
    /// The request to create a label.
    /// </summary>
    public class CreateLabelRequest
    {
        /// <summary>
        /// Gets or sets the label name.
        /// </summary>
        public string LabelName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the icon name.
        /// </summary>
        public string IconName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the color code.
        /// </summary>
        public string ColorCode { get; set; } = "#6c757d";
    }

    /// <summary>
    /// The label DTO.
    /// </summary>
    public class LabelDto
    {
        /// <summary>
        /// Gets or sets the ID.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the label name.
        /// </summary>
        public string LabelName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the icon name.
        /// </summary>
        public string IconName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the color code.
        /// </summary>
        public string ColorCode { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the label is a system label.
        /// </summary>
        public bool IsSystem { get; set; }
    }

    /// <summary>
    /// The label response.
    /// </summary>
    public class LabelResponse
    {
        /// <summary>
        /// Gets or sets a value indicating whether the response is successful.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the label.
        /// </summary>
        public LabelDto? Label { get; set; }

        /// <summary>
        /// Gets or sets the labels.
        /// </summary>
        public List<LabelDto>? Labels { get; set; }
    }
}