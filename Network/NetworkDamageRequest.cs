using ProtoBuf;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;
using ExpandedResources.Blocks;

namespace ExpandedResources.Network;


[ProtoContract]
public class DamageRequestPacket
{
    [ProtoMember(1)] public int BlockId { get; set; } = -1;
    [ProtoMember(2)] public Vec3d SourcePos { get; set; } = new Vec3d();
}

public class NetworkDamageRequest : ModSystem
{
    public override void Start(ICoreAPI api)
    {
        var network = api.Network
            .RegisterChannel("expres.damagerequest")
            .RegisterMessageType(typeof(DamageRequestPacket));

        if (network is IServerNetworkChannel serverChannel) serverChannel.SetMessageHandler<DamageRequestPacket>(OnClientDamageRequest);
    }

    private static void OnClientDamageRequest(IPlayer fromPlayer, DamageRequestPacket networkPacket)
    {
        if (fromPlayer.Entity.Api is not ICoreServerAPI serverApi) return; //called on wrong side

        //serverApi.SendMessageToGroup(
        //    GlobalConstants.GeneralChatGroup,
        //    "Received a damage request from " + fromPlayer.PlayerName,
        //    EnumChatType.Notification
        //);

        BarbedWireBlockHelper.ApplyDamage(fromPlayer.Entity, networkPacket.SourcePos, networkPacket.BlockId, true);
    }
}

public static class NetworkExtensions
{
    public static void SendClientSideDamageRequest(this ICoreClientAPI clientApi, DamageRequestPacket package)
    {
        //clientApi.ShowChatMessage("Sending damage request...");

        clientApi.Network.GetChannel("expres.damagerequest").SendPacket(package);
    }
}