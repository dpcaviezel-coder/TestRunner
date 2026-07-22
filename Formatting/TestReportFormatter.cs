using TestRunner.Models;

namespace TestRunner.Formatting
{
    public static class TestReportFormatter
    {
        public static string Format(string suiteName, List<TestResult> results)
        {
            var lines = new List<string>();

            lines.Add($"=== TEST SUITE: {suiteName} ===");

            foreach (var result in results)
            {
                if (result.Passed)
                {
                    lines.Add($"✔ {result.TestName}");
                }
                else
                {
                    lines.Add($"✘ {result.TestName} — {result.ErrorMessage}");
                }
            }

            int passed = results.Count(r => r.Passed);
            int failed = results.Count(r => !r.Passed);

            lines.Add("");
            lines.Add($"Passed: {passed}");
            lines.Add($"Failed: {failed}");

            return string.Join("\n", lines);
        }
    }
}
