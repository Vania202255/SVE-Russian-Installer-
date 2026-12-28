using System.Reflection;
using System.Security;
using System.Text.Json;
using StardewModdingAPI;

namespace SVERussianInstaller;

internal sealed class ModEntry : Mod
{
    private const string ExpectedVersion = "1.15.11";
    private sealed record Target(string Folder, string UniqueId, string ResourceName, bool CreateIfMissing = false);
    private sealed record Prepared(string Folder, string Path, string TempPath, bool Changed, string ParentDirectory, bool CreatedDirectory);

    public override void Entry(IModHelper helper)
    {
        Monitor.Log("SVE Russian Translation Installer started. Existing save files are not accessed or changed.", LogLevel.Info);
        try { Install(); }
        catch (Exception ex)
        {
            Monitor.Log($"INSTALLATION STOPPED: {ex.Message}", LogLevel.Error);
            Monitor.Log("No save files or other SVE/Grandpa's Farm files are intentionally modified.", LogLevel.Warn);
        }
    }

    private void Install()
    {
        string? modsRoot = Directory.GetParent(Helper.DirectoryPath)?.FullName;
        if (string.IsNullOrWhiteSpace(modsRoot) || !Directory.Exists(modsRoot))
            throw new InvalidOperationException("Could not resolve the active Mods directory.");

        string root = Path.GetFullPath(modsRoot);
        Target[] targets =
        {
            new("[CP] Stardew Valley Expanded", "FlashShifter.StardewValleyExpandedCP", "SVERussianInstaller.Resources.cp.ru.json"),
            new("Stardew Valley Expanded Code", "FlashShifter.SVECode", "SVERussianInstaller.Resources.code.ru.json"),
            new("[CP] Grandpa's Farm", "FlashShifter.GrandpasFarm", "SVERussianInstaller.Resources.grandpasfarm.ru.json", CreateIfMissing: true)
        };

        // SMAPI accepts JSON manifests with comments and trailing commas.
        var manifestOptions = new JsonDocumentOptions
        {
            AllowTrailingCommas = true,
            CommentHandling = JsonCommentHandling.Skip
        };

        var validated = new List<(Target Target, string File, byte[] Content)>();
        foreach (Target target in targets)
        {
            string folder = SafeCombine(root, target.Folder);
            if (!Directory.Exists(folder))
                throw new DirectoryNotFoundException($"Required mod folder is missing: {target.Folder}.");

            string manifestPath = SafeCombine(folder, "manifest.json");
            if (!File.Exists(manifestPath))
                throw new FileNotFoundException($"Missing manifest for {target.Folder}.", manifestPath);

            using JsonDocument manifest = JsonDocument.Parse(File.ReadAllBytes(manifestPath), manifestOptions);
            string id = GetString(manifest.RootElement, "UniqueID");
            string version = GetString(manifest.RootElement, "Version");
            if (!string.Equals(id, target.UniqueId, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"Unexpected UniqueID in {target.Folder}: {id}.");
            if (version != ExpectedVersion)
                throw new InvalidDataException($"{target.Folder} is version {version}; expected {ExpectedVersion}.");

            string i18nDirectory = SafeCombine(folder, "i18n");
            string destination = SafeCombine(i18nDirectory, "ru.json");
            if (!target.CreateIfMissing && !File.Exists(destination))
                throw new FileNotFoundException($"Existing ru.json is missing in {target.Folder}; no files were changed.", destination);

            byte[] bytes = ReadResource(target.ResourceName);
            using JsonDocument json = JsonDocument.Parse(bytes);
            if (json.RootElement.ValueKind != JsonValueKind.Object || bytes.Length == 0 || bytes.Length > 8 * 1024 * 1024)
                throw new InvalidDataException($"Embedded translation is invalid for {target.Folder}.");

            int translationKeyCount = json.RootElement.EnumerateObject().Count();
            if (target.Folder == "[CP] Grandpa's Farm" && translationKeyCount != 91)
                throw new InvalidDataException($"Grandpa's Farm translation must contain all 91 localization keys; found {translationKeyCount}.");

            validated.Add((target, destination, bytes));
            string status = File.Exists(destination) ? "existing ru.json" : "new ru.json will be created";
            Monitor.Log($"Validated {id} {version}; {translationKeyCount} Russian keys; {status}.", LogLevel.Info);
        }

        var staged = new List<Prepared>();
        try
        {
            // Prepare all three files before replacing any of them.
            foreach (var item in validated)
            {
                string parent = Path.GetDirectoryName(item.File)!;
                bool createdDirectory = !Directory.Exists(parent);
                if (createdDirectory)
                    Directory.CreateDirectory(parent);

                bool exists = File.Exists(item.File);
                bool changed = !exists || !File.ReadAllBytes(item.File).AsSpan().SequenceEqual(item.Content);
                string temp = Path.Combine(parent, $".sve-ru-{Guid.NewGuid():N}.tmp");
                var prepared = new Prepared(item.Target.Folder, item.File, temp, changed, parent, createdDirectory);
                staged.Add(prepared);
                if (changed)
                {
                    using var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, FileOptions.WriteThrough);
                    stream.Write(item.Content, 0, item.Content.Length);
                    stream.Flush(true);
                }
            }

            foreach (Prepared item in staged)
            {
                if (!item.Changed)
                {
                    Monitor.Log($"{item.Folder}: already up to date.", LogLevel.Info);
                    continue;
                }
                File.Move(item.TempPath, item.Path, true);
                Monitor.Log($"Updated only {item.Folder}/i18n/ru.json.", LogLevel.Info);
            }

            Monitor.Log("SUCCESS: both SVE components and Grandpa's Farm Russian localization files are current. Restart the game and load your existing farm; the save was not modified.", LogLevel.Info);
        }
        finally
        {
            foreach (Prepared item in staged)
            {
                try { if (File.Exists(item.TempPath)) File.Delete(item.TempPath); }
                catch (Exception ex) { Monitor.Log($"Temporary file cleanup warning: {ex.Message}", LogLevel.Warn); }
                try
                {
                    if (item.CreatedDirectory && Directory.Exists(item.ParentDirectory) &&
                        !Directory.EnumerateFileSystemEntries(item.ParentDirectory).Any())
                        Directory.Delete(item.ParentDirectory);
                }
                catch (Exception ex) { Monitor.Log($"Empty staging directory cleanup warning: {ex.Message}", LogLevel.Warn); }
            }
        }
    }

    private static string SafeCombine(string root, string relative)
    {
        string full = Path.GetFullPath(Path.Combine(root, relative));
        string prefix = root.EndsWith(Path.DirectorySeparatorChar) ? root : root + Path.DirectorySeparatorChar;
        if (!full.StartsWith(prefix, OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
            throw new SecurityException("A destination path escaped the Mods directory.");
        return full;
    }

    private static string GetString(JsonElement element, string name)
    {
        if (!element.TryGetProperty(name, out JsonElement value) || value.ValueKind != JsonValueKind.String)
            throw new InvalidDataException($"Manifest is missing '{name}'.");
        return value.GetString()!;
    }

    private static byte[] ReadResource(string name)
    {
        using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"Embedded translation resource missing: {name}");
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }
}
