using System;

using ACE.Entity;
using ACE.Entity.Enum;

namespace ACE.Server.Entity
{
    /// <summary>
    /// Luminarch: dungeons of the week. A question where no is an answer too. Without any answer, nothing happens
    /// </summary>
    public class Confirmation_Choice(ObjectGuid playerGuid, Action<bool> answer) : Confirmation(playerGuid, ConfirmationType.Yes_No)
    {
        /// <summary>
        /// After 30 seconds ACE takes the question back, and the client then says no by itself
        /// </summary>
        private static readonly TimeSpan longest = TimeSpan.FromSeconds(29);

        private readonly DateTime asked = DateTime.UtcNow;

        public override void ProcessConfirmation(bool response, bool timeout = false)
        {
            if (!timeout && Player != null && DateTime.UtcNow - asked < longest)
                answer(response);
        }
    }
}
