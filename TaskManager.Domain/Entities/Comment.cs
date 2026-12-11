namespace TaskManager.Domain.Entities
{
    public class Comment
    {
        public Guid Id { get; set; }
        public Guid TaskItemId { get; set; }
        public Guid AuthorId { get; set; }
        public string Text { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public TaskItem TaskItem { get; set; } = null!;
        public User Author { get; set; } = null!;
    }
}
