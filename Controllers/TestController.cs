using Microsoft.AspNetCore.Mvc;

public class TestController : Controller
{
    // Показати тест
    public IActionResult Index()
    {
        return View();
    }

    // Обробка результатів
    [HttpPost]
    public IActionResult Result(string q1, string q2, string q3, string q4, string q5,
                                string q6, string q7, string q8, string q9, string q10)
    {
        int score = 0;

        // Приклад: правильні відповіді
        string[] correct = { "1", "0", "1", "1", "0", "1", "0", "1", "1", "0" };
        string[] answers = { q1, q2, q3, q4, q5, q6, q7, q8, q9, q10 };

        for (int i = 0; i < 10; i++)
            if (answers[i] == correct[i]) score++;

        ViewBag.Score = score;
        return View();
    }
}