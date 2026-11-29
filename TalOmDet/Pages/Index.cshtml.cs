
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class IndexModel : PageModel
{
    // Datamodel for et samtaletema.
    public record Theme(
        string Name,
        string Description,
        string First,
        string Second
    );

    // Datamodel for en museumsstation.
    public record Work(
        int Id,
        string Name,
        string QrCode,
        string Image,
        string Intro,
        Theme[] Themes
    );

    // Museets tre stationer.
    public static readonly Work[] Works =
    [
        new(
            1,
            "Helikopteren",
            "TALOMDET-01",
            "/images/artwork-1.png",
            "Betragt helikopteren og reflekter over menneskets længsel efter frihed.",
            [
                new(
                    "Frihed",
                    "Længsel, grænser og det uopnåelige",
                    "Hvordan ændrer oplevelsen af at flyve vores forståelse af frihed og menneskelige begrænsninger?",
                    "Kan følelsen af frihed i luften hjælpe os med at se vores problemer på jorden i et nyt perspektiv?"
                ),

                new(
                    "Drømme",
                    "Fantasier, håb og indre billeder",
                    "Hvilken drøm synes I, helikopteren fortæller om?",
                    "Hvad i værket får jer til at tænke på håb?"
                ),

                new(
                    "Adfærd",
                    "Vaner, mønstre og det vi gør",
                    "Hvad forestiller I jer, at det krævede at bygge helikopteren?",
                    "Hvilke spor af tålmodighed eller nysgerrighed ser I i værket?"
                )
            ]
        ),

        new(
            2,
            "Ovartacis værelse",
            "TALOMDET-02",
            "/images/artwork-2.png",
            "Tag et øjeblik til at betragte værelset og de genstande, der omgiver jer.",
            [
                new(
                    "Tryghed",
                    "Ro, nærvær og personlige rum",
                    "Hvad betyder det for dig at have et sted, hvor du føler dig tryg?",
                    "Hvad gør et rum til et hjem?"
                ),

                new(
                    "Identitet",
                    "Hvem vi er, og hvordan vi udtrykker os",
                    "Hvad kan et menneskes værelse fortælle om dets identitet?",
                    "Hvilke genstande i dit eget hjem fortæller noget om dig?"
                ),

                new(
                    "Ensomhed og fællesskab",
                    "Alenetid, relationer og tilhørsforhold",
                    "Hvad er forskellen på at være alene og at føle sig ensom?",
                    "Hvornår oplever du en følelse af fællesskab?"
                )
            ]
        ),

        new(
            3,
            "Maleriet",
            "TALOMDET-03",
            "/images/artwork-3.png",
            "Betragt maleriets farver, former og detaljer. Læg mærke til, hvilke tanker og følelser det vækker.",
            [
                new(
                    "Drømme og indre verdener",
                    "Forestillinger, drømme og indre landskaber",
                    "Hvilken indre verden forestiller I jer, når I ser værket?",
                    "Hvilken stemning skaber maleriet for jer?"
                ),

                new(
                    "Identitet og forvandling",
                    "Hvem du er, og hvem du er blevet",
                    "Hvor ser I en forandring i maleriet?",
                    "Hvordan kunne farverne fortælle om en forvandling?"
                ),

                new(
                    "Liv og eftermæle",
                    "Mening, arv og det vi efterlader",
                    "Hvad ved værket tror I, at andre vil huske?",
                    "Hvad ville I fremhæve, hvis I skulle beskrive værket for en anden?"
                )
            ]
        )
    ];

    // Spillets aktuelle tilstand.
    public record Game(
        string Step = "intro",
        string[]? Names = null,
        int Station = 0,
        int Player = 0,
        int Topic = 0,
        bool Alternate = false,
        bool HasChildren = false,
        int[]? Visited = null
    );

    public Game State { get; private set; } = new();

    public Work Current => Works[State.Station];

    public string[] Names => State.Names ?? [];

    public int[] Visited => State.Visited ?? [];

    public bool FirstStationCompleted => Visited.Contains(1);

    public string Active =>
        Names.ElementAtOrDefault(State.Player) ?? "";

    public string? Error { get; private set; }

    public void OnGet()
    {
        State = Read();
    }

    public IActionResult OnPost(
        string move,
        int count = 2,
        string[]? players = null,
        int topic = 0,
        bool hasChildren = false,
        string? qrCode = null)
    {
        State = Read();

        // Valider spilleropsætning.
        if (State.Step == "setup" && move == "start")
        {
            if (count != 2 ||
                players is null ||
                players.Length != 2 ||
                players.Any(name =>
                    string.IsNullOrWhiteSpace(name) ||
                    name.Length > 30))
            {
                Error = "Indtast et navn eller kaldenavn for begge spillere.";

                State = State with
                {
                    Names = players,
                    HasChildren = hasChildren
                };

                return Page();
            }
        }

        // Identificer stationen ud fra QR-kodens indhold.
        if (State.Step == "scan" && move == "scan")
        {
            return HandleScan(qrCode);
        }

        // Bestem spillets næste tilstand.
        var updated = (State.Step, move) switch
        {
            ("intro", "next") =>
                State with
                {
                    Step = "setup"
                },

            ("setup", "back") =>
                State with
                {
                    Step = "intro",
                    Names = players,
                    HasChildren = hasChildren
                },

            ("setup", "start") =>
                new Game(
                    Step: "guide",
                    Names: players!
                        .Select(name => name.Trim())
                        .ToArray(),
                    HasChildren: hasChildren
                ),

            ("guide", "back") =>
                State with
                {
                    Step = "setup"
                },

            ("guide", "next") =>
                State with
                {
                    Step = "scan"
                },

            ("scan", "back") =>
                State with
                {
                    Step = FirstStationCompleted
                        ? "explore"
                        : "guide"
                },

            ("work", "next") or ("switch", "next") =>
                State with
                {
                    Step = "theme"
                },

            ("theme", "choose")
                when topic >= 0 && topic < Current.Themes.Length =>
                State with
                {
                    Step = "question",
                    Topic = topic,
                    Alternate = false
                },

            ("question", "alternate") or
            ("shared", "alternate") =>
                State with
                {
                    Alternate = !State.Alternate
                },

            ("question", "next")
                when State.Player + 1 < Names.Length =>
                State with
                {
                    Step = "switch",
                    Player = State.Player + 1
                },

            ("question", "next") =>
                State with
                {
                    Step = "round",
                    Alternate = false
                },

            ("round", "next") =>
                State with
                {
                    Step = "shared"
                },

            // Registrer den gennemførte station.
            // Brugeren sendes ikke videre til et bestemt værk.
            ("shared", "next") =>
                State with
                {
                    Step = "explore",

                    Visited = Visited
                        .Append(Current.Id)
                        .Distinct()
                        .ToArray(),

                    Player = 0,
                    Topic = 0,
                    Alternate = false
                },

            // Brugeren vælger selv at scanne et nyt værk.
            ("explore", "scan") =>
                State with
                {
                    Step = "scan"
                },

            // Brugeren vælger selv at afslutte spillet.
            ("explore", "finish") =>
                State with
                {
                    Step = "finish"
                },

            ("finish", "restart") =>
                new Game(),

            _ => State
        };

        Save(updated);

        return RedirectToPage();
    }

    // Kontrollerer, om stationskoden er gyldig.
    private IActionResult HandleScan(string? qrCode)
    {
        var stationIndex = Array.FindIndex(
            Works,
            work => string.Equals(
                work.QrCode,
                qrCode?.Trim(),
                StringComparison.OrdinalIgnoreCase
            )
        );

        if (stationIndex == -1)
        {
            Error = "QR-koden tilhører ikke Tal Om Det.";

            return Page();
        }

        var selectedWork = Works[stationIndex];

        // Helikopteren skal gennemføres først.
        if (!FirstStationCompleted && selectedWork.Id != 1)
        {
            Error = "Start ved helikopteren, før I fortsætter til de øvrige værker.";

            return Page();
        }

        // Undgå at gennemføre samme station flere gange.
        if (Visited.Contains(selectedWork.Id))
        {
            Error = "I har allerede gennemført dialogen ved dette værk.";

            return Page();
        }

        var updated = State with
        {
            Step = "work",
            Station = stationIndex,
            Player = 0,
            Topic = 0,
            Alternate = false
        };

        Save(updated);

        return RedirectToPage();
    }

    // Gem spillets tilstand i Session.
    private void Save(Game game)
    {
        HttpContext.Session.SetString(
            "game",
            JsonSerializer.Serialize(game)
        );
    }

    // Hent spillets tilstand fra Session.
    private Game Read()
    {
        var json = HttpContext.Session.GetString("game");

        if (json is null)
        {
            return new Game();
        }

        return JsonSerializer.Deserialize<Game>(json)
               ?? new Game();
    }
}
