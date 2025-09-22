using System.Text.RegularExpressions;

namespace ReadyPerfectly.Versioning;

public sealed class SemanticVersion : IComparable<SemanticVersion>
{
    public int Major { get; }
    public int Minor { get; }
    public int Patch { get; }
    public string? PreRelease { get; }
    public string? BuildMetadata { get; }

    private static readonly Regex SemVerRegex = new(
        @"^(?<major>\d+)\.(?<minor>\d+)\.(?<patch>\d+)" +
        @"(?:-(?<prerelease>[0-9A-Za-z\-\.]+))?" +
        @"(?:\+(?<build>[0-9A-Za-z\-\.]+))?$",
        RegexOptions.Compiled);

    public SemanticVersion(int major, int minor, int patch, string? preRelease = null, string? buildMetadata = null)
    {
        Major = major;
        Minor = minor;
        Patch = patch;
        PreRelease = preRelease;
        BuildMetadata = buildMetadata;
    }

    public static SemanticVersion Parse(string input)
    {
        var match = SemVerRegex.Match(input);
        if (!match.Success)
            throw new FormatException($"Invalid semantic version: '{input}'");

        return new SemanticVersion(
            int.Parse(match.Groups["major"].Value),
            int.Parse(match.Groups["minor"].Value),
            int.Parse(match.Groups["patch"].Value),
            match.Groups["prerelease"].Success ? match.Groups["prerelease"].Value : null,
            match.Groups["build"].Success ? match.Groups["build"].Value : null
        );
    }

    public int CompareTo(SemanticVersion? other)
    {
        if (other is null) return 1;

        int result = Major.CompareTo(other.Major);
        if (result != 0) return result;

        result = Minor.CompareTo(other.Minor);
        if (result != 0) return result;

        result = Patch.CompareTo(other.Patch);
        if (result != 0) return result;

        return ComparePreRelease(PreRelease, other.PreRelease);
    }

    private static int ComparePreRelease(string? a, string? b)
    {
        if (a == null && b == null) return 0;
        if (a == null) return 1; // release > prerelease
        if (b == null) return -1;

        var aParts = a.Split('.');
        var bParts = b.Split('.');
        int len = Math.Min(aParts.Length, bParts.Length);

        for (int i = 0; i < len; i++)
        {
            var aPart = aParts[i];
            var bPart = bParts[i];

            bool aIsNumeric = int.TryParse(aPart, out int aNum);
            bool bIsNumeric = int.TryParse(bPart, out int bNum);

            if (aIsNumeric && bIsNumeric)
            {
                int cmp = aNum.CompareTo(bNum);
                if (cmp != 0) return cmp;
            }
            else if (aIsNumeric)
                return -1;
            else if (bIsNumeric)
                return 1;
            else
            {
                int cmp = string.Compare(aPart, bPart, StringComparison.Ordinal);
                if (cmp != 0) return cmp;
            }
        }

        return aParts.Length.CompareTo(bParts.Length);
    }

    public override string ToString()
    {
        var version = $"{Major}.{Minor}.{Patch}";
        if (!string.IsNullOrEmpty(PreRelease)) version += $"-{PreRelease}";
        if (!string.IsNullOrEmpty(BuildMetadata)) version += $"+{BuildMetadata}";
        return version;
    }
}
