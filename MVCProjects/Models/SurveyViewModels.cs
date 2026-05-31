using System.ComponentModel.DataAnnotations;

namespace MVCProjects.Models;

public class SurveyCreateViewModel
{
    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string QuestionsText { get; set; } = string.Empty;
}

public class SurveyResultsViewModel
{
    public string Title { get; set; } = string.Empty;
    public List<SurveyQuestionResult> Questions { get; set; } = new();
}

public class SurveyQuestionResult
{
    public string QuestionText { get; set; } = string.Empty;
    public int TotalAnswers { get; set; }
    public List<SurveyAnswerResult> Answers { get; set; } = new();
}

public class SurveyAnswerResult
{
    public string AnswerText { get; set; } = string.Empty;
    public int Count { get; set; }
    public double Percent { get; set; }
}
