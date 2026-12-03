using NUnit.Framework;

namespace MyCorner.Tests.WhenUsingTalkCommands {
    [TestFixture]
    public class AndUsingOtherLocations {
        [TestCase("talk")]
        [TestCase("ask")]
        [TestCase("chat")]
        [TestCase("cv")]
        [TestCase("whoami")]
        [TestCase("about")]
        public async Task ThenTalkAndShortcutsAreUnavailableInTheWorkshop(string verb) {
            var workshop = TalkCommandTestContext.CreateWorkshop(out _);

            var result = await workshop.ExecuteAction(verb, []);

            Assert.That(result.Success, Is.False);
            Assert.That(result.Message, Is.EqualTo(
                TalkCommandTestContext.CommonText("General.UnknownCommand")));
        }
    }
}
