using ExpandedResources.Network;
using System;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;

namespace ExpandedResources.Blocks
{
    internal static class BarbedWireBlockHelper
    {
        public static void ApplyDamage(Entity entity, Vec3d pos, int BlockId, bool isNetwork)
        {
            if (entity.Api is ICoreServerAPI serverAPI && (entity is not EntityPlayer || isNetwork))
            {
                Block sourceBlock = serverAPI.World.GetBlock(BlockId);

                if (entity.WatchedAttributes.GetInt("generation", 0) >= sourceBlock.Attributes["generationThreshold"].AsInt(3)) return;

                entity.ReceiveDamage(
                    new DamageSource()
                    {
                        Source = EnumDamageSource.Block,
                        SourceBlock = sourceBlock,
                        SourcePos = pos,
                        Type = Enum.Parse<EnumDamageType>(sourceBlock.Attributes["damageType"].AsString("PiercingAttack")),
                        DamageTier = sourceBlock.Attributes["damageTier"].AsInt(0)
                    },
                    sourceBlock.Attributes["collisionDamage"].AsFloat(1)
                );
            }
            if (entity.Api is ICoreClientAPI clientAPI && entity is EntityPlayer)
            {
                clientAPI.SendClientSideDamageRequest(new DamageRequestPacket
                {
                    BlockId = BlockId,
                    SourcePos = pos,
                });
            }

        }
    }
}
