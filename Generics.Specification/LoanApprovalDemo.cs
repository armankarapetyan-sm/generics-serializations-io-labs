namespace Generics.Specification;

internal static class LoanApprovalDemo
{
    public static void Run()
    {
        PrintSection("Loan approval rules");

        var applications = new List<LoanApplication>
        {
            new("A-01", 4200m, 720, 4, false, false),
            new("A-02", 2800m, 680, 1, true, false),
            new("A-03", 3100m, 590, 5, false, false),
            new("A-04", 1900m, 710, 3, false, true),
            new("A-05", 3500m, 640, 6, false, true),
            new("A-06", 3400m, 670, 1, false, false)
        };

        ISpecification<LoanApplication> goodCredit = new MinCreditScoreSpecification(650);
        ISpecification<LoanApplication> stableIncome = new MinIncomeSpecification(3000m);
        ISpecification<LoanApplication> stableEmployment = new MinEmploymentYearsSpecification(2);
        ISpecification<LoanApplication> hasCollateral = new HasCollateralSpecification();
        ISpecification<LoanApplication> noRecentBankruptcy = new NoRecentBankruptcySpecification();

        ISpecification<LoanApplication> baseEligible = Specification.AllOf(
            goodCredit,
            stableIncome,
            noRecentBankruptcy);

        ISpecification<LoanApplication> autoApprove = baseEligible.And(stableEmployment.Or(hasCollateral));
        ISpecification<LoanApplication> manualReview = baseEligible.And(autoApprove.Not());

        foreach (LoanApplication app in applications)
        {
            string decision = autoApprove.IsSatisfiedBy(app)
                ? "APPROVED"
                : manualReview.IsSatisfiedBy(app)
                    ? "MANUAL REVIEW"
                    : "REJECTED";

            Console.WriteLine($"  {app.Id}: score={app.CreditScore}, income={app.MonthlyIncome} -> {decision}");
        }
    }

    private static void PrintSection(string text)
    {
        Console.WriteLine();
        Console.WriteLine($"-- {text}");
    }
}

internal sealed class LoanApplication
{
    public LoanApplication(
        string id,
        decimal monthlyIncome,
        int creditScore,
        int employmentYears,
        bool hasRecentBankruptcy,
        bool hasCollateral)
    {
        Id = id;
        MonthlyIncome = monthlyIncome;
        CreditScore = creditScore;
        EmploymentYears = employmentYears;
        HasRecentBankruptcy = hasRecentBankruptcy;
        HasCollateral = hasCollateral;
    }

    public string Id { get; }
    public decimal MonthlyIncome { get; }
    public int CreditScore { get; }
    public int EmploymentYears { get; }
    public bool HasRecentBankruptcy { get; }
    public bool HasCollateral { get; }
}

internal sealed class MinCreditScoreSpecification : ISpecification<LoanApplication>
{
    private readonly int _minScore;

    public MinCreditScoreSpecification(int minScore) => _minScore = minScore;

    public bool IsSatisfiedBy(LoanApplication candidate) => candidate.CreditScore >= _minScore;
}

internal sealed class MinIncomeSpecification : ISpecification<LoanApplication>
{
    private readonly decimal _minIncome;

    public MinIncomeSpecification(decimal minIncome) => _minIncome = minIncome;

    public bool IsSatisfiedBy(LoanApplication candidate) => candidate.MonthlyIncome >= _minIncome;
}

internal sealed class MinEmploymentYearsSpecification : ISpecification<LoanApplication>
{
    private readonly int _minYears;

    public MinEmploymentYearsSpecification(int minYears) => _minYears = minYears;

    public bool IsSatisfiedBy(LoanApplication candidate) => candidate.EmploymentYears >= _minYears;
}

internal sealed class HasCollateralSpecification : ISpecification<LoanApplication>
{
    public bool IsSatisfiedBy(LoanApplication candidate) => candidate.HasCollateral;
}

internal sealed class NoRecentBankruptcySpecification : ISpecification<LoanApplication>
{
    public bool IsSatisfiedBy(LoanApplication candidate) => !candidate.HasRecentBankruptcy;
}
