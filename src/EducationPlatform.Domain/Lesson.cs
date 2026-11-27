namespace EducationPlatform.Domain;

public sealed class Lesson
{
    private Lesson(string title, string description, string content)
    {
        Id = Guid.NewGuid();
        Title = title;
        Description = description;
        Content = content;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public string Content { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public static Lesson Create(string title, string description, string content)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Length > 200)
        {
            throw new ArgumentException("title");
        }

        return new Lesson(title, description, content);
    }
}
