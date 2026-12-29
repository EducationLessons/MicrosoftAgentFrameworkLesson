# .NET AI kursu

Tüm derslerin kodu. Kursun her bölümü bir API projesi, her ders o projede bir klasör, her alt konu da baştan sona
okuyabileceğiniz kısa bir `.cs` dosyasıdır.

## Bir dersi çalıştırma

.NET 11 SDK, [Aspire CLI](https://aspire.dev) 17 ve `OPENROUTER_API_KEY` ortam değişkeninde bir
[OpenRouter](https://openrouter.ai) API anahtarı gerekir.

1. AppHost'u kök klasörden `aspire run` ile başlatın ya da IDE'nizde `AppHost` projesini çalıştırın.
2. Dersin klasörünü ve içindeki `01_...`, `02_...` dosyalarını sırayla açın.
3. Dersin `requests.http` dosyasındaki aynı numaralı isteği gönderin.
4. Model çağrısını görmek için Aspire dashboard'unda **Traces** sayfasını açın. Route, ders numarasıyla başlar.

`.idea/.../inspectionProfiles/Project_Default.xml` Git'tedir, çünkü `.editorconfig` ile kapatılamayan hatalı Rider uyarılarını kapatır.

## Dersler

### Bölüm 1: Microsoft.Extensions.AI

Proje: `Part1.ExtensionsAI.Api`, http://localhost:5101

| Ders | Klasör | Route'lar | Makaleler (ve dosyaları) |
|---|---|---|---|
| 1.1 | [L1_01_WhatGenerativeAiIs](Part1.ExtensionsAI.Api/Lessons/L1_01_WhatGenerativeAiIs) | `/1-01/...` | What Is Generative AI (01, 02); How LLMs Work: From Raw Text to Predictive Generation & Training (03, 04) |
| 1.2 | [L1_02_TokensContextTemperature](Part1.ExtensionsAI.Api/Lessons/L1_02_TokensContextTemperature) | `/1-02/...` | Understanding Tokens in LLMs (01, 02); Context Window: The LLM's Working Memory (03-05); Temperature – What Is It? (06) |
| 1.3 | [L1_03_DotNetAiStack](Part1.ExtensionsAI.Api/Lessons/L1_03_DotNetAiStack) | `/1-03/...` | The .NET AI Stack: Where Extensions.AI and Agent Framework Fit |
| 1.4 | [L1_04_GettingAResponse](Part1.ExtensionsAI.Api/Lessons/L1_04_GettingAResponse) | `/1-04/...` | IChatClient: GetResponseAsync (01-03); geçmişini saklayan bir sohbet (04, 05: yalnızca kod, makale yok) |
| 1.5 | [L1_05_StreamingResponses](Part1.ExtensionsAI.Api/Lessons/L1_05_StreamingResponses) | `/1-05/...` | IChatClient: GetStreamingResponseAsync |
| 1.6 | [L1_06_ChatOptions](Part1.ExtensionsAI.Api/Lessons/L1_06_ChatOptions) | `/1-06/...` | IChatClient: ChatOptions |
| 1.7 | [L1_07_SwitchingModelsAndProviders](Part1.ExtensionsAI.Api/Lessons/L1_07_SwitchingModelsAndProviders) | `/1-07/...` | Switching Models and Providers with IChatClient |
| 1.8 | [L1_08_StructuredOutput](Part1.ExtensionsAI.Api/Lessons/L1_08_StructuredOutput) | `/1-08/...` | Getting Structured Output from a Chat Model (01, 02); sonucu kontrol etme ve akış olarak alma (03, 04: yalnızca kod, makale yok) |
| 1.9 | [L1_09_VisionAndDocuments](Part1.ExtensionsAI.Api/Lessons/L1_09_VisionAndDocuments) | `/1-09/...` | Vision and Document Understanding |
| 1.10 | [L1_10_FunctionCalling](Part1.ExtensionsAI.Api/Lessons/L1_10_FunctionCalling) | `/1-10/...` | IChatClient: Tool Calling (01-03); Function Calling with Microsoft.Extensions.AI (04-06); sohbet içinde function calling (07-09: yalnızca kod, makale yok); EF Core DbContext kullanan tool'lar (10: yalnızca kod, makale yok) |
| 1.11 | [L1_11_FunctionDataErrors](Part1.ExtensionsAI.Api/Lessons/L1_11_FunctionDataErrors) | `/1-11/...` | Accessing Data in AI Functions (01-04); Handle Invalid Tool Input from AI Models (05-08) |
| 1.12 | [L1_12_McpTools](Part1.ExtensionsAI.Api/Lessons/L1_12_McpTools) | `/1-12/...` | Calling Tools with MCP (Model Context Protocol) |
| 1.13 | [L1_13_MiddlewarePipelines](Part1.ExtensionsAI.Api/Lessons/L1_13_MiddlewarePipelines) | `/1-13/...` | IChatClient: Functionality Pipelines (01, 02); IChatClient: Custom Middleware (03, 04); kişisel verileri çıkarma ve çağrıları sınırlama (05, 06: yalnızca kod, makale yok) |
| 1.14 | [L1_14_CachingResponses](Part1.ExtensionsAI.Api/Lessons/L1_14_CachingResponses) | `/1-14/...` | IChatClient: Cache Responses. Docker gerektirir: önce dashboard'dan `cache` kaynağını (Redis) başlatın |
| 1.15 | [L1_15_ReducingChatHistory](Part1.ExtensionsAI.Api/Lessons/L1_15_ReducingChatHistory) | `/1-15/...` | Reducing Chat History with UseChatReducer |
| 1.16 | [L1_16_EmbeddingsSemanticSearch](Part1.ExtensionsAI.Api/Lessons/L1_16_EmbeddingsSemanticSearch) | `/1-16/...` | IEmbeddingGenerator: Basic Embedding Generation (01, 02); IEmbeddingGenerator: Semantic Similarity Search (03); IEmbeddingGenerator: Caching Pipeline (04); IEmbeddingGenerator: Custom Middleware (05); yardım makaleleri için bir arama index'i (06-08: yalnızca kod, makale yok); Embeddings: The Language of Meaning for LLMs (09) |
| 1.17 | [L1_17_VectorDatabases](Part1.ExtensionsAI.Api/Lessons/L1_17_VectorDatabases) | `/1-17/...` | Vector Databases (01-04); Vector Search with EF Core and SQL Server 2025: A Practical Guide (05-07). Docker gerektirir: önce dashboard'dan `qdrant` ve `sql-server` kaynaklarını başlatın |
| 1.18 | [L1_18_HybridSearch](Part1.ExtensionsAI.Api/Lessons/L1_18_HybridSearch) | `/1-18/...` | Hybrid Search in .NET with SQL Server: Combining Vector and Keyword Search Using Reciprocal Rank Fusion (RRF). Docker gerektirir: önce dashboard'dan `sql-server-full-text` kaynağını başlatın. İlk başlatma bir imaj oluşturur ve birkaç dakika sürer |
| 1.19 | [L1_19_DocumentExtraction](Part1.ExtensionsAI.Api/Lessons/L1_19_DocumentExtraction) | `/1-19/...` | Extracting Content from PDFs and Scans |
| 1.20 | [L1_20_DocumentIngestion](Part1.ExtensionsAI.Api/Lessons/L1_20_DocumentIngestion) | `/1-20/...` | Document Ingestion and Chunking with Microsoft.Extensions.DataIngestion. 04 ve 05 numaralı dosyalar Docker gerektirir: önce dashboard'dan `qdrant` kaynağını başlatın |
| 1.21 | [L1_21_RagApplication](Part1.ExtensionsAI.Api/Lessons/L1_21_RagApplication) | `/1-21/...` | Retrieval-Augmented Generation (RAG). Docker gerektirir: önce dashboard'dan `qdrant` kaynağını başlatın |
| 1.22 | [L1_22_EvaluatingResponses](Part1.ExtensionsAI.Api/Lessons/L1_22_EvaluatingResponses) | `/1-22/...` | Evaluating AI Responses with Microsoft.Extensions.AI.Evaluation |
| 1.23 | [L1_23_DecisionModels](Part1.ExtensionsAI.Api/Lessons/L1_23_DecisionModels) | `/1-23/...` | IDecisionClient in .NET: Probability-Scored Ticket Triage You Can Unit Test. Testler [L1_23_DecisionModels.Tests](L1_23_DecisionModels.Tests) içinde: `dotnet test L1_23_DecisionModels.Tests` |

### Bölüm 2: Microsoft Agent Framework

Proje: `Part2.AgentFramework.Api`, http://localhost:5201

| Ders | Klasör | Route'lar | Makaleler (ve dosyaları) |
|---|---|---|---|
| 2.1 | [L2_01_WhatAgentsAre](Part2.AgentFramework.Api/Lessons/L2_01_WhatAgentsAre) | `/2-01/...` | What Are AI Agents? Reasoning, Tools, and Context |
| 2.2 | [L2_02_FirstAgent](Part2.AgentFramework.Api/Lessons/L2_02_FirstAgent) | `/2-02/...` | A Guide to OpenAI and Microsoft Agent Framework in .NET |
| 2.3 | [L2_03_Streaming](Part2.AgentFramework.Api/Lessons/L2_03_Streaming) | `/2-03/...` | Streaming vs. Non-Streaming with Microsoft Agent Framework in .NET |
| 2.4 | [L2_04_ResponseAndMessageTypes](Part2.AgentFramework.Api/Lessons/L2_04_ResponseAndMessageTypes) | `/2-04/...` | Response Types in the Microsoft Agent Framework (01-03); Message Types in the Microsoft Agent Framework (04-06) |
| 2.5 | [L2_05_StructuredOutput](Part2.AgentFramework.Api/Lessons/L2_05_StructuredOutput) | `/2-05/...` | Producing Structured Output with Agents |
| 2.6 | [L2_06_MultiModels](Part2.AgentFramework.Api/Lessons/L2_06_MultiModels) | `/2-06/...` | MultiModels with Agents |
| 2.7 | [L2_07_DevUI](Part2.AgentFramework.Api/Lessons/L2_07_DevUI) | `/2-07/...` ve `/devui` | Testing Agents with DevUI in Microsoft Agent Framework. DevUI `/devui` adresindedir ve container'a kayıtlı her agent'ı listeler |
| 2.8 | [L2_08_FunctionTools](Part2.AgentFramework.Api/Lessons/L2_08_FunctionTools) | `/2-08/...` | Function Tools with Microsoft Agent Framework |
| 2.9 | [L2_09_ToolApproval](Part2.AgentFramework.Api/Lessons/L2_09_ToolApproval) | `/2-09/...` | Human-in-the-Loop Tool Approvals |

### Bölüm 3: Yayınlama

Proje: `Part3.Publish.Api`, http://localhost:5301. Henüz ders yok.
