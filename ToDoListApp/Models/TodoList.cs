namespace ToDoListApp.Models
{
    public class TodoList
    {
        internal DateTime Deadline;

        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DeadLine { get; set; }
        public string? Filename { get; set; }
        public string? FilePath { get; set; }
        public string? FileType { get; set; }
    }
}
