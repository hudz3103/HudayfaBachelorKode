using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class IndexModel : PageModel
{
    public record Theme(string Name, string Description, string First, string Second);
    public record Work(string Name, string Year, string Intro, string Directions, Theme[] Themes);
    public static readonly Work[] Works = [
        new("Helikopter", "1973", "Ovartacis helikopter i træ kan danne udgangspunkt for en samtale om længsel og frihed.",
            "Find Ovartacis helikopter. Spørg eventuelt en medarbejder om vej.", [
            new("Frihed", "Længsel, grænser og det uopnåelige", "Hvordan ændrer oplevelsen af at flyve vores forståelse af frihed og menneskelige begrænsninger?", "Kan følelsen af frihed i luften hjælpe os med at se vores problemer på jorden i et nyt perspektiv?"),
            new("Drømme", "Fantasier, håb og indre billeder", "Hvilken drøm synes I, helikopteren fortæller om?", "Hvad i værket får jer til at tænke på håb?"),
            new("Adfærd", "Vaner, mønstre og det vi gør", "Hvad forestiller I jer, at det krævede at bygge helikopteren?", "Hvilke spor af tålmodighed eller nysgerrighed ser I i værket?")
        ]),
        new("Komposition i rødt", "1981", "Se på de røde toner og værkets rytme. Læg mærke til, hvor blikket søger hen.",
            "Find Komposition i rødt. Tag jer god tid til at se de andre værker undervejs.", [
            new("Drømme og indre verdener", "Forestillinger, drømme og indre landskaber", "Hvilken indre verden forestiller I jer, når I ser værket?", "Hvilken stemning skaber de røde toner for jer?"),
            new("Identitet og forvandling", "Hvem du er, og hvem du er blevet", "Hvor ser I en forandring i kompositionen?", "Hvordan kunne farverne fortælle om en forvandling?"),
            new("Liv, død og eftermæle", "Mening, arv og det vi efterlader", "Hvad ved værket tror I, at andre vil huske?", "Hvad ville I fremhæve, hvis I skulle beskrive værket for en anden?")
        ])
    ];

    // Spillets tilstand beskriver, hvilken skærm gruppen skal se efter næste klik.
    // Station, spiller og tema starter ved 0, fordi de bruges som indeks i lister.
    public record Game(string Step = "intro", string[]? Names = null, int Station = 0, int Player = 0, int Topic = 0, bool Alternate = false);
    public Game State { get; private set; } = new();
    public Work Current => Works[State.Station];
    public string[] Names => State.Names ?? [];
    public string Active => Names.ElementAtOrDefault(State.Player) ?? "";
    public string? Error { get; private set; }
    public void OnGet() => State = Read();

    public IActionResult OnPost(string move, int count = 2, string[]? players = null, int topic = 0)
    {
        State = Read();
        // Hver regel matcher den aktuelle skærm og værdien fra den trykkede knap.
        // "with" kopierer spillets tilstand og ændrer kun de viste felter.
        var updated = (State.Step, move) switch
        {
            ("intro", "next") => State with { Step = "setup" },
            ("setup", "back") => State with { Step = "intro" },
            ("setup", "start") when count is >= 1 and <= 4 && players?.Length >= count &&
                players.Take(count).All(name => !string.IsNullOrWhiteSpace(name) && name.Length <= 30)
                => new Game("guide", players.Take(count).Select(name => name.Trim()).ToArray()),
            ("guide", "back") when State.Station == 0 => State with { Step = "setup" },
            ("guide", "next") => State with { Step = "scan" },
            ("scan", "back") => State with { Step = "guide" },
            ("scan", "simulate") => State with { Step = "work" },
            ("work", "next") or ("switch", "next") => State with { Step = "theme" },
            ("theme", "choose") when topic >= 0 && topic < Current.Themes.Length
                => State with { Step = "question", Topic = topic, Alternate = false },
            ("question", "alternate") or ("shared", "alternate") => State with { Alternate = !State.Alternate },
            ("question", "next") when State.Player + 1 < Names.Length
                => State with { Step = "switch", Player = State.Player + 1 },
            ("question", "next") => State with { Step = "round", Alternate = false },
            ("round", "next") => State with { Step = "shared" },
            ("shared", "next") when State.Station + 1 < Works.Length => new Game("guide", Names, State.Station + 1),
            ("shared", "next") => State with { Step = "finish" },
            ("finish", "restart") => new Game(),
            _ => State
        };

        if (State.Step == "setup" && move == "start" && updated == State)
        {
            Error = "Skriv et navn eller kaldenavn på højst 30 tegn for hver deltager.";
            return Page();
        }

        // Gem forløbet for denne browser, og vis den nye skærm med en GET.
        HttpContext.Session.SetString("game", JsonSerializer.Serialize(updated));
        return RedirectToPage();
    }

    private Game Read() => HttpContext.Session.GetString("game") is { } json
        ? JsonSerializer.Deserialize<Game>(json) ?? new Game() : new Game();
}
