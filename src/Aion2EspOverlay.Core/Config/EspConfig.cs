namespace Aion2EspOverlay.Core.Config;

public sealed class EspConfig
{
    public bool Enabled { get; set; } = true;
    public bool DrawBoxes { get; set; } = true;
    public bool DrawHealthBars { get; set; } = true;
    public bool DrawNames { get; set; } = true;
    public bool DrawDistance { get; set; } = true;
    public bool DrawSnaplines { get; set; } = false;
    public bool DrawItems { get; set; } = false;
    public bool DrawNpcs { get; set; } = false;

    public float MaxDistanceMeters { get; set; } = 350f;
    public float BoxPadding { get; set; } = 2f;
    public float NameFontSize { get; set; } = 11f;

    public string BoxColor { get; set; } = "#FF33FF66";
    public string EnemyColor { get; set; } = "#FFFF3333";
    public string ItemColor { get; set; } = "#FF33CCFF";

    public int FrameBudgetMs { get; set; } = 8;
    public int TickHz { get; set; } = 60;

    public OffsetsConfig Offsets { get; set; } = new();
}

public sealed class OffsetsConfig
{
    public string BuildTag { get; set; } = "2026.03.11";
    public long EntityListPtr { get; set; } = 0x0;
    public long EntityStride { get; set; } = 0x0;
    public long ViewMatrix { get; set; } = 0x0;
    public long LocalPlayer { get; set; } = 0x0;
}