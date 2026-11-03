// IMPORTANT: This script must comply with GeurtsGameForgeCommandments/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeCommandments/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
using System;
using System.IO;
using Geurts.GameForge.Multiplayer;
using NUnit.Framework;

namespace Geurts.GameForge.Multiplayer.Tests
{
    /// <summary>Validates an unrelated game's operation table without a Dreadvault payload or native AppID.</summary>
    public sealed class MultiplayerProtocolContractTests
    {
        /// <summary>Defines a minimal generic client-intent and host-state protocol.</summary>
        private static MultiplayerProtocolContract Protocol() => new MultiplayerProtocolContract(new[] {
            new MultiplayerMessageContract(410, MULTIPLAYER_LANE.REALTIME, 32, MULTIPLAYER_DIRECTION.CLIENT_INTENT),
            new MultiplayerMessageContract(420, MULTIPLAYER_LANE.CONTROL, 128, MULTIPLAYER_DIRECTION.HOST_STATE) });
        /// <summary>Accepts only the declared direction, lane, operation and payload limit.</summary>
        [TestCase(410, MULTIPLAYER_LANE.REALTIME, 32, false, true)]
        [TestCase(420, MULTIPLAYER_LANE.CONTROL, 128, true, true)]
        [TestCase(410, MULTIPLAYER_LANE.REALTIME, 32, true, false)]
        [TestCase(420, MULTIPLAYER_LANE.CONTROL, 128, false, false)]
        [TestCase(410, MULTIPLAYER_LANE.CONTROL, 32, false, false)]
        [TestCase(410, MULTIPLAYER_LANE.REALTIME, 33, false, false)]
        [TestCase(430, MULTIPLAYER_LANE.CONTROL, 1, false, false)]
        public void ApplicationContractRejectsInvalidIntent(int operation, MULTIPLAYER_LANE lane, int bytes, bool host, bool valid)
        {
            var protocol = Protocol();
            if (valid) Assert.DoesNotThrow(() => protocol.Validate((ushort)operation, lane, bytes, host));
            else Assert.Throws<InvalidDataException>(() => protocol.Validate((ushort)operation, lane, bytes, host));
        }
        /// <summary>Rejects ambiguous operation tables and the reserved repair operation.</summary>
        [Test]
        public void ReservedAndDuplicateOperationsCannotEnterAnApplicationContract()
        {
            Assert.Throws<ArgumentException>(() => new MultiplayerMessageContract(ushort.MaxValue, MULTIPLAYER_LANE.CONTROL, 1));
            var message = new MultiplayerMessageContract(410, MULTIPLAYER_LANE.CONTROL, 1);
            Assert.Throws<ArgumentException>(() => new MultiplayerProtocolContract(new[] { message, message }));
        }
    }
}
