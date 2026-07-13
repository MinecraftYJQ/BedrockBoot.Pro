using Plugin.Pro.Base.Entry;
using BedrockBoot.Models.Global;

namespace Plugin.Pro.Models;

public class CosmosCore
{
    public CosmosCore(string path)
    {
        var config = InstanceConfig.GetInstanceConfig(path).Data;
        Console.WriteLine($@"启用 Cosmos：{config.IsCosmos}");

        if (config.IsCosmos)
        {
            try
            {
                var preloaderFile = Path.Combine(path, "preload", "BedrockBoot.Cosmos.Preload.dll");
                File.Copy(
                    Path.Combine(PathsList.RootConfigPath, "BedrockBoot.Pro", "Cosmos", "BedrockCosmos.Preload.dll"),
                    preloaderFile);
            }
            catch
            {
            }
        }
    }
}