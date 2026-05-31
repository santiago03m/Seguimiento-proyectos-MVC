using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCProjects.Data;
using MVCProjects.Models;

namespace MVCProjects.Controllers;

public class SurveysController : Controller
{
    private readonly AppDbContext _db;

    public SurveysController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var surveys = await _db.Surveys
            .Include(s => s.Questions)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();

        return View(surveys);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new SurveyCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SurveyCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var questions = model.QuestionsText
            .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToList();

        if (questions.Count == 0)
        {
            ModelState.AddModelError(nameof(model.QuestionsText), "Escribe al menos una pregunta.");
            return View(model);
        }

        var survey = new Survey
        {
            Title = model.Title,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var question in questions)
        {
            survey.Questions.Add(new SurveyQuestion { Text = question });
        }

        _db.Surveys.Add(survey);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = survey.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var survey = await _db.Surveys
            .Include(s => s.Questions)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (survey is null)
        {
            return NotFound();
        }

        return View(survey);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Details(int id, IFormCollection form)
    {
        var survey = await _db.Surveys
            .Include(s => s.Questions)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (survey is null)
        {
            return NotFound();
        }

        var added = 0;
        foreach (var question in survey.Questions)
        {
            var key = $"answers[{question.Id}]";
            var answerText = form[key].ToString();
            if (!string.IsNullOrWhiteSpace(answerText))
            {
                _db.SurveyAnswers.Add(new SurveyAnswer
                {
                    QuestionId = question.Id,
                    AnswerText = answerText.Trim()
                });
                added++;
            }
        }

        if (added == 0)
        {
            ModelState.AddModelError(string.Empty, "Escribe al menos una respuesta.");
            return View(survey);
        }

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Results), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Results(int id)
    {
        var survey = await _db.Surveys
            .Include(s => s.Questions)
            .ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (survey is null)
        {
            return NotFound();
        }

        var viewModel = new SurveyResultsViewModel
        {
            Title = survey.Title
        };

        foreach (var question in survey.Questions)
        {
            var total = question.Answers.Count;
            var answers = question.Answers
                .GroupBy(a => a.AnswerText.Trim())
                .Select(group => new SurveyAnswerResult
                {
                    AnswerText = group.Key,
                    Count = group.Count(),
                    Percent = total == 0 ? 0 : Math.Round(group.Count() * 100.0 / total, 1)
                })
                .OrderByDescending(a => a.Count)
                .ToList();

            viewModel.Questions.Add(new SurveyQuestionResult
            {
                QuestionText = question.Text,
                TotalAnswers = total,
                Answers = answers
            });
        }

        return View(viewModel);
    }
}
