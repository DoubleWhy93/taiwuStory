using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TaiwuStory.HistoryProbe;

namespace TaiwuStory.HistoryProbe.Tests
{
    internal static class Program
    {
        private static int Main()
        {
            try
            {
                TestStoryStorageIsolatesArchiveAndCharacter();
                TestHistoryTextCleanerRemovesTagsAndKeepsCharacterIds();
                TestStoryReplacementIsAtomicAndPreservesPreviousOnFailure();
                TestStoryGenerationGateAllowsOnlyOneActiveGeneration();
                TestOpenRouterRequestPassesThroughModelAndUsesEightThousandTokens();
                TestModRootUsesLoaderDirectoryWhenAssemblyLocationIsEmpty();
                TestOptionalProfileCollectionsMapNullToEmpty();
                Console.WriteLine("All tests passed.");
                return 0;
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine("TEST FAILURE: " + exception.Message);
                return 1;
            }
        }

        private static void TestStoryStorageIsolatesArchiveAndCharacter()
        {
            string root = TemporaryRoot();
            var repository = new StoryRepository(root);
            AssertEqual(Path.Combine(root, "Stories", "2", "41.json"), repository.GetPath(2, 41), "archive and character path");
            AssertEqual(Path.Combine(root, "Stories", "3", "41.json"), repository.GetPath(3, 41), "archive isolation");
            AssertEqual(Path.Combine(root, "Stories", "2", "42.json"), repository.GetPath(2, 42), "character isolation");
        }

        private static void TestHistoryTextCleanerRemovesTagsAndKeepsCharacterIds()
        {
            CleanHistoryText cleaned = HistoryTextCleaner.Clean(
                "<color=#fff><link=\"character_2077\">Someone</link></color> met <b>another</b>.");
            AssertEqual("Someone met another.", cleaned.Text, "tag removal");
            AssertSequenceEqual(new[] { 2077 }, cleaned.ReferencedCharacterIds, "linked character IDs");
        }

        private static void TestStoryReplacementIsAtomicAndPreservesPreviousOnFailure()
        {
            var repository = new StoryRepository(TemporaryRoot());
            repository.SaveJson(1, 2, "old");
            repository.SaveJson(1, 2, "new");
            AssertEqual("new", File.ReadAllText(repository.GetPath(1, 2)), "successful replacement");

            AssertThrows<IOException>(
                () => repository.SaveJson(1, 2, "broken", (temporary, target) => { throw new IOException("simulated"); }),
                "failed replacement");
            AssertEqual("new", File.ReadAllText(repository.GetPath(1, 2)), "preserve previous story");
        }

        private static void TestStoryGenerationGateAllowsOnlyOneActiveGeneration()
        {
            var gate = new StoryGenerationGate();
            AssertEqual(true, gate.TryAcquire(1, 10, "first"), "first acquisition");
            AssertEqual(false, gate.TryAcquire(1, 11, "second"), "concurrent rejection");
            AssertEqual(10, gate.ActiveCharacterId, "originating character retained");
            gate.Release();
            AssertEqual(true, gate.TryAcquire(1, 11, "second"), "release permits next generation");
        }

        private static void TestOpenRouterRequestPassesThroughModelAndUsesEightThousandTokens()
        {
            string json = OpenRouterRequestBuilder.Build("deepseek/deepseek-chat-v3", "system", "context");
            AssertContains(json, "\"model\":\"deepseek/deepseek-chat-v3\"", "model passthrough");
            AssertContains(json, "\"max_tokens\":8000", "output token limit");
        }

        private static void TestModRootUsesLoaderDirectoryWhenAssemblyLocationIsEmpty()
        {
            string expected = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "TaiwuStoryLoadedFromBytes"));
            string actual = ModSettingsStore.ResolveModRoot(string.Empty, expected);
            AssertEqual(expected, actual, "byte-loaded plugin mod root");
        }

        private static void TestOptionalProfileCollectionsMapNullToEmpty()
        {
            List<string> mapped = OptionalValueMapper.Map<int, string>(null, value => value.ToString());
            AssertEqual(0, mapped.Count, "null optional profile collection");
        }

        private static string TemporaryRoot() => Path.Combine(Path.GetTempPath(), "TaiwuStoryTests", Guid.NewGuid().ToString("N"));

        private static void AssertEqual<T>(T expected, T actual, string name)
        {
            if (!Equals(expected, actual)) throw new InvalidOperationException(name + ": expected " + expected + ", got " + actual);
        }

        private static void AssertContains(string actual, string expected, string name)
        {
            if (actual == null || !actual.Contains(expected)) throw new InvalidOperationException(name + ": expected " + expected);
        }

        private static void AssertThrows<TException>(Action action, string name) where TException : Exception
        {
            try { action(); }
            catch (TException) { return; }
            throw new InvalidOperationException(name + ": expected " + typeof(TException).Name);
        }

        private static void AssertSequenceEqual<T>(IEnumerable<T> expected, IEnumerable<T> actual, string name)
        {
            if (!expected.SequenceEqual(actual)) throw new InvalidOperationException(name + ": sequences differ");
        }
    }
}
