using SPTarkov.Server.Core.Models.Eft.Bot.GlobalSettings;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;
using Range = SemanticVersioning.Range;
using Version = SemanticVersioning.Version;

namespace FullFlash;

public sealed record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.bensburnedwaffles.fullflash";
    public string Name { get; init; } = "Full Flash";
    public string Author { get; init; } = "bens burned waffles";
    public Version Version { get; init; } = new("1.2.0");
    public Range SptVersion { get; init; } = new(">=5.0.0 <5.1.0");
    public List<string>? Contributors { get; init; } = [];
    public List<string>? Incompatibilities { get; init; } = [];
    public Dictionary<string, Range>? ModDependencies { get; init; } = [];
    public bool HasPrepatcher { get; init; } = false;
    public string? Url { get; init; }
    public string License { get; init; } = "MIT";
}

[Injectable(typePriority: OnLoadOrder.PostLoad + 500)]
public sealed class FlashDuration(BotTable bots, ISptLogger<FlashDuration> log) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        int count = 0, roles = 0;
        foreach (var (role, data) in bots.Types)
        {
            if (data?.BotDifficulty is not { Count: > 0 } presets) continue;
            roles++;
            foreach (var (difficulty, settings) in presets)
            {
                if (settings is null) {log.Warning($"[Full Flash] Empty preset {role}/{difficulty}");continue;}
                settings.Grenade ??= new BotGlobalsGrenadeSettings();
                settings.Grenade.FlashGrenadeTimeCoef = 1f;
                count++;
            }
        }
        int missed = bots.Types.Values.Sum(bot => bot?.BotDifficulty?.Values.Count(d => d?.Grenade?.FlashGrenadeTimeCoef != 1f) ?? 0);
        log.Info($"[Full Flash] FLASH_GRENADE_TIME_COEF = 1.00 for {roles} roles, {count} difficulty presets. Mismatches: {missed}.");
        return Task.CompletedTask;
    }
}
