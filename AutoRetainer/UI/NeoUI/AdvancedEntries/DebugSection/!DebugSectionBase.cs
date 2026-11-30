namespace AutoRetainer.UI.NeoUI.AdvancedEntries.DebugSection;
public abstract class DebugSectionBase : NeoUIEntry
{
    public override string Path => Loc.F("Advanced/Debug/{0}", GetType().Name.Replace("Debug", ""));
    public override bool ShouldDisplay()
    {
        return C.Verbose;
    }
}
