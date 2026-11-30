namespace StageSimulator.App;

public sealed class StageOptions
{
    public const string SectionName = "Stage";

    public double MinX { get; set; }
    public double MaxX { get; set; }
    public double MinY { get; set; }
    public double MaxY { get; set; }
    public double SpeedUmPerSecond { get; set; }
    public int StepDelayMs { get; set; }

    public bool IsValid() =>
        MinX < MaxX &&
        MinY < MaxY &&
        SpeedUmPerSecond > 0 &&
        StepDelayMs >= 0;
}
