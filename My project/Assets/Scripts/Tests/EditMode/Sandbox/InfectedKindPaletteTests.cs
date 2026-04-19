using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using RaceForTheCure.Sandbox.Spawning;

namespace RaceForTheCure.Tests.EditMode.Sandbox
{
    [TestFixture]
    public class InfectedKindPaletteTests
    {
        [Test]
        public void InfectedKindPalette_ColorFor_UniquePerKind()
        {
            InfectedKindPalette palette = ScriptableObject.CreateInstance<InfectedKindPalette>();
            try
            {
                InfectedKind[] kinds = (InfectedKind[])Enum.GetValues(typeof(InfectedKind));
                HashSet<Color> seen = new HashSet<Color>();
                foreach (InfectedKind kind in kinds)
                {
                    Color c = palette.ColorFor(kind);
                    Assert.IsFalse(seen.Contains(c), $"Color for {kind} collides with a previously-seen color: {c}");
                    seen.Add(c);
                }
                Assert.AreEqual(kinds.Length, seen.Count);
            }
            finally
            {
               UnityEngine.Object.DestroyImmediate(palette);
            }
        }
    }
}
