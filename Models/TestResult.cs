namespace TestRunner.Models
{
    public class TestResult
    {
        public string TestName { get; init; } = "";
        public bool Passed { get; init; }
        public string? ErrorMessage { get; init; }
    }
}
