namespace Kaktushaus.Models;

public record LabelPreset(string Name, double WidthMm, double HeightMm);

public static class LabelPresets
{
    public static readonly LabelPreset Square   = new("Square (50×50 mm)",       50,   50);
    public static readonly LabelPreset Avery    = new("Avery (63.5×38 mm)",      63.5, 38);
    public static readonly LabelPreset Dymo     = new("DYMO (89×36 mm)",         89,   36);
    public static readonly LabelPreset Brother  = new("Brother DK (90×29 mm)",   90,   29);
    public static readonly LabelPreset Strip    = new("Strip (80×20 mm)",         80,   20);

    public static readonly List<LabelPreset> All = [Square, Avery, Dymo, Brother, Strip];
    public static LabelPreset Default => Avery;
}
