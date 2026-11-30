
namespace TalOmDet.Models;

public record Artwork(
    int Id,
    string Name,
    string QrCode,
    string Image,
    string Intro,
    Theme[] Themes,
    string[] SharedQuestions
);
