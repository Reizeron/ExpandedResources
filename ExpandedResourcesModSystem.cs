using ExpandedResources.Blocks;
using Vintagestory.API.Common;

namespace ExpandedResources
{
    public class ExpandedResourcesModSystem : ModSystem
    {

        // Called on server and client
        // Useful for registering block/entity classes on both sides
        public override void Start(ICoreAPI api)
        {
            api.RegisterBlockClass(Mod.Info.ModID + ".fenceBarbedWire", typeof(BlockFenceBarbedWire));
            api.RegisterBlockClass(Mod.Info.ModID + ".fenceGateBarbedWire", typeof(BlockFenceGateBarbedWire));
        }

    }
}
