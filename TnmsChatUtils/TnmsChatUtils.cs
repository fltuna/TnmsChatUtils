using Microsoft.Extensions.Configuration;
using Sharp.Shared;
using Sharp.Shared.Enums;
using Sharp.Shared.Listeners;
using Sharp.Shared.Objects;
using TnmsPluginFoundation;

namespace TnmsChatUtils;

public class TnmsChatUtils(
    ISharedSystem sharedSystem,
    string dllPath,
    string sharpPath,
    Version? version,
    IConfiguration coreConfiguration,
    bool hotReload)
    : TnmsPlugin(sharedSystem, dllPath, sharpPath, version, coreConfiguration, hotReload), IClientListener
{
    public int ListenerVersion => 1;
    public int ListenerPriority => 0;
    
    
    public override string DisplayName => "TnmsChatUtils";
    public override string DisplayAuthor => "faketuna";
    public override string BaseCfgDirectoryPath => "unused";
    public override string ConVarConfigPath => "";
    public override string PluginPrefix => "[TNMSCU]";
    public override bool UseTranslationKeyInPluginPrefix => false;


    protected override void TnmsOnPluginLoad(bool hotReload)
    {
        SharedSystem.GetClientManager().InstallClientListener(this);
        
    }

    protected override void TnmsOnPluginUnload(bool hotReload)
    {
        SharedSystem.GetClientManager().RemoveClientListener(this);
    }

    public ECommandAction OnClientSayCommand(IGameClient client, bool teamOnly, bool isCommand, string commandName, string message)
    {
        if (message.Length == 0)
            return ECommandAction.Skipped;
        
        if (message[0] == '.' || message[0] == '/')
            return ECommandAction.Handled;
        
        return ECommandAction.Skipped;
    }
}
