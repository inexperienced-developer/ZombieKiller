using System;
using NUnit.Framework;
using RaceForTheCure.Sandbox.Spawning;

namespace RaceForTheCure.Tests.EditMode.Sandbox
{
    [TestFixture]
    public class InfectedKindTests
    {
        private static readonly string[] _EXPECTED_NAMES =
        {
            "Common", "Dummy", "Puker", "Strangler", "Pouncer",
            "Bulldozer", "Acidic", "Rider", "Wailer", "Juggernaut",
        };

        [Test]
        public void InfectedKind_ContainsAllTenKinds()
        {
            string[] actual = Enum.GetNames(typeof(InfectedKind));

            Assert.AreEqual(_EXPECTED_NAMES.Length, actual.Length, "InfectedKind must define exactly 10 values");
            foreach (string expected in _EXPECTED_NAMES)
            {
                CollectionAssert.Contains(actual, expected, $"InfectedKind must contain {expected}");
            }
        }
    }
}
