using System;
using NUnit.Framework;
using RaceForTheCure.Player.Locomotion;

namespace RaceForTheCure.Tests.EditMode.Player.Locomotion
{
    [TestFixture]
    public class MovementStateTests
    {
        private static readonly string[] _EXPECTED_NAMES =
        {
            "Idle", "Walking", "Running", "Crouching", "CrouchMoving",
        };

        [Test]
        public void MovementState_HasAllFiveValues()
        {
            string[] actual = Enum.GetNames(typeof(MovementState));

            Assert.AreEqual(_EXPECTED_NAMES.Length, actual.Length, "MovementState must define exactly 5 values");
            foreach (string expected in _EXPECTED_NAMES)
            {
                CollectionAssert.Contains(actual, expected, $"MovementState must contain {expected}");
            }
        }
    }
}
