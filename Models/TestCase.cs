namespace TestRunner.Models
{
    public class TestCase
    {
        public string Name { get; init; } = "";
        public Func<bool> Execute { get; init; } = () => false;
    }
}
