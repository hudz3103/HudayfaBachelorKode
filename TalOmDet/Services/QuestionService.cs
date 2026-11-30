
using TalOmDet.Models;

namespace TalOmDet.Services;

public static class QuestionService
{
    public static string[] AvailableQuestions(
        string[] questions,
        string[]? usedQuestions)
    {
        var used = usedQuestions ?? [];

        return questions
            .Where(question => !used.Contains(question))
            .ToArray();
    }

    public static bool HasAvailableQuestions(
        string[] questions,
        string[]? usedQuestions)
    {
        return AvailableQuestions(
            questions,
            usedQuestions
        ).Length > 0;
    }

    public static GameState Draw(
        GameState state,
        string[] questions)
    {
        var available = AvailableQuestions(
            questions,
            state.UsedQuestions
        );

        // Gentag ikke tidligere viste spørgsmål.
        if (available.Length == 0)
        {
            return state with
            {
                CurrentQuestion = null
            };
        }

        // Vælg et tilfældigt spørgsmål.
        var index = Random.Shared.Next(available.Length);

        var question = available[index];

        // Registrer spørgsmålet som vist.
        return state with
        {
            CurrentQuestion = question,

            UsedQuestions = (state.UsedQuestions ?? [])
                .Append(question)
                .ToArray()
        };
    }
}
