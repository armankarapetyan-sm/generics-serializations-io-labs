namespace Generics.Specification;

internal static class JobCandidateDemo
{
    public static void Run()
    {
        PrintSection("Job candidate screening");

        var candidates = new List<Candidate>
        {
            new("C-01", 6, ["C#", ".NET", "SQL"], "Remote", 4500m),
            new("C-02", 2, ["Java", "Spring"], "Yerevan", 3200m),
            new("C-03", 4, ["C#", "Azure"], "Remote", 5100m),
            new("C-04", 8, ["C#", ".NET", "Docker"], "Yerevan", 3800m),
            new("C-05", 3, ["Python", "ML"], "Remote", 4200m)
        };

        ISpecification<Candidate> seniorEnough = new PropertyInRangeSpecification<Candidate, int>(
            c => c.YearsExperience, 3, 20);

        ISpecification<Candidate> salaryInBudget = new PropertyInRangeSpecification<Candidate, decimal>(
            c => c.SalaryExpectation, 3000m, 5000m);

        ISpecification<Candidate> remoteFriendly = new RemoteOrLocalSpecification("Remote");

        ISpecification<string> dotnetSkill = new PropertyContainsSpecification<string>(
            s => s, ".NET");

        ISpecification<string> csharpSkill = new PropertyContainsSpecification<string>(
            s => s, "C#");

        ISpecification<Candidate> hasDotnetStack = new HasAnySpecification<Candidate, string>(
            c => c.Skills,
            Specification.AnyOf(dotnetSkill, csharpSkill));

        ISpecification<Candidate> shortlist = Specification.AllOf(
            seniorEnough,
            salaryInBudget,
            hasDotnetStack);

        ISpecification<Candidate> backupPool = hasDotnetStack
            .And(remoteFriendly)
            .And(shortlist.Not());

        Console.WriteLine("Shortlist:");
        foreach (Candidate c in candidates.Where(shortlist))
        {
            Console.WriteLine(
                $"  - {c.Id}: {c.YearsExperience}y, skills=[{string.Join(", ", c.Skills)}], ask={c.SalaryExpectation}");
        }

        Console.WriteLine("Backup pool:");
        foreach (Candidate c in candidates.Where(backupPool))
        {
            Console.WriteLine($"  - {c.Id}: {c.Location}, skills=[{string.Join(", ", c.Skills)}]");
        }
    }

    private static void PrintSection(string text)
    {
        Console.WriteLine();
        Console.WriteLine($"-- {text}");
    }
}

internal sealed class Candidate
{
    public Candidate(string id, int yearsExperience, IReadOnlyList<string> skills, string location,
        decimal salaryExpectation)
    {
        Id = id;
        YearsExperience = yearsExperience;
        Skills = skills;
        Location = location;
        SalaryExpectation = salaryExpectation;
    }

    public string Id { get; }
    public int YearsExperience { get; }
    public IReadOnlyList<string> Skills { get; }
    public string Location { get; }
    public decimal SalaryExpectation { get; }
}

internal sealed class RemoteOrLocalSpecification : ISpecification<Candidate>
{
    private readonly string _preferredLocation;

    public RemoteOrLocalSpecification(string preferredLocation) => _preferredLocation = preferredLocation;

    public bool IsSatisfiedBy(Candidate candidate)
        => string.Equals(candidate.Location, _preferredLocation, StringComparison.OrdinalIgnoreCase);
}