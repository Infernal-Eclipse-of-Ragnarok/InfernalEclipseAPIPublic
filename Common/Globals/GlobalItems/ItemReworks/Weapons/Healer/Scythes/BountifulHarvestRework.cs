using System.Collections.Generic;
using InfernalEclipseAPI.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace InfernalEclipseAPI.Common.Globals.GlobalItems.ItemReworks.Weapons.Healer.Scythes
{
    [JITWhenModsEnabled("ThoriumMod")]
    [ExtendsFromMod("ThoriumMod")]
    public class BountifulHarvestRework : GlobalItem
    {
        public override bool InstancePerEntity => true;

        public override void SetDefaults(Item item)
        {
            if (item.type == ModContent.ItemType<ThoriumMod.Items.HealerItems.BountifulHarvest>())
            {
                item.shootSpeed = 10f;
            }
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            return base.Shoot(item, player, source, position, velocity, type, damage, knockback);
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (item.type == ModContent.ItemType<ThoriumMod.Items.HealerItems.BountifulHarvest>())
            {
                TooltipLine customTip = new TooltipLine(
                    Mod,
                    "RadiantStingerInfo",
                    Language.GetTextValue("Mods.InfernalEclipseAPI.ItemTooltip.BountifulHarvest")
                );

                tooltips.Add(customTip);
            }
        }
    }

    [JITWhenModsEnabled("ThoriumMod")]
    [ExtendsFromMod("ThoriumMod")]
    public class BountifulHarvestPlayer : ModPlayer
    {
        private int fireTimer;
        private int useToggle;

        public override void PostUpdate()
        {
            Item item = Player.HeldItem;

            if (item.type != ModContent.ItemType<ThoriumMod.Items.HealerItems.BountifulHarvest>() ||
                !Player.channel ||
                Player.noItems ||
                Player.CCed)
            {
                fireTimer = fireTimer = item.useTime;
                return;
            }

            if (++fireTimer < item.useTime)
                return;

            fireTimer = 0;

            FireStinger(item);
        }

        private void FireStinger(Item item)
        {
            int projType = ModContent.ProjectileType<BountifulHarvestStinger>();

            Vector2 position = Player.MountedCenter;
            Vector2 velocity = Player.DirectionTo(Main.MouseWorld).SafeNormalize(Vector2.UnitX)
                * item.shootSpeed;

            int damage = Player.GetWeaponDamage(item);
            float knockback = Player.GetWeaponKnockback(item);

            IEntitySource source = Player.GetSource_ItemUse(item);

            if (useToggle == 0)
            {
                Projectile.NewProjectile(
                    source, position, velocity, projType,
                    damage, knockback, Player.whoAmI
                );
            }
            else
            {
                float angle = MathHelper.ToRadians(5f);

                Projectile.NewProjectile(
                    source, position, velocity.RotatedBy(angle), projType,
                    damage, knockback, Player.whoAmI
                );

                Projectile.NewProjectile(
                    source, position, velocity.RotatedBy(-angle), projType,
                    damage, knockback, Player.whoAmI
                );
            }

            SoundEngine.PlaySound(SoundID.Item17, position);

            useToggle = 1 - useToggle;
        }
    }
}