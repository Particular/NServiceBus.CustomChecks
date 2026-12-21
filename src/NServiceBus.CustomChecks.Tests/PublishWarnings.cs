#nullable enable

namespace NServiceBus.CustomChecks.Tests;

using System;
using System.Linq;
using System.Text.RegularExpressions;

static partial class PublishWarnings
{
    public static string[] FindWarnings(string output) => Find(output, WarningCode());

    public static string[] FindCoreWarnings(string output, params string[] warningCodes) =>
        [.. Find(output, CoreWarning()).Where(line => HasWarningCode(line, warningCodes))];

    public static string[] FindComponentWarnings(string output) => Find(output, ComponentWarning());

    // Matches by directory name because CI builds map source paths to /_/src/...
    public static string[] FindConsumerWarnings(string output, string projectDirectoryName, params string[] warningCodes)
    {
        var directorySegment = "/" + projectDirectoryName + "/";
        return [.. Lines(output).Where(line =>
        {
            var file = WarningFilePath().Match(line);
            return file.Success && HasWarningCode(line, warningCodes)
                && file.Groups["path"].Value.Replace('\\', '/').Contains(directorySegment, StringComparison.OrdinalIgnoreCase);
        }).Distinct()];
    }

    static bool HasWarningCode(string line, string[] warningCodes)
    {
        var warning = WarningCode().Match(line);
        return warning.Success && warningCodes.Contains(warning.Groups["code"].Value, StringComparer.OrdinalIgnoreCase);
    }

    static string[] Find(string output, Regex warning) => [.. Lines(output).Where(line => warning.IsMatch(line)).Distinct()];

    static string[] Lines(string output) => output.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);

    [GeneratedRegex(@"warning (?<code>IL\d{4}):", RegexOptions.IgnoreCase)]
    private static partial Regex WarningCode();

    [GeneratedRegex(@"^\s*(?<path>.+?)\(\d+(,\d+)*\): ")]
    private static partial Regex WarningFilePath();

    // ILLink can report a Core member without a source location or attribute it to a source package.
    [GeneratedRegex("""
        (?:
            (?:\bNServiceBus\.Core(?:[/\\]|\.dll\b)|fastexpressioncompiler\.internal\.src|particular\.licensing\.sources)
            .*? warning\s IL[23]\d{3}:
          | ^\s* (?:NServiceBus\.(?!CustomChecks)|FastExpressionCompiler\.|Particular\.Licensing\.) .*? :\s*
            (?:(?:Trim|AOT)\s analysis\s)? warning\s IL[23]\d{3}:
          | warning\s IL[23]\d{3}: \s* (?:(?:Method|Field|Type)\s+'?)?
            (?:NServiceBus\.(?!CustomChecks)|FastExpressionCompiler\.|Particular\.Licensing\.|Assembly\s 'NServiceBus\.Core')
        )
        """, RegexOptions.IgnoreCase | RegexOptions.IgnorePatternWhitespace)]
    private static partial Regex CoreWarning();

    // ILLink can report a component member without a source location.
    [GeneratedRegex("""
        (?:
            \bNServiceBus\.CustomChecks(?:[/\\]|\.dll\b)
            .*? warning\s IL\d{4}:
          | ^\s* (?:NServiceBus\.CustomChecks|ServiceControl\.Plugin\.CustomChecks\.) .*? :\s*
            (?:(?:Trim|AOT)\s analysis\s)? warning\s IL\d{4}:
          | warning\s IL\d{4}: \s* (?:(?:Method|Field|Type)\s+'?)?
            (?:NServiceBus\.CustomChecks|ServiceControl\.Plugin\.CustomChecks\.|Assembly\s 'NServiceBus\.CustomChecks')
        )
        """, RegexOptions.IgnoreCase | RegexOptions.IgnorePatternWhitespace)]
    private static partial Regex ComponentWarning();
}
