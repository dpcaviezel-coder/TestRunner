namespace TestRunner.Models
{
    public class TestSuite
    {
        public string Name { get; init; } = "";
        public List<TestCase> Tests { get; } = new();
    }
}
