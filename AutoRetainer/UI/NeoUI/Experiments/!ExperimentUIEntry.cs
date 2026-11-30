namespace AutoRetainer.UI.NeoUI.Experiments;
public abstract class ExperimentUIEntry : NeoUIEntry
{
    public virtual string Name => GetType().Name;
    public override string Path => Loc.F("Experiments/{0}", Name);
}
