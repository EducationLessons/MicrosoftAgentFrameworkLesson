# .NET AI kursu

Tüm derslerin kodu. Kursun her bölümü bir API projesi, her ders o projede bir klasör, her alt konu da baştan sona
okuyabileceğiniz kısa bir `.cs` dosyasıdır.

## Bir dersi çalıştırma

.NET 11 SDK, [Aspire CLI](https://aspire.dev) 17 ve `OPENROUTER_API_KEY` ortam değişkeninde bir
[OpenRouter](https://openrouter.ai) API anahtarı gerekir.

1. AppHost'u kök klasörden `aspire run` ile başlatın ya da IDE'nizde `AppHost` projesini çalıştırın.
2. Dersin klasörünü ve içindeki `01_...`, `02_...` dosyalarını sırayla açın. Bazı derslerde ilgili dosyalar alt klasörlerdedir.
3. Dersin `requests.http` dosyasındaki aynı numaralı isteği gönderin.
4. Model çağrısını görmek için Aspire dashboard'unda **Traces** sayfasını açın. Route, ders numarasıyla başlar.

`.idea/.../inspectionProfiles/Project_Default.xml` Git'tedir, çünkü `.editorconfig` ile kapatılamayan hatalı Rider uyarılarını kapatır.

## Dersler

### Bölüm 1: Microsoft.Extensions.AI

Proje: `Part1.ExtensionsAI.Api`, http://localhost:5101

| Ders | Klasör | Route'lar | Makaleler (ve dosyaları) |
|---|---|---|---|
| 1.1 | [L1_01_WhatGenerativeAiIs](Part1.ExtensionsAI.Api/Lessons/L1_01_WhatGenerativeAiIs) | `/1-01/...` | What Is Generative AI (01, 02); How LLMs Work: From Raw Text to Predictive Generation & Training (03, 04). Klasörler: `RefundDecision` (01, 02), `Tokens` (03, 04) |
| 1.2 | [L1_02_TokensContextTemperature](Part1.ExtensionsAI.Api/Lessons/L1_02_TokensContextTemperature) | `/1-02/...` | Understanding Tokens in LLMs (01, 02); Context Window: The LLM's Working Memory (03-05); Temperature – What Is It? (06). Klasörler: `Tokens` (01, 02), `ContextWindow` (03-05), `Temperature` (06) |
| 1.3 | [L1_03_DotNetAiStack](Part1.ExtensionsAI.Api/Lessons/L1_03_DotNetAiStack) | `/1-03/...` | The .NET AI Stack: Where Extensions.AI and Agent Framework Fit |
| 1.4 | [L1_04_GettingAResponse](Part1.ExtensionsAI.Api/Lessons/L1_04_GettingAResponse) | `/1-04/...` | IChatClient: GetResponseAsync (01-03); geçmişini saklayan bir sohbet (04, 05: yalnızca kod, makale yok). Klasörler: `SingleCall` (01-03), `Conversation` (04, 05) |
| 1.5 | [L1_05_StreamingResponses](Part1.ExtensionsAI.Api/Lessons/L1_05_StreamingResponses) | `/1-05/...` | IChatClient: GetStreamingResponseAsync |
| 1.6 | [L1_06_ChatOptions](Part1.ExtensionsAI.Api/Lessons/L1_06_ChatOptions) | `/1-06/...` | IChatClient: ChatOptions |
| 1.7 | [L1_07_SwitchingModelsAndProviders](Part1.ExtensionsAI.Api/Lessons/L1_07_SwitchingModelsAndProviders) | `/1-07/...` | Switching Models and Providers with IChatClient. Klasörler: `ModelSelection` (01, 02), `SeveralModels` (03, 04) |
| 1.8 | [L1_08_StructuredOutput](Part1.ExtensionsAI.Api/Lessons/L1_08_StructuredOutput) | `/1-08/...` | Getting Structured Output from a Chat Model (01, 02); sonucu kontrol etme ve akış olarak alma (03, 04: yalnızca kod, makale yok). Klasörler: `Basics` (01, 02), `ChecklistSamples` (03, 04) |
| 1.9 | [L1_09_VisionAndDocuments](Part1.ExtensionsAI.Api/Lessons/L1_09_VisionAndDocuments) | `/1-09/...` | Vision and Document Understanding. Klasörler: `SampleFiles` |
| 1.10 | [L1_10_FunctionCalling](Part1.ExtensionsAI.Api/Lessons/L1_10_FunctionCalling) | `/1-10/...` | IChatClient: Tool Calling (01-03); Function Calling with Microsoft.Extensions.AI (04-06); sohbet içinde function calling (07-09: yalnızca kod, makale yok); EF Core DbContext kullanan tool'lar (10: yalnızca kod, makale yok). Klasörler: `Basics` (01-03), `ToolSelection` (04-06), `Chat` (07-09), `Database` (10) |
| 1.11 | [L1_11_FunctionDataErrors](Part1.ExtensionsAI.Api/Lessons/L1_11_FunctionDataErrors) | `/1-11/...` | Accessing Data in AI Functions (01-04); Handle Invalid Tool Input from AI Models (05-08). Klasörler: `DataAccess` (01-04), `ErrorHandling` (05-08) |
| 1.12 | [L1_12_MiddlewarePipelines](Part1.ExtensionsAI.Api/Lessons/L1_12_MiddlewarePipelines) | `/1-12/...` | IChatClient: Functionality Pipelines (01, 02); IChatClient: Custom Middleware (03, 04); kişisel verileri çıkarma ve çağrıları sınırlama (05, 06: yalnızca kod, makale yok). Klasörler: `Pipelines` (01, 02), `CustomMiddleware` (03, 04), `Protection` (05, 06) |
| 1.13 | [L1_13_CachingResponses](Part1.ExtensionsAI.Api/Lessons/L1_13_CachingResponses) | `/1-13/...` | IChatClient: Cache Responses (01-04); cache'i Redis'te tutma (05: yalnızca kod, makale yok). 05 numaralı dosya Docker gerektirir: `cache` kaynağı (Redis) AppHost ile birlikte başlar |
| 1.14 | [L1_14_ReducingChatHistory](Part1.ExtensionsAI.Api/Lessons/L1_14_ReducingChatHistory) | `/1-14/...` | Reducing Chat History with UseChatReducer |
| 1.15 | [L1_15_EmbeddingsSemanticSearch](Part1.ExtensionsAI.Api/Lessons/L1_15_EmbeddingsSemanticSearch) | `/1-15/...` | IEmbeddingGenerator: Basic Embedding Generation (01, 02); IEmbeddingGenerator: Semantic Similarity Search (03); IEmbeddingGenerator: Caching Pipeline (04); IEmbeddingGenerator: Custom Middleware (05); yardım makaleleri için bir arama index'i (06-08: yalnızca kod, makale yok); Embeddings: The Language of Meaning for LLMs (09). Klasörler: `Basics` (01-03, 09), `Middleware` (04, 05), `InMemorySearch` (06-08); EF Core ile SQL Server 2025'te benzerlik sorgusu ([SqlServer](Part1.ExtensionsAI.Api/Lessons/L1_15_EmbeddingsSemanticSearch/SqlServer) klasörü, 10 ve 11: yalnızca kod, makale yok). 10 ve 11 numaralı dosyalar Docker gerektirir: önce dashboard'dan `sql-server` kaynağını başlatın |
| 1.16 | [L1_16_VectorDatabases](Part1.ExtensionsAI.Api/Lessons/L1_16_VectorDatabases) | `/1-16/...` | Vector Databases (01-04); Vector Search with EF Core and SQL Server 2025: A Practical Guide (05-07). Docker gerektirir: önce dashboard'dan `qdrant` ve `sql-server` kaynaklarını başlatın. Klasörler: `Qdrant` (01-04), `SqlServer` (05-07) |
| 1.17 | [L1_17_HybridSearch](Part1.ExtensionsAI.Api/Lessons/L1_17_HybridSearch) | `/1-17/...` | Hybrid Search in .NET with SQL Server: Combining Vector and Keyword Search Using Reciprocal Rank Fusion (RRF). Docker gerektirir: önce dashboard'dan `sql-server-full-text` kaynağını başlatın. İlk başlatma bir imaj oluşturur ve birkaç dakika sürer |
| 1.18 | [L1_18_DocumentExtraction](Part1.ExtensionsAI.Api/Lessons/L1_18_DocumentExtraction) | `/1-18/...` | Extracting Content from PDFs and Scans. Klasörler: `Pdf` (01, 02), `Scan` (03, 04), `SampleFiles` |
| 1.19 | [L1_19_DocumentIngestion](Part1.ExtensionsAI.Api/Lessons/L1_19_DocumentIngestion) | `/1-19/...` | Document Ingestion and Chunking with Microsoft.Extensions.DataIngestion. 04 ve 05 numaralı dosyalar Docker gerektirir: önce dashboard'dan `qdrant` kaynağını başlatın. Klasörler: `Splitting` (01-03), `Ingestion` (04, 05) |
| 1.20 | [L1_20_RagApplication](Part1.ExtensionsAI.Api/Lessons/L1_20_RagApplication) | `/1-20/...` | Retrieval-Augmented Generation (RAG). Docker gerektirir: önce dashboard'dan `qdrant` kaynağını başlatın |
| 1.21 | [L1_21_EvaluatingResponses](Part1.ExtensionsAI.Api/Lessons/L1_21_EvaluatingResponses) | `/1-21/...` | Evaluating AI Responses with Microsoft.Extensions.AI.Evaluation. Klasörler: `WithoutModel` (01), `WithJudge` (02-04) |
| 1.22 | [L1_22_DecisionModels](Part1.ExtensionsAI.Api/Lessons/L1_22_DecisionModels) | `/1-22/...` | IDecisionClient in .NET: Probability-Scored Ticket Triage You Can Unit Test |
| 1.23 | [L1_23_McpTools](Part1.ExtensionsAI.Api/Lessons/L1_23_McpTools) | `/1-23/...` | Calling Tools with MCP (Model Context Protocol) |
| 1.24 | [L1_24_PromptEngineering](Part1.ExtensionsAI.Api/Lessons/L1_24_PromptEngineering) | `/1-24/...` | Prompt Engineering Basics: Roles, Examples, and Step-by-Step Reasoning |
| 1.25 | [L1_25_RoutingAndFailover](Part1.ExtensionsAI.Api/Lessons/L1_25_RoutingAndFailover) | `/1-25/...` | Routing and Failover Between Models in Microsoft.Extensions.AI. Deneysel API (MEAI001). Klasörler: `Routing` (01, 02), `Failover` (03, 04) |
| 1.26 | [L1_26_Speech](Part1.ExtensionsAI.Api/Lessons/L1_26_Speech) | `/1-26/...` | Speech to Text and Text to Speech. Deneysel API (MEAI001) |
| 1.27 | [L1_27_ImageGeneration](Part1.ExtensionsAI.Api/Lessons/L1_27_ImageGeneration) | `/1-27/...` | Generating Images with IImageGenerator. Deneysel API (MEAI001) |

### Bölüm 2: Microsoft Agent Framework

Proje: `Part2.AgentFramework.Api`, http://localhost:5201

| Ders | Klasör | Route'lar | Makaleler (ve dosyaları) |
|---|---|---|---|
| 2.1 | [L2_01_WhatAgentsAre](Part2.AgentFramework.Api/Lessons/L2_01_WhatAgentsAre) | `/2-01/...` | What Are AI Agents? Reasoning, Tools, and Context |
| 2.2 | [L2_02_FirstAgent](Part2.AgentFramework.Api/Lessons/L2_02_FirstAgent) | `/2-02/...` | A Guide to OpenAI and Microsoft Agent Framework in .NET |
| 2.3 | [L2_03_Streaming](Part2.AgentFramework.Api/Lessons/L2_03_Streaming) | `/2-03/...` | Streaming vs. Non-Streaming with Microsoft Agent Framework in .NET |
| 2.4 | [L2_04_ResponseAndMessageTypes](Part2.AgentFramework.Api/Lessons/L2_04_ResponseAndMessageTypes) | `/2-04/...` | Response Types in the Microsoft Agent Framework (01-03); Message Types in the Microsoft Agent Framework (04-06). Klasörler: `Responses` (01-03), `Messages` (04-06) |
| 2.5 | [L2_05_StructuredOutput](Part2.AgentFramework.Api/Lessons/L2_05_StructuredOutput) | `/2-05/...` | Producing Structured Output with Agents |
| 2.6 | [L2_06_MultiModels](Part2.AgentFramework.Api/Lessons/L2_06_MultiModels) | `/2-06/...` | MultiModels with Agents |
| 2.7 | [L2_07_DevUI](Part2.AgentFramework.Api/Lessons/L2_07_DevUI) | `/2-07/...` ve `/devui` | Testing Agents with DevUI in Microsoft Agent Framework. DevUI `/devui` adresindedir ve container'a kayıtlı her agent'ı listeler |
| 2.8 | [L2_08_FunctionTools](Part2.AgentFramework.Api/Lessons/L2_08_FunctionTools) | `/2-08/...` | Function Tools with Microsoft Agent Framework |
| 2.9 | [L2_09_ToolApproval](Part2.AgentFramework.Api/Lessons/L2_09_ToolApproval) | `/2-09/...` | Human-in-the-Loop Tool Approvals |
| 2.10 | [L2_10_WebSearchCodeInterpreter](Part2.AgentFramework.Api/Lessons/L2_10_WebSearchCodeInterpreter) | `/2-10/...` | Web Search and Code Interpreter with Microsoft Agent Framework |
| 2.11 | [L2_11_HostedMcpTools](Part2.AgentFramework.Api/Lessons/L2_11_HostedMcpTools) | `/2-11/...` | Hosted MCP Tools with Microsoft Agent Framework |
| 2.12 | [L2_12_BuildMcpServer](Part2.AgentFramework.Api/Lessons/L2_12_BuildMcpServer) | `/2-12/...` | Building an MCP Server and Using It from an Agent. MCP sunucusu ayrı bir projedir: [L2_12_BuildMcpServer.McpServer](L2_12_BuildMcpServer.McpServer). Önce dashboard'dan `rooms-mcp-server` kaynağını başlatın |
| 2.13 | [L2_13_AgentAsTool](Part2.AgentFramework.Api/Lessons/L2_13_AgentAsTool) | `/2-13/...` | Using an Agent as a Tool in Microsoft Agent Framework |
| 2.14 | [L2_14_AgentSkills](Part2.AgentFramework.Api/Lessons/L2_14_AgentSkills) | `/2-14/...` | Agent Skills. Klasörler: `Skills` (skill dosyaları) |
| 2.15 | [L2_15_SkillsFromMcp](Part2.AgentFramework.Api/Lessons/L2_15_SkillsFromMcp) | `/2-15/...` | Agent Skills from an MCP Server. MCP sunucusu ayrı bir projedir: [L2_15_SkillsFromMcp.McpServer](L2_15_SkillsFromMcp.McpServer), skill dosyaları onun `Skills` klasöründedir. Önce dashboard'dan `skills-mcp-server` kaynağını başlatın |
| 2.16 | [L2_16_CodeAct](Part2.AgentFramework.Api/Lessons/L2_16_CodeAct) | `/2-16/...` | CodeAct: Agents That Use Tools by Writing Code. Hyperlight sandbox'ı donanım sanallaştırması gerektirir: Apple silicon Mac, x64 Linux (KVM) ya da x64 Windows (Windows Hypervisor Platform) |
| 2.17 | [L2_17_SessionsLocalState](Part2.AgentFramework.Api/Lessons/L2_17_SessionsLocalState) | `/2-17/...` | Session (01-03); Local Session State (04-07). Klasörler: `Conversation` (01-03), `SavedState` (04-07) |
| 2.18 | [L2_18_PersistingChatHistory](Part2.AgentFramework.Api/Lessons/L2_18_PersistingChatHistory) | `/2-18/...` | Persisting Chat History with Microsoft Agent Framework. Docker gerektirir: `cache` (Redis) kaynağı AppHost ile birlikte başlar |
| 2.19 | [L2_19_ContextProviders](Part2.AgentFramework.Api/Lessons/L2_19_ContextProviders) | `/2-19/...` | Context Providers |
| 2.20 | [L2_20_Compaction](Part2.AgentFramework.Api/Lessons/L2_20_Compaction) | `/2-20/...` | Compaction for Long Conversations in Microsoft Agent Framework |
| 2.21 | [L2_21_RagWithAgent](Part2.AgentFramework.Api/Lessons/L2_21_RagWithAgent) | `/2-21/...` | Adding RAG to an Agent in Microsoft Agent Framework |
| 2.22 | [L2_22_AgentMiddleware](Part2.AgentFramework.Api/Lessons/L2_22_AgentMiddleware) | `/2-22/...` | Agent Middleware (01); Adding Middleware to Agents (02-04); Chat-Level Middleware (05, 06). Klasörler: `Layers` (01), `AgentLayer` (02-04), `ChatLayer` (05, 06) |
| 2.23 | [L2_23_ScopeAndSharedState](Part2.AgentFramework.Api/Lessons/L2_23_ScopeAndSharedState) | `/2-23/...` | Agent vs Run Scope (01-03); Shared State (04-06). Klasörler: `Scope` (01-03), `SharedState` (04-06) |
| 2.24 | [L2_24_GuardrailsOverridesExceptions](Part2.AgentFramework.Api/Lessons/L2_24_GuardrailsOverridesExceptions) | `/2-24/...` | Termination and Guardrails (01-03); Result Overrides (04-07); Exception Handling (08-11). Klasörler: `Guardrails` (01-03), `ResultOverrides` (04-07), `Exceptions` (08-11) |
| 2.25 | [L2_25_GoverningMcpCalls](Part2.AgentFramework.Api/Lessons/L2_25_GoverningMcpCalls) | `/2-25/...` | Governing MCP Tool Calls in .NET with the Agent Governance Toolkit. MCP sunucusu ayrı bir projedir: [L2_25_GoverningMcpCalls.McpServer](L2_25_GoverningMcpCalls.McpServer), kurallar onun `policy.yaml` dosyasındadır. Önce dashboard'dan `governed-mcp-server` kaynağını başlatın |
| 2.26 | [L2_26_PromptInjection](Part2.AgentFramework.Api/Lessons/L2_26_PromptInjection) | `/2-26/...` | Prompt Injection and Agent Safety in Microsoft Agent Framework. `misled=true` gerçek model yerine, maildeki isteğe uyan sabit bir senaryo kullanır |
| 2.27 | [L2_27_AgentsVsWorkflows](Part2.AgentFramework.Api/Lessons/L2_27_AgentsVsWorkflows) | `/2-27/...` | What Are Workflows? From Idea to Goal in Agentic Systems (01, 02); Microsoft Agent Framework Workflows Overview (03, 04). Klasörler: `Concept` (01, 02), `Overview` (03, 04) |
| 2.28 | [L2_28_ExecutorsEdgesEvents](Part2.AgentFramework.Api/Lessons/L2_28_ExecutorsEdgesEvents) | `/2-28/...` | Microsoft Agent Framework Workflows: Executors (01-04); Microsoft Agent Framework Workflows: Edges (05-09); Microsoft Agent Framework Workflows: Events (10-12). Model çağrısı yoktur. Klasörler: `Executors` (01-04), `Edges` (05-09), `Events` (10-12) |
| 2.29 | [L2_29_BuilderAndExecution](Part2.AgentFramework.Api/Lessons/L2_29_BuilderAndExecution) | `/2-29/...` | Microsoft Agent Framework: Workflow Builder & Execution. Model çağrısı yoktur |
| 2.30 | [L2_30_AgentsInWorkflows](Part2.AgentFramework.Api/Lessons/L2_30_AgentsInWorkflows) | `/2-30/...` | Agents in Workflows |
| 2.31 | [L2_31_HumanInTheLoopWorkflow](Part2.AgentFramework.Api/Lessons/L2_31_HumanInTheLoopWorkflow) | `/2-31/...` | Human-in-the-Loop Workflows. Model kullanmaz. Bekleyen iadeler bellektedir; API yeniden başlayınca kaybolur |
| 2.32 | [L2_32_CheckpointsAndResuming](Part2.AgentFramework.Api/Lessons/L2_32_CheckpointsAndResuming) | `/2-32/...` | Microsoft Agent Framework Workflows: State, Checkpoints, and Resuming. Model çağrısı yoktur. 02 ile 03 arasında API'yi dashboard'dan yeniden başlatın; checkpoint'ler `bin` altındaki `checkpoints` klasöründedir |
| 2.33 | [L2_33_DeclarativeWorkflows](Part2.AgentFramework.Api/Lessons/L2_33_DeclarativeWorkflows) | `/2-33/...` | Declarative Workflows. Akışlar `.yaml` dosyalarındadır ve her istekte yeniden okunur. Yalnızca 03 modeli çağırır |
| 2.34 | [L2_34_SequentialAndConcurrent](Part2.AgentFramework.Api/Lessons/L2_34_SequentialAndConcurrent) | `/2-34/...` | Sequential and Concurrent Orchestration in Microsoft Agent Framework. 04 ve 05, aynı işleri tek agent ile yapar; süre ve token sayısı karşılaştırılır |
| 2.35 | [L2_35_Handoff](Part2.AgentFramework.Api/Lessons/L2_35_Handoff) | `/2-35/...` | Handoff Orchestration. Konuşmalar bellektedir; API yeniden başlayınca kaybolur |
| 2.36 | [L2_36_GroupChatMagentic](Part2.AgentFramework.Api/Lessons/L2_36_GroupChatMagentic) | `/2-36/...` | Group Chat and Magentic Orchestration in Microsoft Agent Framework. Magentic (03) bir soru için 10-15 model çağrısı yapar |
| 2.37 | [L2_37_CallingRemoteAgentsA2A](Part2.AgentFramework.Api/Lessons/L2_37_CallingRemoteAgentsA2A) | `/2-37/...` | A2A Agent in Microsoft Agent Framework: Call Remote Agents. Uzak agent ayrı bir projedir: [L2_37_CallingRemoteAgentsA2A.RemoteAgent](L2_37_CallingRemoteAgentsA2A.RemoteAgent). Önce dashboard'dan `legal-agent` kaynağını başlatın |
| 2.38 | [L2_38_BackgroundResponses](Part2.AgentFramework.Api/Lessons/L2_38_BackgroundResponses) | `/2-38/...` | Background Responses in the Microsoft Agent Framework. OpenRouter background response desteklemez; bu yüzden 02, 03 ve 04 model çağırmayan taklit bir client kullanır. Yalnızca 01 modeli çağırır |
| 2.39 | [L2_39_AgentHarness](Part2.AgentFramework.Api/Lessons/L2_39_AgentHarness) | `/2-39/...` | Agent Harness in Microsoft Agent Framework: Planning, Todos, and Looping. 01, aynı işi harness olmadan yapar; model çağrısı ve token sayısı karşılaştırılır. 04, 03'ün döndürdüğü `planId` ile çalışır |
| 2.40 | [L2_40_EvaluatingAgents](Part2.AgentFramework.Api/Lessons/L2_40_EvaluatingAgents) | `/2-40/...` | Evaluating Agents in Microsoft Agent Framework. 04 yaklaşık 50 model çağrısı yapar |
| 2.41 | [L2_41_LongTermMemory](Part2.AgentFramework.Api/Lessons/L2_41_LongTermMemory) | `/2-41/...` | Long-Term Memory Across Sessions in Microsoft Agent Framework. Her istek yeni bir session açar; istekleri `requests.http` sırasıyla gönderin. Bellek API durunca silinir |
| 2.42 | [L2_42_DynamicTools](Part2.AgentFramework.Api/Lessons/L2_42_DynamicTools) | `/2-42/...` | Dynamic Tools: Adding Tools While the Agent Runs |
| 2.43 | [L2_43_McpBeyondTools](Part2.AgentFramework.Api/Lessons/L2_43_McpBeyondTools) | `/2-43/...` | MCP Beyond Tools: Resources, Prompts, Elicitation, and Authorization. MCP sunucusu ayrı bir projedir: [L2_43_McpBeyondTools.McpServer](L2_43_McpBeyondTools.McpServer). Önce dashboard'dan `booking-mcp-server` kaynağını başlatın. Sunucunun anahtarını AppHost üretir |
| 2.44 | [L2_44_BackgroundAgents](Part2.AgentFramework.Api/Lessons/L2_44_BackgroundAgents) | `/2-44/...` | Background Agents in Microsoft Agent Framework. 01, aynı işi araştırmacıyı tool olarak kullanarak sırayla yapar; süre 02 ile karşılaştırılır. Background agent'lar deneyseldir (`MAAI001`) |
| 2.45 | [L2_45_McpApps](Part2.AgentFramework.Api/Lessons/L2_45_McpApps) | `/2-45/...` | MCP Apps: Interactive UI from Tools. MCP sunucusu ayrı bir projedir: [L2_45_McpApps.McpServer](L2_45_McpApps.McpServer). Önce dashboard'dan `schedule-mcp-server` kaynağını başlatın. Sayfayı görmek için MCP Apps gösteren bir host gerekir. MCP Apps deneyseldir (`MCPEXP003`) |
| 2.46 | [L2_46_DeclarativeAgents](Part2.AgentFramework.Api/Lessons/L2_46_DeclarativeAgents) | `/2-46/...` | Declarative Agents with YAML in Microsoft Agent Framework. Agent tanımları `.yaml` dosyalarındadır ve her istekte yeniden okunur: dosyayı değiştirip kaydedin, sonraki istek yeni tanımı kullanır. 05 modeli çağırmaz. `Microsoft.Agents.AI.Declarative` yalnızca ön sürüm (`1.29.0-rc1`) olarak vardır |
| 2.47 | [L2_47_ShellTool](Part2.AgentFramework.Api/Lessons/L2_47_ShellTool) | `/2-47/...` | Shell Tool: Letting an Agent Run Commands. Shell tool sandbox değildir; komutlar API'nin çalıştığı makinede çalışır. Paket preview'dür (`Microsoft.Agents.AI.Tools.Shell`). Çalışma klasörü geçici klasörde oluşturulur (`ShellTool:Root` ile değişir). 05 Docker gerektirir (`ShellTool:DockerPath`, varsayılan `/usr/local/bin/docker`); komutlar macOS ve Linux içindir |
| 2.48 | [L2_48_RedTeaming](Part2.AgentFramework.Api/Lessons/L2_48_RedTeaming) | `/2-48/...` | Red Teaming an Agent in Microsoft Agent Framework. 02 ve 03 onar saldırı çalıştırır: her biri yaklaşık 10-15 model çağrısı yapar. Sonuç çalıştırmadan çalıştırmaya değişir |
| 2.49 | [L2_49_GraphRag](Part2.AgentFramework.Api/Lessons/L2_49_GraphRag) | `/2-49/...` | GraphRAG with Neo4j in Microsoft Agent Framework. Docker gerektirir: önce dashboard'dan `neo4j` kaynağını başlatın, sonra 01 ile graph'i yükleyin. Graph container'da durur; `neo4j` kaynağı durunca silinir. Çalışan Cypher sorgusu Structured logs sayfasında ve isteğin trace'inde görünür. `Neo4j.AgentFramework.GraphRAG` yalnızca ön sürüm (`0.1.0-preview.2`) olarak vardır |

### Bölüm 3: Yayınlama

Proje: `Part3.Publish.Api`, http://localhost:5301

| Ders | Klasör | Route'lar | Makaleler (ve dosyaları) |
|---|---|---|---|
| 3.1 | [L3_01_ChoosingHosting](Part3.Publish.Api/Lessons/L3_01_ChoosingHosting) | `/3-01/...` | Where to Run Your Agent: Self-Hosted, Durable, or Foundry Hosted Agents. 3b'den önce dashboard'da `part3-publish` kaynağını yeniden başlatın |
| 3.2 | [L3_02_HostingInAspNetCore](Part3.Publish.Api/Lessons/L3_02_HostingInAspNetCore) | `/3-02/...` | Hosting an Agent in ASP.NET Core. Konuşmalar bellektedir; API yeniden başlayınca kaybolur. 5a için API debugger olmadan çalışmalıdır |
| 3.3 | [L3_03_BackgroundServices](Part3.Publish.Api/Lessons/L3_03_BackgroundServices) | `/3-03/...` | Running Agents in Background Services. 4b'den önce dashboard'da `part3-publish` kaynağını yeniden başlatın. İşlerin tablosu geçici klasördeki `lesson-3-03.db` dosyasıdır |
| 3.4 | [L3_04_OpenAICompatibleEndpoints](Part3.Publish.Api/Lessons/L3_04_OpenAICompatibleEndpoints) | `/3-04/...` | OpenAI-Compatible Endpoints. Endpoint'ler korumasızdır ve her istek sizin model hesabınızı kullanır; API'yi dışarı açmayın. Konuşmalar bellektedir; API yeniden başlayınca kaybolur |
| 3.5 | [L3_05_PublishingOverA2A](Part3.Publish.Api/Lessons/L3_05_PublishingOverA2A) | `/3-05/...` | Publishing an Agent over A2A in Microsoft Agent Framework. Agent card, A2A'nın standart adresindedir: `/.well-known/agent-card.json`. Giriş kontrolü yoktur |
| 3.6 | [L3_06_AgUiWebClient](Part3.Publish.Api/Lessons/L3_06_AgUiWebClient) | `/3-06/...` | Connecting a Web UI with AG-UI. Sayfalar: http://localhost:5301/3-06/page/ (02) ve http://localhost:5301/3-06/page/seats.html (03), dosyaları `Page` klasöründedir. 01 bilerek korumasızdır. Giriş kontrolü yoktur; konuşmalar bellektedir ve API yeniden başlayınca kaybolur |
| 3.7 | [L3_07_SignInAndIsolation](Part3.Publish.Api/Lessons/L3_07_SignInAndIsolation) | `/3-07/...` | Authentication, Authorization, and Session Isolation for Agents. Önce `requests.http` dosyasının başındaki komutlarla iki token oluşturun, bunları `http-client.private.env.json` dosyasına yazın ve API'yi yeniden başlatın. İmza anahtarı ve token'lar yalnızca bu bilgisayarda durur |
| 3.8 | [L3_08_Observability](Part3.Publish.Api/Lessons/L3_08_Observability) | `/3-08/...` | Observability with OpenTelemetry and .NET Aspire. Her isteği gönderdikten sonra dashboard'da Traces, Metrics ve Structured logs sayfalarına bakın. F-102 numaralı sipariş bilerek yavaştır, F-103 bilerek hata verir |
| 3.9 | [L3_09_DurableAgents](Part3.Publish.Api/Lessons/L3_09_DurableAgents) | `/3-09/...` | Durable Agent Pipelines with Microsoft.Agents.AI.DurableTask. Docker gerektirir: önce dashboard'dan `durable-task-scheduler` kaynağını başlatın. 3a'dan önce yalnızca `part3-publish` kaynağını yeniden başlatın. Emulator her şeyi bellekte tutar; o kaynak durunca konuşmalar ve işler silinir |
| 3.10 | [L3_10_ContainersWithAspire](Part3.Publish.Api/Lessons/L3_10_ContainersWithAspire) | `/3-10/...` | Containerizing an Agent API with Aspire and Docker Compose. Container'lar için kök klasörde `aspire deploy` çalıştırın (Docker gerekir): gateway http://localhost:8310, dashboard http://localhost:18888. Model `AppHost/L3_10_ContainersWithAspire.cs` dosyasındadır. Bitince `aspire destroy` çalıştırın. `aspire-output/.env.Production` anahtarınızı içerir, paylaşmayın |
| 3.11 | [L3_11_FoundryHostedAgents](Part3.Publish.Api/Lessons/L3_11_FoundryHostedAgents) | `/3-11/...` | Deploying to Foundry Hosted Agents. Agent ayrı bir projedir: [L3_11_FoundryHostedAgents.HostedAgent](L3_11_FoundryHostedAgents.HostedAgent), http://localhost:5311. Önce dashboard'dan `hosted-agent` kaynağını başlatın. `azure.yaml` Azure'da çalıştırılmadı. Yerel çalıştırma, home klasöründe `.agentserver` ve `running-coach` klasörlerini oluşturur |
| 3.12 | [L3_12_ContainerAppsAndKubernetes](Part3.Publish.Api/Lessons/L3_12_ContainerAppsAndKubernetes) | `/3-12/...` | Deploying an Agent to Azure Container Apps and Kubernetes. İstekler AppHost ile de çalışır. Kubernetes için ders klasöründeki `kubernetes.md` dosyasının komutlarını sırayla çalıştırın (Docker, kind, kubectl ve Helm 4 gerekir): http://localhost:5080. Azure dosyaları için: `aspire publish -o aspire-output/aca -- --target container-apps` (hesap gerekmez, Azure'da bir şey oluşturmaz). Model `AppHost/L3_12_ContainerAppsAndKubernetes.cs` dosyasındadır |
| 3.13 | [L3_13_CiCdEvaluationGates](Part3.Publish.Api/Lessons/L3_13_CiCdEvaluationGates) | `/3-13/...` | CI/CD with Evaluation Gates for AI Agents. Testler [L3_13_CiCdEvaluationGates.Tests](L3_13_CiCdEvaluationGates.Tests) projesinde, workflow `.github/workflows/l3-13-release-gate.yml` dosyasındadır ve yalnızca elle başlatılır. 2a ve 2b 35-40 model çağrısı yapar |
