using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;

namespace ExpandedResources.Blocks
{
    internal class BlockFenceGateBarbedWire : Vintagestory.GameContent.BlockFenceGateRoughHewn
    {
        public override void OnEntityCollide(IWorldAccessor world, Entity entity, BlockPos pos, BlockFacing facing, Vec3d collideSpeed, bool isImpact)
        {
            if (isImpact) BarbedWireBlockHelper.ApplyDamage(entity, pos.ToVec3d(), BlockId, false);
        }
    }
}
