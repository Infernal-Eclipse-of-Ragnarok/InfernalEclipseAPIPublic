using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod;

namespace InfernalEclipseAPI.Common.Globals.GlobalItems.ItemReworks.Weapons.Healer.Scythes
{
    [JITWhenModsEnabled("ThoriumMod")]
    [ExtendsFromMod("ThoriumMod")]
    public class AquaiteScytheProjectiles : GlobalItem
    {
        public override bool InstancePerEntity => true;

        public override void SetDefaults(Item item)
        {
            if (item.type == ModContent.ItemType<ThoriumMod.Items.HealerItems.AquaiteScythe>())
            {
                item.shootSpeed = 10f;
            }
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            return base.Shoot(item, player, source, position, velocity, type, damage, knockback);
        }
    }

    [JITWhenModsEnabled("ThoriumMod")]
    [ExtendsFromMod("ThoriumMod")]
    public class AquaiteScythePlayer : ModPlayer
    {
        private int fireTimer;

        public override void PostUpdate()
        {
            Item item = Player.HeldItem;

            if (item.type != ModContent.ItemType<ThoriumMod.Items.HealerItems.AquaiteScythe>() || !Player.channel || Player.noItems || Player.CCed)
            {
                fireTimer = item.useTime;
                return;
            }

            if (++fireTimer < item.useTime)
                return;

            fireTimer = 0;

            FireDroplets(item);
        }

        private void FireDroplets(Item item)
        {
            if (!ModLoader.TryGetMod("CalamityMod", out Mod calamity))
                return;

            int projType = calamity.Find<ModProjectile>("AquaSigilWaterdroplet")?.Type ?? -1;

            if (projType < 0)
                return;

            Vector2 spawnPosition = Player.Center;
            int damage = Player.GetWeaponDamage(item);
            float knockback = Player.GetWeaponKnockback(item);

            IEntitySource source = Player.GetSource_ItemUse(item);

            for (int i = 0; i < 5; i++)
            {
                float randomSpeed = Main.rand.NextFloat(7.5f, 12.5f);
                float randomAngle = Main.rand.NextFloat(-MathHelper.PiOver2, MathHelper.PiOver2);

                Vector2 baseDirection = -Vector2.UnitY;
                Vector2 randomVelocity = baseDirection.RotatedBy(randomAngle) * randomSpeed;

                Projectile proj = Projectile.NewProjectileDirect(
                    source,
                    spawnPosition,
                    randomVelocity,
                    projType,
                    damage,
                    knockback,
                    Player.whoAmI
                );

                proj.DamageType = ThoriumDamageBase<HealerDamage>.Instance;
                proj.friendly = true;
                proj.ai[1] = 7777f;
                proj.penetrate = 2;
                proj.usesLocalNPCImmunity = true;
                proj.localNPCHitCooldown = 40;
                proj.usesIDStaticNPCImmunity = false;
            }

            SoundEngine.PlaySound(SoundID.Item21, spawnPosition);
        }
    }

    [ExtendsFromMod("ThoriumMod")]
    public class AquaSigilWaterdropletGlobal : GlobalProjectile
    {
        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!ModLoader.TryGetMod("CalamityMod", out Mod calamity))
                return;

            int dropletType = calamity.Find<ModProjectile>("AquaSigilWaterdroplet")?.Type ?? -1;

            if (projectile.type == dropletType && projectile.ai[1] == 7777f)
            {
                int riptideType = calamity.Find<ModBuff>("RiptideDebuff")?.Type ?? -1;

                if (riptideType != -1)
                    target.AddBuff(riptideType, 120);
            }
        }
    }
}