using NUnit.Framework;
using RaceForTheCure.Editor.Sandbox;
using RaceForTheCure.Sandbox.Spawning;

namespace RaceForTheCure.Tests.EditMode.Sandbox
{
    [TestFixture]
    public class PaletteStateTests
    {
        [Test]
        public void ArmedEntry_DefaultsToNone()
        {
            PaletteState state = new PaletteState();

            Assert.IsFalse(state.IsArmed, "Fresh state should not be armed");
            Assert.IsFalse(state.ArmedEntry.HasValue, "Fresh state should have no armed entry value");
        }

        [Test]
        public void ArmedEntry_AfterArm_ReflectsValue()
        {
            PaletteState state = new PaletteState();
            PaletteEntry entry = new PaletteEntry
            {
                Kind = PaletteEntryKind.Infected,
                InfectedKind = InfectedKind.Dummy,
                DisplayName = "Infected: Dummy",
            };

            state.Arm(entry);

            Assert.IsTrue(state.IsArmed);
            Assert.IsTrue(state.ArmedEntry.HasValue);
            Assert.AreEqual(PaletteEntryKind.Infected, state.ArmedEntry.Value.Kind);
            Assert.AreEqual(InfectedKind.Dummy, state.ArmedEntry.Value.InfectedKind);
        }
    }
}
