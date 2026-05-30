using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using WinForms = System.Windows.Forms;

namespace HiddenFileScanner;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<FileEntry> _allResults = new();
    private readonly ObservableCollection<FileEntry> _filteredResults = new();

    public MainWindow()
    {
        InitializeComponent();
        LvResults.ItemsSource = _filteredResults;
    }

    private void BtnBrowse_Click(object sender, RoutedEventArgs e)
    {
        using var dialog = new WinForms.FolderBrowserDialog
        {
            Description = "Choisissez un dossier à scanner",
            UseDescriptionForTitle = true
        };

        if (dialog.ShowDialog() == WinForms.DialogResult.OK)
            TxtFolder.Text = dialog.SelectedPath;
    }

    private async void BtnScan_Click(object sender, RoutedEventArgs e)
    {
        var folder = TxtFolder.Text;
        if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
        {
            System.Windows.MessageBox.Show("Dossier invalide.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        BtnScan.IsEnabled = false;
        LblStatus.Text = "Scan en cours...";
        _allResults.Clear();
        _filteredResults.Clear();

        var results = await Task.Run(() => ScanFolder(folder));

        foreach (var entry in results)
            _allResults.Add(entry);

        ApplyFilter();

        LblStatus.Text = $"Scan terminé — {_allResults.Count} fichier(s) caché(s) trouvé(s)";
        BtnScan.IsEnabled = true;
    }

    private static List<FileEntry> ScanFolder(string root)
    {
        var results = new List<FileEntry>();

        try
        {
            foreach (var file in Directory.EnumerateFiles(root, "*", new EnumerationOptions
            {
                RecurseSubdirectories = true,
                IgnoreInaccessible = true,
                AttributesToSkip = FileAttributes.System
            }))
            {
                try
                {
                    var info = new FileInfo(file);
                    if ((info.Attributes & FileAttributes.Hidden) == 0)
                        continue;

                    results.Add(new FileEntry
                    {
                        Name = info.Name,
                        Extension = info.Extension.ToLowerInvariant(),
                        FullPath = info.FullName,
                        SizeDisplay = FormatSize(info.Length),
                        Attributes = BuildAttributeString(info.Attributes)
                    });
                }
                catch { /* acces refuse, on skip */ }
            }
        }
        catch { /* racine inaccessible */ }

        return results;
    }

    private void TxtFilter_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        _filteredResults.Clear();

        var raw = TxtFilter.Text.Trim();
        var extensions = raw
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.StartsWith('.') ? x.ToLowerInvariant() : "." + x.ToLowerInvariant())
            .ToHashSet();

        foreach (var entry in _allResults)
        {
            if (extensions.Count == 0 || extensions.Contains(entry.Extension))
                _filteredResults.Add(entry);
        }

        LblCount.Text = $"{_filteredResults.Count} / {_allResults.Count} fichiers";
    }

    private static string FormatSize(long bytes) => bytes switch
    {
        < 1024 => $"{bytes} B",
        < 1024 * 1024 => $"{bytes / 1024.0:F1} KB",
        < 1024 * 1024 * 1024 => $"{bytes / (1024.0 * 1024):F1} MB",
        _ => $"{bytes / (1024.0 * 1024 * 1024):F2} GB"
    };

    private static string BuildAttributeString(FileAttributes attr)
    {
        var parts = new List<string>();
        if ((attr & FileAttributes.Hidden) != 0) parts.Add("Caché");
        if ((attr & FileAttributes.ReadOnly) != 0) parts.Add("LectureSeule");
        if ((attr & FileAttributes.Archive) != 0) parts.Add("Archive");
        return string.Join(", ", parts);
    }
}

public class FileEntry
{
    public string Name { get; set; } = string.Empty;
    public string Extension { get; set; } = string.Empty;
    public string FullPath { get; set; } = string.Empty;
    public string SizeDisplay { get; set; } = string.Empty;
    public string Attributes { get; set; } = string.Empty;
}
