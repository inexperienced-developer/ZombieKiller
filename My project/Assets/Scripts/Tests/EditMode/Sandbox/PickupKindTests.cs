using System;
using System.Collections.Generic;
using NUnit.Framework;
using RaceForTheCure.Sandbox.Pickups;

namespace RaceForTheCure.Tests.EditMode.Sandbox
{
    [TestFixture]
    public class PickupKindTests
    {
        [Test]
        public void PickupKind_ContainsWeaponAmmoHealItem()
        {
            HashSet<string> values = new HashSet<string>(Enum.GetNames(typeof(PickupKind)));

            Assert.Contains(nameof(PickupKind.Weapon), new List<string>(values));
            Assert.Contains(nameof(PickupKind.Ammo), new List<string>(values));
            Assert.Contains(nameof(PickupKind.HealItem), new List<string>(values));
        }
    }
}
