using TestRunner.Models;

namespace TestRunner.Core
{
    public static class TestRunnerEngine
    {
        public static List<TestResult> Run(TestSuite suite)
        {
            var results = new List<TestResult>();

            foreach (var test in suite.Tests)
            {
                try
                {
                    bool passed = test.Execute();

                    results.Add(new TestResult
                    {
                        TestName = test.Name,
                        Passed = passed,
                        ErrorMessage = passed ? null : "Assertion failed"
                    });
                }
                catch (Exception ex)
                {
                    results.Add(new TestResult
                    {
                        TestName = test.Name,
                        Passed = false,
                        ErrorMessage = ex.Message
                    });
                }
            }

            return results;
        }
    }
}
