using Vintagestory.API.Common;
using WhaleHunting.Entities;

namespace WhaleHunting;

public class WhaleHuntingModSystem : ModSystem
{
    public override void Start(ICoreAPI api)
    {
        api.RegisterEntity("EntitySpermWhale", typeof(EntitySpermWhale));
    }
}
