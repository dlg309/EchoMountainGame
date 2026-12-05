using EchoMountain.Riding;
using NUnit.Framework;

namespace EchoMountain.Tests
{
    public sealed class RosterCurationTests
    {
        [Test]
        public void RemovedSavedRiderMigratesAndBindingSelectionPersists()
        {
            string path = System.IO.Path.GetTempFileName();
            try
            {
                System.IO.File.WriteAllText(path, "{\"version\":1,\"character\":0,\"topside\":2}");
                var store = new RiderCustomizationStore(path);
                Assert.That(store.Look.character, Is.EqualTo(1));
                Assert.That(store.Look.bindings, Is.EqualTo(2));
                var look = store.Look.Copy(); look.bindings = 1;
                Assert.That(store.Set(look));
                Assert.That(new RiderCustomizationStore(path).Look.bindings, Is.EqualTo(1));
            }
            finally
            {
                System.IO.File.Delete(path);
                if (System.IO.File.Exists(path + ".bak")) System.IO.File.Delete(path + ".bak");
            }
        }
        [Test]
        public void RequestedOutfitsAreHiddenWithoutRenumberingSavedIds()
        {
            Assert.That(RiderCustomization.Roster.Length, Is.EqualTo(29));
            Assert.That(RiderCustomization.CharacterModels.Length, Is.EqualTo(45));
            foreach (int id in new[] { 0, 6, 7, 8, 9, 10, 13, 14, 15, 16, 18, 19, 29, 30, 31, 32 })
            {
                Assert.That(RiderCustomization.IsAvailable(id), Is.False);
                Assert.That(RiderCustomization.NormalizeCharacter(id), Is.EqualTo(1));
            }
            foreach (int id in RiderCustomization.Roster) Assert.That(RiderCustomization.NormalizeCharacter(id), Is.EqualTo(id));
            Assert.That(RiderCustomization.CharacterModels[26], Is.EqualTo("Ninja_Male"));
        }
    }
}
