using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Server.Entity.Actions;
using ACE.Server.Network.GameEvent.Events;

namespace ACE.Server.WorldObjects
{
    // Luminarch: sending gems. Rewards of milestones that take their owner to a hub as often as they like. See Luminarch/ACHIEVEMENTS.md
    partial class Player
    {
        public const string TownNetwork = "townnetwork", Marketplace = "marketplace";

        /// <summary>
        /// Where the portal to the Town Network leads
        /// </summary>
        private static readonly Position townNetwork = new(0x00070145, 70, -80, 0.005f, 0, 0, 0, 1);

        /// <returns>null if there is no such place</returns>
        public static Position GetSendingPlace(string place) => place switch
        {
            TownNetwork => new Position(townNetwork),
            Marketplace => new Position(GetMarketplace()),
            _ => null,
        };

        /// <summary>
        /// Takes the player there after two seconds, as recall spells do
        /// </summary>
        /// <param name="place">One of <see cref="TownNetwork"/> and <see cref="Marketplace"/></param>
        public void SendByGem(string place)
        {
            WeenieError? problem = IsOlthoiPlayer ? WeenieError.OlthoiCanOnlyRecallToLifestone
                : PKTimerActive ? WeenieError.YouHaveBeenInPKBattleTooRecently
                : RecallsDisabled ? WeenieError.ExitTrainingAcademyToUseCommand
                : TooBusyToRecall || Teleporting ? WeenieError.YoureTooBusy
                : null;

            if (problem != null)
            {
                Session.Network.EnqueueSend(new GameEventWeenieError(Session, problem.Value));
                return;
            }

            if (GetSendingPlace(place) is not { } destination)
                return;

            var chain = new ActionChain();
            chain.AddAction(this, DoPreTeleportHide);
            chain.AddDelaySeconds(2);
            chain.AddAction(this, () =>
            {
                if (!IsDead && !Teleporting)
                    Teleport(destination);
            });
            chain.EnqueueChain();
        }
    }
}
