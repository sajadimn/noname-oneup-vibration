using System.Text.RegularExpressions;

public static class VibrationManifest
{
    public const string Permission = "android.permission.VIBRATE";

    private static readonly Regex ManifestTag = new Regex(@"<manifest\b[^>]*>");

    public static string AddPermission(string manifest)
    {
        if (string.IsNullOrEmpty(manifest) || manifest.Contains(Permission))
            return manifest;

        Match match = ManifestTag.Match(manifest);
        if (!match.Success)
            return manifest;

        int index = match.Index + match.Length;
        return manifest.Insert(index, $"\n  <uses-permission android:name=\"{Permission}\" />");
    }
}
