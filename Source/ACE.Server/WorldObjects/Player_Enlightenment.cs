using System;
using System.Collections.Generic;
using System.Linq;

using ACE.Database;
using ACE.DatLoader;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;
using ACE.Server.Entity;
using ACE.Server.Entity.Actions;
using ACE.Server.Managers;
using ACE.Server.Network.GameMessages.Messages;

namespace ACE.Server.WorldObjects
{
    // Luminarch: enlightenment. See Luminarch/ENLIGHTENMENT.md
    partial class Player
    {
        private const float EnlightenmentSeconds = 14;

        /// <summary>
        /// The factor on earned experience and luminance
        /// </summary>
        public double GetEnlightenmentModifier() => 1 + Enlightenment * Math.Max(0, PropertyManager.GetDouble("enlighten_xp_bonus").Item);

        public int GetEnlightenmentDamageRating() => PropertyManager.GetBool("enlighten_damage_rating").Item ? EnlightenmentStages.GetDamageRating(Enlightenment) : 0;

        /// <returns>All that the character needs for an enlightenment, and if it has that</returns>
        public List<(string Text, bool Met)> GetEnlightenmentNeeds(EnlightenmentStage stage, int enlightenment)
        {
            var level = PropertyManager.GetLong("enlighten_min_level").Item + (enlightenment - 1) * PropertyManager.GetLong("enlighten_level_step").Item;
            var needs = new List<(string, bool)> { ($"Level {level:N0}", Level >= level) };

            if (stage.GetLuminance(enlightenment) is > 0 and var luminance)
                needs.Add(($"{luminance:N0} luminance, with you or in the bank", (Int128)(AvailableLuminance ?? 0) + GetBanked(Bank.Luminance) >= luminance));

            if (stage.GetRadiance(enlightenment) is > 0 and var radiance)
                needs.Add(($"{radiance:N0} {Bank.Radiance}, in the bank", GetBanked(Bank.Radiance) >= radiance));

            if (stage.GetItemCount(enlightenment) is > 0 and var count)
                needs.Add(($"{count:N0} x {GetItemName(stage.Item.Value)}, with you or in the bank", GetPayable(stage.Item.Value) >= count));

            if (stage.QuestPoints > 0)
                needs.Add(($"{stage.QuestPoints:N0} quest points, you have {QuestBonusPoints:N0}", QuestBonusPoints >= stage.QuestPoints));

            if (stage.Quest != null)
                needs.Add(($"The quest {stage.Quest}", QuestManager.GetCurrentSolves(stage.Quest) > 0));

            if (stage.Auras)
                needs.Add(("All luminance auras", ACE.Server.Entity.Enlightenment.VerifyLumAugs(this)));

            if (stage.Society)
                needs.Add(("The rank of Master in a society", ACE.Server.Entity.Enlightenment.VerifySocietyMaster(this)));

            return needs;
        }

        public static string GetItemName(uint wcid) => DatabaseManager.World.GetCachedWeenie(wcid)?.GetName() ?? $"item {wcid}";

        public long GetBanked(string currency) => Bank.IsLocked(BankAccountId) ? 0 : Bank.GetBalance(BankAccountId, currency) ?? 0;

        /// <summary>
        /// Shows what the next enlightenment needs, and asks for confirmation if the character has all of it
        /// </summary>
        /// <param name="atFont">At the Font of Enlightenment instead of with /enl. It stands in a dungeon</param>
        public void AskForEnlightenment(bool atFont)
        {
            var next = Enlightenment + 1;
            var stage = EnlightenmentStages.Find(EnlightenmentStages.GetAll(), next);

            if (stage == null)
            {
                TellAboutEnlightenment("Enlightenment isn't possible at the moment.");
                return;
            }

            var needs = GetEnlightenmentNeeds(stage, next);
            var text = Enlightenment > 0 ? $"You have been enlightened {Enlightenment:N0} times, for {GetEnlightenmentModifier() - 1:P0} more experience and luminance.\n" : "";

            TellAboutEnlightenment($"{text}Your {EnlightenmentStages.Ordinal(next)} enlightenment needs:" + string.Concat(needs.Select(n => $"\n{(n.Met ? "[done]" : "[missing]")} {n.Text}")));

            if (needs.Any(n => !n.Met))
                return;

            var problem = GetEnlightenmentProblem(atFont);

            if (problem != null)
            {
                TellAboutEnlightenment(problem);
                return;
            }

            var question = $"Do you want your {EnlightenmentStages.Ordinal(next)} enlightenment? You return to level 1, and your skills are reset. The experience spent on skills is lost. You keep unspent experience, attributes, augmentations and auras. You will be taken to your lifestone.";

            if (!ConfirmationManager.EnqueueSend(new Confirmation_Custom(Guid, () => StartEnlightenment(stage, next, atFont)), question))
                SendWeenieError(WeenieError.ConfirmationInProgress);
        }

        /// <returns>What keeps the character from enlightening at this moment and place, or null</returns>
        public string GetEnlightenmentProblem(bool atFont)
        {
            if (IsOlthoiPlayer)
                return "Olthoi can't be enlightened.";
            if (TooBusyToRecall || Teleporting || IsLoggingOut || IsDead || IsInDeathProcess || IsJumping)
                return "You are too busy to be enlightened.";
            if (IsTrading || TradeTransferInProgress)
                return "You can't be enlightened while you trade.";
            if (PKTimerActive || CombatMode != CombatMode.NonCombat)
                return "You have to be at peace to be enlightened.";
            if (HasVitae)
                return "You can't be enlightened with a vitae penalty.";
            if (CurrentLandblock == null || CurrentLandblock.IsDungeon && !atFont || Location.Variation is int variation && VariationRuns.IsOpen(variation))
                return "You can't be enlightened in a dungeon.";

            var slots = EquippedObjects.Count - GetFreeInventorySlots(false);

            if (slots > 0)
                return $"You need {slots:N0} more free slots in your main pack, for what you wear and wield.";

            return null;
        }

        /// <summary>
        /// Called when the player has agreed to the costs
        /// </summary>
        public void StartEnlightenment(EnlightenmentStage stage, int enlightenment, bool atFont)
        {
            if (!CanEnlighten(stage, enlightenment, atFont))
                return;

            EnqueueBroadcast(new GameMessageSystemChat($"{Name} is reaching for enlightenment.", ChatMessageType.Recall), LocalBroadcastRange, ChatMessageType.Recall);
            SendMotionAsCommands(MotionCommand.MarketplaceRecall, MotionStance.NonCombat);

            var start = new Position(Location);
            var chain = new ActionChain();

            IsBusy = true;

            chain.AddDelaySeconds(EnlightenmentSeconds);
            chain.AddAction(this, () =>
            {
                IsBusy = false;

                if (start.Variation != Location.Variation || start.SquaredDistanceTo(Location) > RecallMoveThresholdSq)
                {
                    TellAboutEnlightenment("You have moved too far to be enlightened.");
                    return;
                }

                if (CanEnlighten(stage, enlightenment, atFont) && PayForEnlightenment(stage, enlightenment))
                    Enlighten();
            });
            chain.EnqueueChain();
        }

        /// <param name="agreed">The stage the player was asked about. An admin can change it in the meantime</param>
        private bool CanEnlighten(EnlightenmentStage agreed, int enlightenment, bool atFont)
        {
            var problem = GetEnlightenmentProblem(atFont);

            if (problem == null && (Enlightenment + 1 != enlightenment || EnlightenmentStages.Find(EnlightenmentStages.GetAll(), enlightenment) != agreed))
                problem = "What this enlightenment needs has changed. Try again.";

            if (problem == null && GetEnlightenmentNeeds(agreed, enlightenment).Any(n => !n.Met))
                problem = "You don't have all that this enlightenment needs.";

            if (problem != null)
                TellAboutEnlightenment(problem);

            return problem == null;
        }

        /// <summary>
        /// Takes what the character carries first, and the rest from the bank
        /// </summary>
        private bool PayForEnlightenment(EnlightenmentStage stage, int enlightenment)
        {
            var luminance = stage.GetLuminance(enlightenment);
            var ownLuminance = Math.Min(luminance, AvailableLuminance ?? 0);
            var count = stage.GetItemCount(enlightenment);
            var ownCount = count > 0 ? Math.Min(count, GetCarried(stage.Item.Value)) : 0;

            var changes = new List<BankChange>();
            var detail = $"{EnlightenmentStages.Ordinal(enlightenment)} enlightenment";

            if (luminance > ownLuminance)
                changes.Add(new BankChange(BankAccountId, Bank.Luminance, ownLuminance - luminance, detail));

            if (stage.GetRadiance(enlightenment) is > 0 and var radiance)
                changes.Add(new BankChange(BankAccountId, Bank.Radiance, -radiance, detail));

            if (count > ownCount)
            {
                if (GetBankPrice(stage.Item.Value) is not var (currency, units))
                    return false;

                changes.Add(new BankChange(BankAccountId, currency, (ownCount - count) * units, detail));
            }

            if (changes.Count > 0 && Bank.Apply("enlightenment", Name, changes.ToArray()) != BankResult.Ok)
            {
                TellAboutEnlightenment("The bank is closed at the moment.");
                return false;
            }

            if (ownLuminance > 0)
                SpendLuminance(ownLuminance);

            if (ownCount > 0)
                SpendCurrency(stage.Item.Value, (uint)ownCount, true);

            return true;
        }

        private void Enlighten()
        {
            foreach (var item in EquippedObjects.Keys.ToList())
                HandleActionPutItemInContainer(item.Full, Guid.Full, 0);

            FellowshipQuit(false);
            EnchantmentManager.DispelAllEnchantments();

            foreach (var skill in Skills.Keys.ToList())
                ResetSkill(skill, false);

            // the same skill credits that ACE leaves an enlightened character
            AvailableSkillCredits = (int)DatManager.PortalDat.CharGen.HeritageGroups[(uint)Heritage].SkillCredits
                + QuestManager.GetCurrentSolves("ArantahKill1") + QuestManager.GetCurrentSolves("OswaldManualCompleted") + QuestManager.GetCurrentSolves("LumAugSkillQuest") + MilestoneSkillCredits;
            TotalSkillCredits = AvailableSkillCredits;

            FullExperience = 0;
            Level = 1;
            Enlightenment++;

            Session.Network.EnqueueSend(
                new GameMessagePrivateUpdatePropertyInt(this, PropertyInt.AvailableSkillCredits, AvailableSkillCredits ?? 0),
                new GameMessagePrivateUpdatePropertyInt64(this, PropertyInt64.TotalExperience, 0),
                new GameMessagePrivateUpdatePropertyInt(this, PropertyInt.Level, 1),
                new GameMessagePrivateUpdatePropertyInt(this, PropertyInt.Enlightenment, Enlightenment));

            CharacterTitle? title = Enlightenment switch
            {
                1 => CharacterTitle.Awakened,
                2 => CharacterTitle.Enlightened,
                3 => CharacterTitle.Illuminated,
                4 => CharacterTitle.Transcended,
                5 => CharacterTitle.CosmicConscious,
                _ => null,
            };

            if (title != null)
                AddTitle(title.Value);

            SaveBiotaToDatabase();
            Achievements.CountCharacter(this, Achievements.Enlightenments);

            TellAboutEnlightenment("You have become enlightened and view the world with new eyes. Your level and skills start over.");

            var message = $"{Name} has achieved the {EnlightenmentStages.Ordinal(Enlightenment)} level of Enlightenment!";
            PlayerManager.BroadcastToAll(new GameMessageSystemChat(message, ChatMessageType.WorldBroadcast));
            PlayerManager.LogBroadcastChat(Channel.AllBroadcast, null, message);

            // to the lifestone, as this place is likely too dangerous now
            ThreadSafeTeleportOnDeath();
        }

        private void TellAboutEnlightenment(string text) => Session.Network.EnqueueSend(new GameMessageSystemChat(text, ChatMessageType.Broadcast));
    }
}
