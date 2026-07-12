using Vintagestory.API.Common;

namespace ArmorMannequin;

public class Core : ModSystem {
    public override void Start(ICoreAPI api) {
        base.Start(api);
        api.RegisterItemClass("ItemArmorMannequin", typeof(ItemArmorMannequin));
    }
}
