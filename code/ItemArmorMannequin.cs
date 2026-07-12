using System;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;
using Vintagestory.API.Util;

namespace ArmorMannequin;

public class ItemArmorMannequin : Item
{
    public override void OnHeldInteractStart(ItemSlot slot, EntityAgent byEntity, BlockSelection blockSel, EntitySelection entitySel, bool firstEvent, ref EnumHandHandling handling)
    {
        if (blockSel == null) return;

        IWorldAccessor world = byEntity.World;
        EntityPlayer entityPlayer = byEntity as EntityPlayer;
        IPlayer player = world.PlayerByUid(entityPlayer?.PlayerUID);

        double x = blockSel.FullPosition.X;
        int y = blockSel.Position.Y + (blockSel.DidOffset ? 0 : blockSel.Face.Normali.Y);
        double z = blockSel.FullPosition.Z;
        BlockPos blockPos = new BlockPos((int)x, y, (int)z);

        if (!byEntity.World.Claims.TryAccess(player, blockPos, EnumBlockAccessFlags.BuildOrBreak))
        {
            slot.MarkDirty();
            return;
        }

        // Check for existing armor mannequin entities at this position
        double cx = (int)x + 0.5;
        double cz = (int)z + 0.5;
        Entity[] nearby = world.GetEntitiesAround(new Vec3d(cx, y, cz), 0.5f, 0.5f, e => e.Code.Domain == "armormannequin");
        if (nearby.Length > 0)
            if (nearby.Length > 0)
            {
                (world.Api as ICoreClientAPI)?.TriggerIngameError(this, "armormannequin-occupied", "Something is already placed here.");
                return;
            }

        if (!(byEntity is EntityPlayer) || player.WorldData.CurrentGameMode != EnumGameMode.Creative)
        {
            slot.TakeOut(1);
            slot.MarkDirty();
        }

        EntityProperties type = byEntity.World.GetEntityType(Code);
        Entity entity = byEntity.World.ClassRegistry.CreateEntity(type);

        if (entity != null)
        {
            entity.Pos.X = cx;
            entity.Pos.Y = (double)y;
            entity.Pos.Z = cz;
            entity.Pos.Yaw = byEntity.Pos.Yaw + (float)Math.PI;

            if (player?.PlayerUID != null)
            {
                entity.WatchedAttributes.SetString("ownerUid", player.PlayerUID);
            }

            byEntity.World.PlaySoundAt(new AssetLocation("sounds/block/torch"), entity, player, true, 32f, 1f);
            byEntity.World.SpawnEntity(entity);
            handling = EnumHandHandling.PreventDefaultAction;
        }
    }

    public override WorldInteraction[] GetHeldInteractionHelp(ItemSlot inSlot)
    {
        return new WorldInteraction[] {
            new WorldInteraction {
                ActionLangCode = "heldhelp-place",
                MouseButton = EnumMouseButton.Right
            }
        }.Append(base.GetHeldInteractionHelp(inSlot));
    }
}