using System.IO;
using UnityEditor.Android;

public class VibrationAndroidPostProcessor : IPostGenerateGradleAndroidProject
{
    public int callbackOrder => 0;

    public void OnPostGenerateGradleAndroidProject(string path)
    {
        string manifestPath = Path.Combine(path, "src", "main", "AndroidManifest.xml");
        if (!File.Exists(manifestPath))
            return;

        string manifest = File.ReadAllText(manifestPath);
        string updated = VibrationManifest.AddPermission(manifest);
        if (updated != manifest)
            File.WriteAllText(manifestPath, updated);
    }
}
