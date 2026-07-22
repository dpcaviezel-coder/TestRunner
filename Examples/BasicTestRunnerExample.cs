using TestRunner.Models;
using TestRunner.Core;
using TestRunner.Formatting;

namespace TestRunner.Examples
{
    public static class BasicTestRunnerExample
    {
        public static void Run()
        {
            var suite = new TestSuite
            {
                Name = "Sample Payload Tests"
            };

            int level = 42;
            bool isPremium = true;

            suite.Tests.Add(new TestCase
            {
                Name = "Level must be >= 1",
                Execute = () => level >= 1
            });

            suite.Tests.Add(new TestCase
            {
                Name = "Premium users must have level >= 10",
                Execute = () => !isPremium || level >= 10
            });

            suite.Tests.Add(new TestCase
            {
                Name = "Level must not exceed 100",
                Execute = () => level <= 100
            });

            var results = TestRunnerEngine.Run(suite);

            Console.WriteLine(TestReportFormatter.Format(suite.Name, results));
        }
    }
}
