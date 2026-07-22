# TestRunner

A lightweight C# toolkit for running structured test suites and producing clean test reports.

Supports:
- Test cases
- Test suites
- Pass/fail reporting
- Error handling
- Custom assertions
- Clean formatted output

## Example

```csharp
var results = TestRunnerEngine.Run(suite);
Console.WriteLine(TestReportFormatter.Format(suite.Name, results));
