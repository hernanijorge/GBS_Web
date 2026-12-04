namespace GBS_Web.Models;

// Multi-select checkbox filters for the Inventory screen — port of the desktop's
// clbManufacturer/clbModel/clbProcessor/clbStatus/clbBatch/clbScreen panel
// (frmPrincipal.aplicarFiltrosEstoque): OR among the values checked in one group,
// AND between groups, an empty group means "no restriction". Comparison is
// trimmed + case-insensitive, same as the desktop.
//
// Shared by Inventory.razor (in-memory filtering of the PROC_SELECT_FILTRO result)
// and the /inventory/report/{pdf,excel} endpoints, so the report always matches
// what the screen shows.
public class InventoryFilter
{
    public HashSet<string> Manufacturers { get; } = NewSet();   // MARCA
    public HashSet<string> Models { get; } = NewSet();          // MODEL
    public HashSet<string> Processors { get; } = NewSet();      // PROCESSADOR
    public HashSet<string> Statuses { get; } = NewSet();        // STATUS
    public HashSet<string> SourceBatches { get; } = NewSet();   // SOURCE_BATCH
    public HashSet<string> ScreenSizes { get; } = NewSet();     // SCREEN_SIZE

    // Query-string names used by Inventory.razor's report links and the report endpoints.
    public const string QManufacturer = "mfr";
    public const string QModel = "model";
    public const string QProcessor = "cpu";
    public const string QStatus = "st";
    public const string QBatch = "batch";
    public const string QScreen = "screen";

    private IEnumerable<HashSet<string>> Groups =>
        new[] { Manufacturers, Models, Processors, Statuses, SourceBatches, ScreenSizes };

    public int ActiveCount => Groups.Sum(g => g.Count);
    public bool IsEmpty => ActiveCount == 0;

    public static HashSet<string> NewSet() => new(StringComparer.OrdinalIgnoreCase);

    public void Clear()
    {
        foreach (var g in Groups) g.Clear();
    }

    public bool Matches(Equipamento e) =>
        In(Manufacturers, e.Manufacturer) &&
        In(Models, e.Model) &&
        In(Processors, e.CpuModel) &&
        In(Statuses, e.Status) &&
        In(SourceBatches, e.SourceBatch) &&
        In(ScreenSizes, e.ScreenSize);

    public List<Equipamento> Apply(IEnumerable<Equipamento> items) =>
        IsEmpty ? items.ToList() : items.Where(Matches).ToList();

    private static bool In(HashSet<string> selected, string? value) =>
        selected.Count == 0 || selected.Contains((value ?? "").Trim());

    public IEnumerable<string> ToQueryParts()
    {
        foreach (var (name, set) in Named())
            foreach (var v in set.OrderBy(v => v, StringComparer.OrdinalIgnoreCase))
                yield return $"{name}={Uri.EscapeDataString(v)}";
    }

    public static InventoryFilter FromQuery(
        string[]? manufacturers, string[]? models, string[]? processors,
        string[]? statuses, string[]? batches, string[]? screens)
    {
        var f = new InventoryFilter();
        AddAll(f.Manufacturers, manufacturers);
        AddAll(f.Models, models);
        AddAll(f.Processors, processors);
        AddAll(f.Statuses, statuses);
        AddAll(f.SourceBatches, batches);
        AddAll(f.ScreenSizes, screens);
        return f;
    }

    private IEnumerable<(string, HashSet<string>)> Named() => new[]
    {
        (QManufacturer, Manufacturers), (QModel, Models), (QProcessor, Processors),
        (QStatus, Statuses), (QBatch, SourceBatches), (QScreen, ScreenSizes)
    };

    private static void AddAll(HashSet<string> set, string[]? values)
    {
        if (values is null) return;
        foreach (var v in values)
            if (!string.IsNullOrWhiteSpace(v)) set.Add(v.Trim());
    }
}

// Checkbox values for each group, straight from SELECT DISTINCT on TBL_EQUIPAMENTO
// (never hardcoded). Combos = distinct (MARCA, MODEL, PROCESSADOR) triples, used to
// narrow Model by the checked Manufacturers and Processor by Manufacturer+Model,
// like the desktop's recarregarModelosPorManufacturer/recarregarProcessoresPorModelo.
public class InventoryFilterOptions
{
    public List<string> Manufacturers { get; set; } = new();
    public List<string> Models { get; set; } = new();
    public List<string> Processors { get; set; } = new();
    public List<string> Statuses { get; set; } = new();
    public List<string> SourceBatches { get; set; } = new();
    public List<string> ScreenSizes { get; set; } = new();
    public List<(string Manufacturer, string Model, string Processor)> Combos { get; set; } = new();
}
