// 02 ve 03 numaralı dosyaların checkpoint'leri sakladığı yer: her çalıştırma için bir klasör.

using Microsoft.Agents.AI.Workflows.Checkpointing;

namespace Part2.AgentFramework.Api.Lessons.L2_32_CheckpointsAndResuming;

public static class CheckpointFiles
{
    public static string Folder(Guid runId)
    {
        return Path.Combine(AppContext.BaseDirectory, "checkpoints", runId.ToString());
    }

    // Store, klasör yoksa oluşturur ve Dispose edilene kadar kilitler.
    public static FileSystemJsonCheckpointStore Open(Guid runId)
    {
        return new FileSystemJsonCheckpointStore(new DirectoryInfo(Folder(runId)));
    }
}
