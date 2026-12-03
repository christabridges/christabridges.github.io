using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.JSInterop;
using MyCorner.Content;
using MyCorner.Locations;
using MyCorner.Resources;
using NUnit.Framework;

namespace MyCorner.Tests.WhenUsingTalkCommands {
    internal sealed class RecordingJSRuntime : IJSRuntime {
        public List<(string Identifier, object?[]? Args)> Calls { get; } = new();

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) {
            return InvokeAsync<TValue>(identifier, CancellationToken.None, args);
        }

        public ValueTask<TValue> InvokeAsync<TValue>(
            string identifier,
            CancellationToken cancellationToken,
            object?[]? args) {
            Calls.Add((identifier, args));
            return ValueTask.FromResult(default(TValue)!);
        }
    }

    internal static class TalkCommandTestContext {
        private static readonly string[] Verbs = ["talk", "ask", "chat"];

        public static IStringLocalizerFactory CreateLocalizerFactory() {
            return new ResourceManagerStringLocalizerFactory(
                Options.Create(new LocalizationOptions()),
                NullLoggerFactory.Instance);
        }

        public static TARDISConsoleRoom CreateRoom(out RecordingJSRuntime js) {
            js = new RecordingJSRuntime();
            return new TARDISConsoleRoom(js, CreateLocalizerFactory());
        }

        public static MyCorner.Locations.Workshop CreateWorkshop(out RecordingJSRuntime js) {
            js = new RecordingJSRuntime();
            return new MyCorner.Locations.Workshop(js, CreateLocalizerFactory());
        }

        public static string RoomText(string key, params object[] args) {
            return CreateLocalizerFactory().Create(typeof(MyCorner.Resources.TardisConsoleRoom))[key, args].Value;
        }

        public static string CommonText(string key, params object[] args) {
            return CreateLocalizerFactory().Create(typeof(Common))[key, args].Value;
        }

        public static IStringLocalizer ProfileLocalizer() {
            return CreateLocalizerFactory().Create(typeof(ChristaProfileResources));
        }

        public static IEnumerable<TestCaseData> VerbTopicCases(params string[] topics) {
            foreach (var verb in Verbs) {
                foreach (var topic in topics) {
                    yield return new TestCaseData(verb, topic).SetName($"{verb} {topic}");
                }
            }
        }
    }
}
