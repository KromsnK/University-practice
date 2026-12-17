using System.Text;

Console.OutputEncoding = Encoding.UTF8;

var manager = new CompetitionManager();
manager.SeedDemoData();

bool running = true;
while (running)
{
    Console.WriteLine("""

        === Sports Competition Management System ===
        1. View all competitions & details
        2. Create new competition
        3. Edit or delete competition
        4. Add / enroll participant in competition
        5. Record competition results
        6. Search & filter competitions
        0. Exit
        """);
    Console.Write("Select an option: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1":
            ViewCompetitions(manager);
            break;
        case "2":
            CreateCompetition(manager);
            break;
        case "3":
            EditOrDeleteCompetition(manager);
            break;
        case "4":
            ManageParticipants(manager);
            break;
        case "5":
            RecordResults(manager);
            break;
        case "6":
            SearchAndFilter(manager);
            break;
        case "0":
            running = false;
            break;
        default:
            Console.WriteLine("Invalid option.");
            break;
    }
}

// ==========================================
// CONSOLE UI LAYER (Replaceable with WPF)
// ==========================================

static void ViewCompetitions(CompetitionManager manager)
{
    var list = manager.Competitions;
    if (list.Count == 0)
    {
        Console.WriteLine("No competitions in the system.");
        return;
    }

    for (int i = 0; i < list.Count; i++)
    {
        var c = list[i];
        Console.WriteLine($"[{i + 1}] {c.Name} ({c.SportType}) | {c.Date:yyyy-MM-dd} | {c.Location} | Participants: {c.Participants.Count}");
    }

    Console.Write("\nEnter number to view details (or 0 to go back): ");
    if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= list.Count)
    {
        PrintCompetitionDetails(list[choice - 1]);
    }
}

static void PrintCompetitionDetails(Competition comp)
{
    Console.WriteLine($"\n--- {comp.Name} ---");
    Console.WriteLine($"Sport: {comp.SportType} | Metric: {comp.MetricType}");
    Console.WriteLine($"Date: {comp.Date:yyyy-MM-dd} | Location: {comp.Location}");

    Console.WriteLine("\nEnrolled Participants:");
    if (comp.Participants.Count == 0)
        Console.WriteLine("  (None)");
    else
        foreach (var p in comp.Participants)
            Console.WriteLine($"  - {p.FullName}, Age {p.Age} ({p.Country})");

    Console.WriteLine("\nStandings / Results:");
    var standings = comp.GetStandings();
    if (standings.Count == 0)
    {
        Console.WriteLine("  (No results recorded yet)");
    }
    else
    {
        for (int i = 0; i < standings.Count; i++)
        {
            var r = standings[i];
            Console.WriteLine($"  #{i + 1} {r.Participant.FullName} ({r.Participant.Country}) — {r.FormattedValue}");
        }
    }
}

static void CreateCompetition(CompetitionManager manager)
{
    Console.Write("Competition Name: ");
    string name = Console.ReadLine()?.Trim() ?? "";

    Console.Write("Sport Type (e.g., Swimming, Chess, Athletics): ");
    string sport = Console.ReadLine()?.Trim() ?? "";

    Console.Write("Date (yyyy-MM-dd): ");
    if (!DateOnly.TryParse(Console.ReadLine(), out var date))
    {
        Console.WriteLine("Invalid date format.");
        return;
    }

    Console.Write("Location: ");
    string location = Console.ReadLine()?.Trim() ?? "";

    Console.Write("Result Metric (1 = Points, 2 = Time, 3 = Distance): ");
    var metric = Console.ReadLine()?.Trim() switch
    {
        "1" => ResultMetricType.Points,
        "2" => ResultMetricType.Time,
        "3" => ResultMetricType.Distance,
        _ => ResultMetricType.Points
    };

    try
    {
        var comp = manager.CreateCompetition(name, sport, date, location, metric);
        Console.WriteLine($"Created '{comp.Name}'.");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

static void EditOrDeleteCompetition(CompetitionManager manager)
{
    var comp = SelectCompetition(manager);
    if (comp is null) return;

    Console.Write("1. Edit details | 2. Delete competition: ");
    switch (Console.ReadLine()?.Trim())
    {
        case "1":
            Console.Write($"New Name (leave blank to keep '{comp.Name}'): ");
            string? name = Console.ReadLine();

            Console.Write($"New Sport (leave blank to keep '{comp.SportType}'): ");
            string? sport = Console.ReadLine();

            Console.Write($"New Date yyyy-MM-dd (leave blank to keep '{comp.Date:yyyy-MM-dd}'): ");
            string? dateInput = Console.ReadLine();
            DateOnly? newDate = DateOnly.TryParse(dateInput, out var parsedDate) ? parsedDate : null;

            Console.Write($"New Location (leave blank to keep '{comp.Location}'): ");
            string? location = Console.ReadLine();

            manager.UpdateCompetition(comp.Id, name, sport, newDate, location);
            Console.WriteLine("Competition updated.");
            break;

        case "2":
            manager.DeleteCompetition(comp.Id);
            Console.WriteLine("Competition deleted.");
            break;

        default:
            Console.WriteLine("Cancelled.");
            break;
    }
}

static void ManageParticipants(CompetitionManager manager)
{
    var comp = SelectCompetition(manager);
    if (comp is null) return;

    Console.Write("1. Create new athlete & enroll | 2. Enroll existing athlete: ");
    string? mode = Console.ReadLine()?.Trim();

    Participant? participant = null;

    if (mode == "1")
    {
        Console.Write("Full Name: ");
        string name = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Age: ");
        if (!int.TryParse(Console.ReadLine(), out int age))
        {
            Console.WriteLine("Invalid age.");
            return;
        }

        Console.Write("Country: ");
        string country = Console.ReadLine()?.Trim() ?? "";

        try
        {
            participant = manager.RegisterParticipant(name, age, country);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return;
        }
    }
    else if (mode == "2")
    {
        if (manager.Participants.Count == 0)
        {
            Console.WriteLine("No existing participants.");
            return;
        }

        for (int i = 0; i < manager.Participants.Count; i++)
        {
            var p = manager.Participants[i];
            Console.WriteLine($"[{i + 1}] {p.FullName}, {p.Age} ({p.Country})");
        }

        Console.Write("Select athlete number: ");
        if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= manager.Participants.Count)
            participant = manager.Participants[idx - 1];
    }

    if (participant is null) return;

    bool added = manager.EnrollParticipant(comp.Id, participant.Id);
    Console.WriteLine(added
        ? $"{participant.FullName} enrolled in {comp.Name}."
        : "Participant is already enrolled in this competition.");
}

static void RecordResults(CompetitionManager manager)
{
    var comp = SelectCompetition(manager);
    if (comp is null) return;

    if (comp.Participants.Count == 0)
    {
        Console.WriteLine("No participants in this competition to score.");
        return;
    }

    Console.WriteLine($"Entering {comp.MetricType} results for '{comp.Name}':");
    foreach (var p in comp.Participants)
    {
        Console.Write($"  {p.FullName} ({comp.MetricType} value, or blank to skip): ");
        string? raw = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(raw)) continue;

        if (!double.TryParse(raw, out double val) || val < 0)
        {
            Console.WriteLine("  Invalid number, skipped.");
            continue;
        }

        CompetitionResult result = comp.MetricType switch
        {
            ResultMetricType.Points => new PointsResult(p, val),
            ResultMetricType.Time => new TimeResult(p, TimeSpan.FromSeconds(val)),
            ResultMetricType.Distance => new DistanceResult(p, val),
            _ => throw new InvalidOperationException()
        };

        comp.RecordResult(result);
    }

    Console.WriteLine("Results saved!");
    PrintCompetitionDetails(comp);
}

static void SearchAndFilter(CompetitionManager manager)
{
    Console.Write("Search by name (leave blank to ignore): ");
    string? nameQuery = Console.ReadLine();

    Console.Write("Filter by date yyyy-MM-dd (leave blank to ignore): ");
    string? dateRaw = Console.ReadLine();
    DateOnly? dateFilter = DateOnly.TryParse(dateRaw, out var d) ? d : null;

    Console.Write("Filter by sport type (leave blank to ignore): ");
    string? sportFilter = Console.ReadLine();

    Console.Write("Filter by participant country (leave blank to ignore): ");
    string? countryFilter = Console.ReadLine();

    var matches = manager.QueryCompetitions(nameQuery, dateFilter, sportFilter, countryFilter);

    Console.WriteLine($"\nFound {matches.Count} matching competition(s):");
    foreach (var c in matches)
    {
        Console.WriteLine($"  - {c.Name} | {c.SportType} | {c.Date:yyyy-MM-dd} | {c.Location}");
    }
}

static Competition? SelectCompetition(CompetitionManager manager)
{
    if (manager.Competitions.Count == 0)
    {
        Console.WriteLine("No competitions available.");
        return null;
    }

    for (int i = 0; i < manager.Competitions.Count; i++)
        Console.WriteLine($"[{i + 1}] {manager.Competitions[i].Name} ({manager.Competitions[i].Date:yyyy-MM-dd})");

    Console.Write("Select competition number: ");
    if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= manager.Competitions.Count)
        return manager.Competitions[idx - 1];

    Console.WriteLine("Invalid selection.");
    return null;
}

// ==========================================
// DOMAIN MODELS (OOP Core)
// ==========================================

public enum ResultMetricType
{
    Points,
    Time,
    Distance
}

public sealed class Participant
{
    public Guid Id { get; } = Guid.NewGuid();
    public string FullName { get; private set; }
    public int Age { get; private set; }
    public string Country { get; private set; }

    public Participant(string fullName, int age, string country)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Name cannot be empty.");
        if (age is < 5 or > 120)
            throw new ArgumentException("Age must be between 5 and 120.");
        if (string.IsNullOrWhiteSpace(country))
            throw new ArgumentException("Country cannot be empty.");

        FullName = fullName;
        Age = age;
        Country = country;
    }
}

public abstract class CompetitionResult(Participant participant) : IComparable<CompetitionResult>
{
    public Participant Participant { get; } = participant;
    public abstract string FormattedValue { get; }
    public abstract int CompareTo(CompetitionResult? other);
}

public sealed class PointsResult(Participant participant, double points) : CompetitionResult(participant)
{
    public double Points { get; } = points;
    public override string FormattedValue => $"{Points:F1} pts";

    // Higher points rank higher
    public override int CompareTo(CompetitionResult? other) =>
        other is PointsResult o ? o.Points.CompareTo(Points) : 0;
}

public sealed class TimeResult(Participant participant, TimeSpan duration) : CompetitionResult(participant)
{
    public TimeSpan Duration { get; } = duration;
    public override string FormattedValue => $"{Duration.TotalSeconds:F2} sec";

    // Lower time ranks higher
    public override int CompareTo(CompetitionResult? other) =>
        other is TimeResult o ? Duration.CompareTo(o.Duration) : 0;
}

public sealed class DistanceResult(Participant participant, double meters) : CompetitionResult(participant)
{
    public double Meters { get; } = meters;
    public override string FormattedValue => $"{Meters:F2} m";

    // Longer distance ranks higher
    public override int CompareTo(CompetitionResult? other) =>
        other is DistanceResult o ? o.Meters.CompareTo(Meters) : 0;
}

public sealed class Competition
{
    private readonly List<Participant> _participants = [];
    private readonly Dictionary<Guid, CompetitionResult> _results = [];

    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; private set; }
    public string SportType { get; private set; }
    public DateOnly Date { get; private set; }
    public string Location { get; private set; }
    public ResultMetricType MetricType { get; }

    public IReadOnlyList<Participant> Participants => _participants;

    public Competition(string name, string sportType, DateOnly date, string location, ResultMetricType metricType)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.");
        if (string.IsNullOrWhiteSpace(sportType)) throw new ArgumentException("Sport type is required.");
        if (string.IsNullOrWhiteSpace(location)) throw new ArgumentException("Location is required.");

        Name = name;
        SportType = sportType;
        Date = date;
        Location = location;
        MetricType = metricType;
    }

    public void UpdateDetails(string? name, string? sportType, DateOnly? date, string? location)
    {
        if (!string.IsNullOrWhiteSpace(name)) Name = name.Trim();
        if (!string.IsNullOrWhiteSpace(sportType)) SportType = sportType.Trim();
        if (date.HasValue) Date = date.Value;
        if (!string.IsNullOrWhiteSpace(location)) Location = location.Trim();
    }

    public bool AddParticipant(Participant participant)
    {
        if (_participants.Any(p => p.Id == participant.Id))
            return false;

        _participants.Add(participant);
        return true;
    }

    public void RecordResult(CompetitionResult result)
    {
        if (!_participants.Any(p => p.Id == result.Participant.Id))
            throw new InvalidOperationException("Participant is not enrolled in this competition.");

        _results[result.Participant.Id] = result;
    }

    public IReadOnlyList<CompetitionResult> GetStandings()
    {
        var list = _results.Values.ToList();
        list.Sort(); // Uses polymorphic CompareTo!
        return list;
    }
}

// ==========================================
// APPLICATION SERVICE LAYER
// ==========================================

public sealed class CompetitionManager
{
    private readonly List<Competition> _competitions = [];
    private readonly List<Participant> _participants = [];

    public IReadOnlyList<Competition> Competitions => _competitions;
    public IReadOnlyList<Participant> Participants => _participants;

    public Competition CreateCompetition(string name, string sportType, DateOnly date, string location, ResultMetricType metricType)
    {
        var comp = new Competition(name, sportType, date, location, metricType);
        _competitions.Add(comp);
        return comp;
    }

    public bool UpdateCompetition(Guid id, string? name, string? sportType, DateOnly? date, string? location)
    {
        var comp = _competitions.FirstOrDefault(c => c.Id == id);
        if (comp is null) return false;

        comp.UpdateDetails(name, sportType, date, location);
        return true;
    }

    public bool DeleteCompetition(Guid id)
    {
        var comp = _competitions.FirstOrDefault(c => c.Id == id);
        return comp is not null && _competitions.Remove(comp);
    }

    public Participant RegisterParticipant(string fullName, int age, string country)
    {
        var participant = new Participant(fullName, age, country);
        _participants.Add(participant);
        return participant;
    }

    public bool EnrollParticipant(Guid competitionId, Guid participantId)
    {
        var comp = _competitions.FirstOrDefault(c => c.Id == competitionId);
        var participant = _participants.FirstOrDefault(p => p.Id == participantId);

        if (comp is null || participant is null) return false;
        return comp.AddParticipant(participant);
    }

    public IReadOnlyList<Competition> QueryCompetitions(
        string? nameQuery = null,
        DateOnly? date = null,
        string? sportType = null,
        string? country = null)
    {
        IEnumerable<Competition> query = _competitions;

        if (!string.IsNullOrWhiteSpace(nameQuery))
            query = query.Where(c => c.Name.Contains(nameQuery.Trim(), StringComparison.OrdinalIgnoreCase));

        if (date.HasValue)
            query = query.Where(c => c.Date == date.Value);

        if (!string.IsNullOrWhiteSpace(sportType))
            query = query.Where(c => c.SportType.Equals(sportType.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(country))
            query = query.Where(c => c.Participants.Any(p => p.Country.Equals(country.Trim(), StringComparison.OrdinalIgnoreCase)));

        return query.ToList();
    }

    public void SeedDemoData()
    {
        var p1 = RegisterParticipant("Olena Kovalenko", 22, "Ukraine");
        var p2 = RegisterParticipant("Liam O'Connor", 25, "Ireland");
        var p3 = RegisterParticipant("Taras Bondarenko", 24, "Ukraine");

        var sprint = CreateCompetition("Carpathian Open 100m", "Athletics", new DateOnly(2026, 5, 14), "Lviv", ResultMetricType.Time);
        sprint.AddParticipant(p1);
        sprint.AddParticipant(p2);
        sprint.AddParticipant(p3);
        sprint.RecordResult(new TimeResult(p1, TimeSpan.FromSeconds(11.42)));
        sprint.RecordResult(new TimeResult(p2, TimeSpan.FromSeconds(10.98)));
        sprint.RecordResult(new TimeResult(p3, TimeSpan.FromSeconds(11.15)));

        // Same athletes participating in a second competition with a different metric
        var chess = CreateCompetition("Autumn Rapid Cup", "Chess", new DateOnly(2026, 10, 3), "Kyiv", ResultMetricType.Points);
        chess.AddParticipant(p1);
        chess.AddParticipant(p3);
        chess.RecordResult(new PointsResult(p1, 7.5));
        chess.RecordResult(new PointsResult(p3, 6.0));
    }
}