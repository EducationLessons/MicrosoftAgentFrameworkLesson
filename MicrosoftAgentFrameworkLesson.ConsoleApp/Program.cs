
var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
            ?? throw new InvalidOperationException(
                "Set the OPEN_AI_KEY environment variable before running this demo.");

// Lesson 1 — Local Session State
// Demo 1: Default in-memory storage with multi-turn conversation history.
await MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson1.Demo1_InMemoryStorage.RunAsync(apiKey);

// // Demo 2: Limiting history size with MessageCountingChatReducer.
// await MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson1.Demo2_HistoryReducer.RunAsync(apiKey);

// // Demo 3: Simple custom ChatHistoryProvider (ProvideChatHistoryAsync / StoreChatHistoryAsync).
// await MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson1.Demo3_SimpleCustomProvider.RunAsync(apiKey);

// // Demo 4: Advanced custom ChatHistoryProvider (InvokingCoreAsync / InvokedCoreAsync).
// await MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson1.Demo4_AdvancedCustomProvider.RunAsync(apiKey);

// // Demo 5: Persisting and resuming sessions across restarts via SerializeSession / DeserializeSessionAsync.
// await MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson1.Demo5_PersistSession.RunAsync(apiKey);
