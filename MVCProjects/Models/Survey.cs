using System.ComponentModel.DataAnnotations;

namespace MVCProjects.Models;

public class Survey
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<SurveyQuestion> Questions { get; set; } = new();
}

public class SurveyQuestion
{
    public int Id { get; set; }

    [Required]
    public int SurveyId { get; set; }

    [Required]
    public string Text { get; set; } = string.Empty;

    public Survey? Survey { get; set; }

    public List<SurveyAnswer> Answers { get; set; } = new();
}

public class SurveyAnswer
{
    public int Id { get; set; }

    [Required]
    public int QuestionId { get; set; }

    [Required]
    public string AnswerText { get; set; } = string.Empty;

    public SurveyQuestion? Question { get; set; }
}
