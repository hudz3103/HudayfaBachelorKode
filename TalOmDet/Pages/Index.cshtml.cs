
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TalOmDet.Models;
using TalOmDet.Data;
using TalOmDet.Services;

public class IndexModel : PageModel
{
    private const string SessionKey = "game-v2";

    public static Artwork[] Works => ArtworkData.Works;

    public GameState State { get; private set; } = new();

    public Artwork Current => Works[State.Station];

    public string[] Names => State.Names ?? [];

    public int[] Visited => State.Visited ?? [];

    public string[] UsedQuestions => State.UsedQuestions ?? [];

    public bool FirstStationCompleted => Visited.Contains(1);

    public string Active =>
        Names.ElementAtOrDefault(State.Player) ?? "";

    public string? Error { get; private set; }

    public string[] CurrentQuestionPool =>
        State.Step == "shared"
            ? Current.SharedQuestions
            : Current.Themes[State.Topic].Questions;

    public bool CanDrawAnother =>
        QuestionService.HasAvailableQuestions(
            CurrentQuestionPool,
            UsedQuestions
        );

    public bool ThemeAvailable(int topic)
    {
        return QuestionService.HasAvailableQuestions(
            Current.Themes[topic].Questions,
            UsedQuestions
        );
    }

    public void OnGet()
    {
        State = Read();
    }

    public IActionResult OnPost(
        string move,
        int count = 2,
        string[]? players = null,
        int topic = -1,
        string? qrCode = null)
    {
        State = Read();

        // ========================================
        // VALIDER SPILLEROPSÆTNING
        // ========================================

        if (State.Step == "setup" && move == "start")
        {
            if (count < 2 ||
                count > 4 ||
                players is null ||
                players.Length != count ||
                players.Any(name =>
                    string.IsNullOrWhiteSpace(name) ||
                    name.Length > 30))
            {
                Error = "Indtast et navn eller kaldenavn for alle spillere.";

                State = State with
                {
                    Names = players
                };

                return Page();
            }
        }

        // ========================================
        // QR-SCANNING
        // ========================================

        if (State.Step == "scan" && move == "scan")
        {
            return HandleScan(qrCode);
        }

        // ========================================
        // SPILLETS TILSTANDE
        // ========================================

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
                    Names = players
                },

            ("setup", "start") =>
                new GameState(
                    Step: "guide",
                    Names: players!
                        .Select(name => name.Trim())
                        .ToArray()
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

            ("work", "next") or
            ("switch", "next") =>
                State with
                {
                    Step = "theme",
                    CurrentQuestion = null
                },

            // Spilleren vælger et tema.
            ("theme", "choose")
                when topic >= 0 &&
                     topic < Current.Themes.Length &&
                     ThemeAvailable(topic) =>
                QuestionService.Draw(
                    State with
                    {
                        Step = "question",
                        Topic = topic
                    },
                    Current.Themes[topic].Questions
                ),

            // Spilleren vælger at springe sin tur over.
            ("theme", "choose") when topic == -1 =>
                AdvancePlayer(),

            // Vis et andet spørgsmål, hvis der er flere.
            ("question", "alternate") or
            ("shared", "alternate")
                when CanDrawAnother =>
                QuestionService.Draw(
                    State,
                    CurrentQuestionPool
                ),

            // Gå videre til den næste spiller.
            ("question", "next") =>
                AdvancePlayer(),

            // Værket stiller et fælles spørgsmål.
            ("round", "next") =>
                QuestionService.Draw(
                    State with
                    {
                        Step = "shared"
                    },
                    Current.SharedQuestions
                ),

            // Registrer en afsluttet dialog.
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
                    CurrentQuestion = null
                },

            // Brugeren udforsker museet frit.
            ("explore", "scan") =>
                State with
                {
                    Step = "scan"
                },

            ("explore", "finish") =>
                State with
                {
                    Step = "finish"
                },

            // Nulstil hele spilsessionen.
            ("finish", "restart") =>
                new GameState(),

            _ => State
        };

        Save(updated);

        return RedirectToPage();
    }

    // ========================================
    // SPILLERSKIFT
    // ========================================

    private GameState AdvancePlayer()
    {
        if (State.Player + 1 < Names.Length)
        {
            return State with
            {
                Step = "switch",
                Player = State.Player + 1,
                CurrentQuestion = null
            };
        }

        return State with
        {
            Step = "round",
            CurrentQuestion = null
        };
    }

    // ========================================
    // VALIDER QR-KODE
    // ========================================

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

        if (!FirstStationCompleted && selectedWork.Id != 1)
        {
            Error = "Start ved helikopteren, før I fortsætter til de øvrige værker.";

            return Page();
        }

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
            CurrentQuestion = null
        };

        Save(updated);

        return RedirectToPage();
    }

    // ========================================
    // SESSION
    // ========================================

    private void Save(GameState game)
    {
        HttpContext.Session.SetString(
            SessionKey,
            JsonSerializer.Serialize(game)
        );
    }

    private GameState Read()
    {
        var json = HttpContext.Session.GetString(
            SessionKey
        );

        if (json is null)
        {
            return new GameState();
        }

        return JsonSerializer.Deserialize<GameState>(json)
               ?? new GameState();
    }
}
