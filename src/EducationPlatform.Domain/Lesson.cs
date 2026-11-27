namespace EducationPlatform.Domain;

public sealed class Lesson
{
    public const int MaxTitleLength = 200;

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
        if (string.IsNullOrWhiteSpace(title) || title.Length > MaxTitleLength)
        {
            throw new ArgumentException("Title is required and must be at most 200 characters.", nameof(title));
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException("Title is required.", nameof(content));
        }

        return new Lesson(title, description, content);
    }
}
