using System;
using System.Reflection;
using AdditionalQuestsRedux.Behaviors;
using AdditionalQuestsRedux.Core;
using AdditionalQuestsRedux.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Issues;

namespace AdditionalQuestsRedux.Compat;

// AQ-FEATURE: Governors Handle Issues compat: GHI governors resolve our quests while they are enabled in the settings and get the quest rewards; players never get a companion option | gate: GHI installed + IsBanditArmyEnabled/IsMilitiaSpearsEnabled/IsStarvingTownEnabled/IsLongDistanceCaravanEnabled | Prefix+Finalizer: mark the time GHI handles a settlement; Prefix: GHI leaves quests alone that are switched off
internal static class GhiCompat
{
    // GHI names; re-verify after every GHI update (Reference\Decompiled Mods\<game version>\GovernorsHandleIssues).
    private const string SubModuleTypeName = "GovernorsHandleIssues.SubModule";
    private const string BehaviorTypeName = "GovernorsHandleIssues.Behaviors.GovernorsHandleIssuesBehavior";
    private const string HandleSettlementMethodName = "HandleSettlementIssues";
    private const string ResolveIssueMethodName = "ResolveIssue";
    private const string RemoveIssueMethodName = "RemoveIssue";

    private static bool _applied;

    // True only while GHI goes through the notables of a settlement (its daily settlement tick). Our issues then report an alternative solution.
    internal static bool IsGhiHandlingIssues { get; private set; }

    // Called from SubModule once all modules are loaded.
    internal static void TryApply(Harmony harmony)
    {
        if (_applied)
            return;
        _applied = true;

        if (AccessTools.TypeByName(SubModuleTypeName) == null)
        {
            AqLog.Debug("Governors Handle Issues not found, compatibility patch not applied.");
            return;
        }

        Type? behaviorType = AccessTools.TypeByName(BehaviorTypeName);
        MethodInfo? handleSettlement = behaviorType == null ? null : AccessTools.Method(behaviorType, HandleSettlementMethodName);
        MethodInfo? resolveIssue = behaviorType == null ? null : AccessTools.Method(behaviorType, ResolveIssueMethodName);
        MethodInfo? removeIssue = behaviorType == null ? null : AccessTools.Method(behaviorType, RemoveIssueMethodName);
        if (handleSettlement == null || resolveIssue == null || removeIssue == null)
        {
            AqLog.Warn($"Governors Handle Issues found, but {BehaviorTypeName} or one of its methods {HandleSettlementMethodName}, {ResolveIssueMethodName}, {RemoveIssueMethodName} is missing; compatibility patch not applied.");
            return;
        }

        // The two skipping prefixes first: without them GHI would also resolve quests that are switched off.
        HarmonyMethod skipDisabled = new(typeof(GhiCompat), nameof(SkipDisabledQuestPrefix));
        harmony.Patch(resolveIssue, prefix: skipDisabled);
        harmony.Patch(removeIssue, prefix: skipDisabled);
        harmony.Patch(handleSettlement,
            prefix: new HarmonyMethod(typeof(GhiCompat), nameof(HandleSettlementPrefix)),
            finalizer: new HarmonyMethod(typeof(GhiCompat), nameof(HandleSettlementFinalizer)));
        AqLog.Debug("Governors Handle Issues found, compatibility patch applied.");
    }

    // Void prefix: never skips GHI.
    private static void HandleSettlementPrefix() => IsGhiHandlingIssues = true;

    // Runs even if GHI throws, so the marker never leaks into the player's dialogs.
    private static void HandleSettlementFinalizer() => IsGhiHandlingIssues = false;

    // Skips GHI only for our quests that are switched off in the settings: they stay as they are.
    // __args instead of a named parameter, so a renamed GHI parameter cannot break patching.
    private static bool SkipDisabledQuestPrefix(object[] __args)
    {
        IssueBase? issue = FindIssue(__args);
        return issue == null || !IsOurQuestDisabled(issue);
    }

    private static IssueBase? FindIssue(object[]? args)
    {
        if (args == null)
            return null;
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] is IssueBase issue)
                return issue;
        }
        return null;
    }

    private static bool IsOurQuestDisabled(IssueBase issue) => issue switch
    {
        BanditArmyIssueBehavior.VillageBanditArmyRaidIssue => !QuestRules.IsBanditArmyEnabled,
        MilitiaSpearsIssueBehavior.HeadmanNeedsMilitiaWeaponsIssue => !QuestRules.IsMilitiaSpearsEnabled,
        StarvingTownIssueBehavior.StarvingTownNeedsFoodIssue => !QuestRules.IsStarvingTownEnabled,
        LongDistanceCaravanIssueBehavior.LongDistanceCaravanIssue => !QuestRules.IsLongDistanceCaravanEnabled,
        _ => false,
    };
}
