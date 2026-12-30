using Content.Shared.Commands;
using Content.Trauma.Client.Overlays;
using Content.Trauma.Client.Procedural;
using Robust.Shared.Console;

namespace Content.Trauma.Client.Administration;

/// <summary>
/// Enables or disables the debug procedural chunk overlay.
/// </summary>
/// <seealso cref="ProceduralChunkDebugOverlay"/>
public sealed partial class ProceduralChunkOverlayCommand : LocalizedEntityCommands
{
    [Dependency] private ProceduralOverlaySystem _proceduralOverlaySys = null!;

    public override string Command => "procedural_chunk_overlay";

    public override void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        if (!CommandHelper.CheckExactlyOneArgument(Loc, shell, args))
            return;

        if (!CommandHelper.ParseArgumentBoolean(Loc, shell, args[0], out var boolean))
            return;

        if (boolean)
        {
            _proceduralOverlaySys.ChunkOverlayOn();
        }
        else
        {
            _proceduralOverlaySys.ChunkOverlayOff();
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
