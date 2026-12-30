using Content.Shared.Commands;
using Content.Trauma.Client.Overlays;
using Content.Trauma.Client.Procedural;
using Robust.Shared.Console;

namespace Content.Trauma.Client.Administration;

/// <summary>
/// Enables or disables the debug procedural region overlay.
/// </summary>
/// <seealso cref="ProceduralRegionDebugOverlay"/>
public sealed partial class ProceduralRegionOverlayCommand : LocalizedEntityCommands
{
    [Dependency] private ProceduralOverlaySystem _proceduralOverlaySys = null!;

    public override string Command => "procedural_region_overlay";

    public override void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        if (!CommandHelper.CheckExactlyOneArgument(Loc, shell, args))
            return;

        if (!CommandHelper.ParseArgumentBoolean(Loc, shell, args[0], out var boolean))
            return;

        if (boolean)
        {
            _proceduralOverlaySys.RegionOverlayOn();
        }
        else
        {
            _proceduralOverlaySys.RegionOverlayOff();
        }
    }

    public override CompletionResult GetCompletion(IConsoleShell shell, string[] args)
    {
        if (args.Length == 1)
        {
            return CompletionResult.FromHintOptions(
                CompletionHelper.Booleans,
                Loc.GetString("cmd-admin_overlay-arg-state"));
        }

        return CompletionResult.Empty;
    }
}
