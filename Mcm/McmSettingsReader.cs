using AdditionalQuestsRedux.Core;
using AdditionalQuestsRedux.Data;

namespace AdditionalQuestsRedux.Mcm;

// Created by McmBridge.Load. Reads the live values, players change them in the middle of a game.
internal sealed class McmSettingsReader : McmBridge
{
    internal override bool HasSettings() => MCMSettings.Instance != null;

    internal override bool AiLordRewardsEnabled() => MCMSettings.Instance?.AiLordRewardsEnabled ?? ModConfiguration.AiLordRewardsEnabledDefault;

    internal override bool VanillaAiLordRewardsEnabled() => MCMSettings.Instance?.VanillaAiLordRewardsEnabled ?? ModConfiguration.VanillaAiLordRewardsEnabledDefault;

    internal override bool BanditArmyEnabled() => MCMSettings.Instance?.BanditArmyEnabled ?? ModConfiguration.BanditArmyEnabledDefault;

    internal override bool BanditArmyMinTroopReqDisabled() => MCMSettings.Instance?.BanditArmyMinTroopReqDisabled ?? ModConfiguration.BanditArmyMinTroopReqDisabledDefault;

    internal override float BanditArmySizeMultiplier() => MCMSettings.Instance?.BanditArmySizeMultiplier ?? ModConfiguration.BanditArmySizeMultiplierDefault;

    internal override bool MilitiaSpearsEnabled() => MCMSettings.Instance?.MilitiaSpearsEnabled ?? ModConfiguration.MilitiaSpearsEnabledDefault;

    internal override bool StarvingTownEnabled() => MCMSettings.Instance?.StarvingTownEnabled ?? ModConfiguration.StarvingTownEnabledDefault;

    internal override bool LongDistanceCaravanEnabled() => MCMSettings.Instance?.LongDistanceCaravanEnabled ?? ModConfiguration.LongDistanceCaravanEnabledDefault;

    internal override bool FundTheWallsEnabled() => MCMSettings.Instance?.FundTheWallsEnabled ?? ModConfiguration.FundTheWallsEnabledDefault;

    internal override bool DonateEliteRangersEnabled() => MCMSettings.Instance?.DonateEliteRangersEnabled ?? ModConfiguration.DonateEliteRangersEnabledDefault;

    internal override bool LoggingEnabled() => MCMSettings.Instance?.LoggingEnabled ?? ModConfiguration.LoggingEnabledDefault;
}
