using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;

#nullable disable

namespace ExpandedResources.Blocks
{
    internal class BlockFenceBarbedWire : Vintagestory.GameContent.BlockFence
    {
        public override void OnEntityCollide(IWorldAccessor world, Entity entity, BlockPos pos, BlockFacing facing, Vec3d collideSpeed, bool isImpact)
        {
            if (isImpact) BarbedWireBlockHelper.ApplyDamage(entity, pos.ToVec3d(), BlockId, false);
        }

        public override void OnJsonTesselation(ref MeshData sourceMesh, ref int[] lightRgbsByCorner, BlockPos pos, Block[] chunkExtBlocks, int extIndex3d)
        {
            string type = Variant["type"];
            if ((type == "ew" || type == "ns") && pos.X % 2 == pos.Z % 2)
            {
                ICoreClientAPI capi = api as ICoreClientAPI;

                AssetLocation loc = Shape.Base.Clone();
                loc.WithPathAppendixOnce("-nopole.json");
                loc.WithPathPrefixOnce("shapes/");
                Shape shape = Vintagestory.API.Common.Shape.TryGet(api as ICoreClientAPI, loc);
                capi.Tesselator.TesselateShape(this, shape, out MeshData mesh, new Vec3f(Shape.rotateX, Shape.rotateY, Shape.rotateZ), Shape.QuantityElements, Shape.SelectiveElements);
                sourceMesh = mesh;
            }
        }
    }
}
