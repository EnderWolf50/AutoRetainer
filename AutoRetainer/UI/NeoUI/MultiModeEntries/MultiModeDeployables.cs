using ECommons.Throttlers;

namespace AutoRetainer.UI.NeoUI.MultiModeEntries;
public class MultiModeDeployables : NeoUIEntry
{
    public override string Path => Loc.T("Multi Mode/Deployables");

    public override NuiBuilder Builder { get; init; } = new NuiBuilder()
        .Section(Loc.T("Multi Mode - Deployables"))
        .Checkbox(Loc.T("Wait For Voyage Completion"), () => ref C.MultiModeWorkshopConfiguration.MultiWaitForAll, Loc.T("""When enabled, AutoRetainer will wait for all deployables to return before logging into the character. If you're already logged in for another reason, it will still resend completed submarines—unless the global setting "Wait even when already logged in" is also turned on."""))
        .Indent()
        .Checkbox(Loc.T("Wait even when already logged in"), () => ref C.MultiModeWorkshopConfiguration.WaitForAllLoggedIn, Loc.T("""Changes the behavior of "Wait for Voyage Completion" (both global and per-character) so that AutoRetainer no longer resends individual submarines while already logged in. Instead, it will wait until all submarines have returned before taking action."""))
        .InputInt(120f, Loc.T("Maximum Wait, minutes"), () => ref C.MultiModeWorkshopConfiguration.MaxMinutesOfWaiting.ValidateRange(0, 9999), 10, 60, Loc.T("""If waiting for other deployables to return would exceed this number of minutes, AutoRetainer will ignore both the "Wait for Voyage Completion" and "Wait even when already logged in" settings."""))
        .Unindent()
        .DragInt(60f, Loc.T("Advance Relog Threshold, seconds"), () => ref C.MultiModeWorkshopConfiguration.AdvanceTimer.ValidateRange(0, 300), 0.1f, 0, 300, Loc.T("The number of seconds AutoRetainer should log in early before submarines on this character are ready to be resent."))
        .DragInt(120f, Loc.T("Retainer venture processing cutoff, minutes"), () => ref C.DisableRetainerVesselReturn.ValidateRange(0, 60), Loc.T("If set to a value greater than 0, AutoRetainer will stop processing any retainers this number of minutes before any character is scheduled to redeploy submarines, taking all previous settings into account."))
        .Checkbox(Loc.T("Sell items from Unconditional sell list right after deployment (requires retainers)"), () => ref C.VendorItemAfterVoyage)
        .Checkbox(Loc.T("Periodically check FC chest for gil upon entering workshop"), () => ref C.FCChestGilCheck, Loc.T("Periodically checks the Free Company chest when entering the Workshop to keep the gil counter up to date."))
        .Indent()
        .SliderInt(150f, Loc.T("Check frequency, hours"), () => ref C.FCChestGilCheckCd, 0, 24 * 5)
        .Widget(Loc.T("Reset cooldowns"), (x) =>
        {
            if(ImGuiEx.Button(x, C.FCChestGilCheckTimes.Count > 0)) C.FCChestGilCheckTimes.Clear();
        })
        .Unindent()
        .Checkbox(Loc.T("Shutdown the game after all deployables have been processed"), () => ref C.ShutdownOnSubExhaustion)
        .Indent()
        .SliderFloat(150f, Loc.T("Don't shutdown if there are deployables that return within this amount of hours"), () => ref C.HoursForShutdown, 0f, 10f)
        .Widget(() =>
        {
            ImGuiEx.HelpMarker(Loc.F("Currently: {0}\nRemaining for force shutdown: {1}", (Utils.CanShutdownForSubs()?Loc.T("Can shutdown"):Loc.T("Can NOT shutdown")), EzThrottler.GetRemainingTime("ForceShutdownForSubs")));
        })
        ;
}
