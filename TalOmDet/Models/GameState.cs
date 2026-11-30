
namespace TalOmDet.Models;

public record GameState(
    string Step = "intro",
    string[]? Names = null,
    int Station = 0,
    int Player = 0,
    int Topic = 0,
    string? CurrentQuestion = null,
    string[]? UsedQuestions = null,
    int[]? Visited = null
);
