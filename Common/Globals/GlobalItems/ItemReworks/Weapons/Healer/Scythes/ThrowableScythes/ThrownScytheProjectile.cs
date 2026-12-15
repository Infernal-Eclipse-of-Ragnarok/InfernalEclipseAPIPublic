using System.Collections.Generic;
using InfernalEclipseAPI.Common.Projectiles;
using InfernalEclipseAPI.Core.Utils;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using ThoriumMod;
using ThoriumMod.Projectiles.Scythe;

namespace InfernalEclipseAPI.Common.Globals.GlobalItems.ItemReworks.Weapons.Healer.Scythes.ThrowableScythes
{
    [ExtendsFromMod("ThoriumMod")]
    public class ThrownScytheProjectile : GlobalProjectile
    {
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation)
        {
            List<ModItem> throwableScythes = new();

            if (ModLoader.TryGetMod("ThoriumMod", out Mod thorium))
            {
                if (entity.type == thorium.Find<ModProjectile>("BatScythePro").Type) return true;
                //if (entity.type == thorium.Find<ModProjectile>("TitanScythePro").Type) return true;
                if (entity.type == thorium.Find<ModProjectile>("IceShaverPro").Type) return true;
                if (entity.type == thorium.Find<ModProjectile>("DownwardSpiralPro").Type) return true;
                if (entity.type == thorium.Find<ModProjectile>("TheBlenderPro").Type) return true;
                if (entity.type == thorium.Find<ModProjectile>("FallingTwilightPro").Type) return true;
                if (entity.type == thorium.Find<ModProjectile>("BloodHarvestPro").Type) return true;

                if (entity.type == thorium.Find<ModProjectile>("BoneReaperPro").Type) return true;
                if (entity.type == thorium.Find<ModProjectile>("LustrousBatonPro").Type) return true;
                if (entity.type == thorium.Find<ModProjectile>("TrueFallingTwilightPro").Type) return true;
                if (entity.type == thorium.Find<ModProjectile>("TrueBloodHarvestPro").Type) return true;
                if (entity.type == thorium.Find<ModProjectile>("MorningDewPro").Type) return true;
                if (entity.type == thorium.Find<ModProjectile>("TerraScythePro").Type) return true;
                if (entity.type == thorium.Find<ModProjectile>("ChristmasCheerPro").Type) return true;
                if (entity.type == thorium.Find<ModProjectile>("DreadTearerPro").Type) return true;
                if (entity.type == thorium.Find<ModProjectile>("TheBlackScythePro").Type) return true;
            }

            if (ModLoader.TryGetMod("RagnarokMod", out Mod ragnarok))
            {
                //if (entity.type == ragnarok.Find<ModProjectile>("ProfanedScythePro").Type) return true;
                //if (entity.type == ragnarok.Find<ModProjectile>("ScoriaDualscythePro").Type) return true;
            }

            if (ModLoader.TryGetMod("Consolaria", out Mod consolaria))
            {
                if (entity.type == consolaria.Find<ModProjectile>("ScytheFantasma_Use").Type) return true;
            }

            if (ModLoader.TryGetMod("CalamityBardHealer", out Mod calbardhealer))
            {
                if (entity.type == calbardhealer.Find<ModProjectile>("HyphaeBaton").Type) return true;
            }

            foreach (var item in throwableScythes)
            {
                if (item != null && entity.type == item.Type)
                    return true;
            }
            return false;
        }

        public override bool InstancePerEntity => true;

        public float rotationSpeed; // Base rotation speed
        public int scytheCount;
        public int dustCount;
        public int dustType;
        public Vector2 dustOffset = Vector2.Zero;

        public Vector2 DustCenterBase;

        public Vector2 DustCenter => DustCenterBase + dustOffset;

        private float thrownTimer;

        public override bool PreAI(Projectile projectile)
        {
            if (projectile.ModProjectile is ScythePro scythePro)
            {
                rotationSpeed = scythePro.rotationSpeed;

                if (ModLoader.TryGetMod("ThoriumMod", out Mod thorium))
                {
                    if (projectile.type == thorium.Find<ModProjectile>("IceShaverPro").Type)
                    {
                        scythePro.dustType = DustID.Frost;
                    }
                }
            }

            if (projectile.ai[0] != 0f) // Thrown mode
            {
                if (projectile.TryGetGlobalProjectile(out ProjectileBalanceChanges scaler))
                    scaler.EnsureScaled(projectile);

                Player player = Main.player[projectile.owner];
                player.heldProj = projectile.whoAmI;

                // Face the correct way based on aim
                player.ChangeDir(projectile.velocity.X < 0f ? 1 : -1);
                projectile.spriteDirection = player.direction;

                // Spin faster while thrown
                projectile.rotation += rotationSpeed * projectile.spriteDirection * 2.5f;

                // Keep projectile alive for full ai[1] duration
                float throwDuration = projectile.ai[1] * 2f;

                // Keep projectile alive for the full doubled throw duration
                if (throwDuration - thrownTimer > projectile.timeLeft)
                    projectile.timeLeft++;

                float attackTime = ++thrownTimer / throwDuration;

                float v = projectile.velocity.Length();

                // keep width the same, make it taller
                float widthScale = GetCustomWidth(projectile);  // horizontal radius
                float heightScale = GetCustomHeight(projectile); // vertical radius

                Vector2 orbit = Vector2.UnitX.RotatedBy(attackTime * MathHelper.TwoPi);

                // X = width, Y = height (respect ai[0] if you want vertical to scale with your throw factor)
                orbit *= new Vector2(
                    v * widthScale,
                    v * heightScale * Math.Max(projectile.ai[0], 0.001f) * projectile.spriteDirection
                );

                orbit = orbit.RotatedBy(projectile.velocity.ToRotation());
                projectile.Center = player.MountedCenter + orbit - projectile.velocity;

                // Play sound when rotation loops
                if (projectile.rotation > Math.PI)
                {
                    SoundEngine.PlaySound(SoundID.Item1, projectile.Center);
                    projectile.rotation -= MathHelper.TwoPi;
                }
                else if (projectile.rotation < -Math.PI)
                {
                    SoundEngine.PlaySound(SoundID.Item1, projectile.Center);
                    projectile.rotation += MathHelper.TwoPi;
                }

                if (projectile.ModProjectile is ScythePro thrownScythe)
                {
                    projectile.direction = projectile.spriteDirection;
                    SpawnDust(projectile, thrownScythe);
                }

                //Terra Scythe specifically
                if (ModLoader.TryGetMod("ThoriumMod", out Mod thorium) && projectile.type == thorium.Find<ModProjectile>("TerraScythePro").Type)
                {
                    projectile.localAI[1]++;

                    if (projectile.localAI[1] >= 24f)
                    {
                        NPC target = InfernalUtilities.FindNearestNPC(projectile.Center, 750f);

                        if (target != null)
                        {
                            Vector2 vector = target.Center - projectile.Center;

                            float speed = 12f;
                            float mag = vector.Length();

                            if (mag > speed)
                            {
                                vector *= speed / mag;
                            }

                            for (int u = 0; u < 10; u++)
                            {
                                int dust = Dust.NewDust(
                                    projectile.position,
                                    projectile.width,
                                    projectile.height,
                                    DustID.Terra,
                                    Main.rand.NextFloat(-5, 5),
                                    Main.rand.NextFloat(-5, 5)
                                );

                                Main.dust[dust].noGravity = true;
                            }

                            if (projectile.owner == Main.myPlayer)
                            {
                                Projectile.NewProjectile(
                                    projectile.GetSource_FromThis(),
                                    projectile.Center,
                                    vector + new Vector2(0, Main.rand.NextFloat(-1.25f, 1.25f)),
                                    ModContent.ProjectileType<ZTerraScythePro>(),
                                    (int)(projectile.damage * 0.75f),
                                    1f,
                                    projectile.owner
                                );
                            }
                        }

                        projectile.localAI[1] = 0f;
                    }
                }

                //Christmas Cheer specifically
                if (ModLoader.TryGetMod("ThoriumMod", out Mod thorium2) && projectile.type == thorium2.Find<ModProjectile>("ChristmasCheerPro").Type)
                {
                    projectile.localAI[1]++;

                    if (projectile.localAI[1] >= 8f)
                    {
                        for (int i = 0; i < 2; i++)
                        {
                            Vector2 vector = projectile.Center;

                            float speed = 12f;

                            float randomAngle = Main.rand.NextFloat(0f, MathHelper.TwoPi);

                            Vector2 baseDirection = -Vector2.UnitY;
                            Vector2 randomVelocity = randomAngle.ToRotationVector2() * speed;

                            if (projectile.owner == Main.myPlayer)
                            {
                                int proj = Projectile.NewProjectile(
                                    projectile.GetSource_FromThis(),
                                    projectile.Center,
                                    randomVelocity,
                                    ProjectileID.PineNeedleFriendly,
                                    (int)(projectile.damage * 0.25f),
                                    1f,
                                    projectile.owner
                                );

                                if (proj >= 0 && Main.projectile.IndexInRange(proj))
                                {
                                    Main.projectile[proj].DamageType = ThoriumDamageBase<HealerDamage>.Instance;
                                }
                            }
                        }

                        projectile.localAI[1] = 0f;
                    }
                }

                return false; // Skip normal scythe AI
            }

            return true; // Normal scythe AI for left-click swing
        }

        private float GetCustomWidth(Projectile projectile)
        {
            //thorium ones can be added here without checking for the mod being loaded
            if (ModLoader.TryGetMod("ThoriumMod", out Mod thorium))
            {
                //if (projectile.type == thorium.Find<ModProjectile>("TitanScythePro").Type) return 1.2f;
                //if (projectile.type == thorium.Find<ModProjectile>("BatScythePro").Type) return 1.1f;
            }

            if (ModLoader.TryGetMod("RagnarokMod", out Mod ragnarok))
            {
                //add custom for ragnarok widths here
            }
            return 1.15f; //default
        }

        private float GetCustomHeight(Projectile projectile)
        {
            //thorium ones can be added here
            if (ModLoader.TryGetMod("ThoriumMod", out Mod thorium))
            {
                if (projectile.type == thorium.Find<ModProjectile>("BoneReaperPro").Type) return 0.75f;

                if (projectile.type == thorium.Find<ModProjectile>("BatScythePro").Type) return 1.25f;
                if (projectile.type == thorium.Find<ModProjectile>("MorningDewPro").Type) return 1.15f;
                if (projectile.type == thorium.Find<ModProjectile>("ChristmasCheerPro").Type) return 1.00f;
            }
            if (ModLoader.TryGetMod("Consolaria", out Mod consolaria))
            {
                if (projectile.type == consolaria.Find<ModProjectile>("ScytheFantasma_Use").Type) return 1.0f;
            }
            return 1.5f; //default
        }

        private void SpawnDust(Projectile projectile, ScythePro scythePro)
        {
            int primaryDustType = scythePro.dustType;

            // Ice Shaver custom dust
            if (ModLoader.TryGetMod("ThoriumMod", out Mod thorium) &&
                projectile.type == thorium.Find<ModProjectile>("IceShaverPro").Type)
            {
                primaryDustType = DustID.Frost;
            }

            if (primaryDustType <= -1)
                return;

            int num = 20;
            float num2 = projectile.Size.X * 0.9f;
            float num3 = 10f;

            for (int i = 0; i < 1; i++)
            {
                Vector2 direction = Utils.NextVector2Unit(Main.rand, 0f, MathHelper.TwoPi);

                float num4 = (float)i / (float)(num - 1);
                num4 = Utils.Remap(num4, 0f, 1f, 0.6f, 1f, true);

                float num5 = num4 * num2;

                Vector2 offset = direction * num5;
                Vector2 dustPosition = projectile.Center + offset;

                Vector2 perpendicular = Utils.RotatedBy(
                    direction,
                    MathHelper.PiOver2 + 0.3f * projectile.direction,
                    default
                ) * projectile.direction;

                float num6 = num3 * Utils.NextFloat(Main.rand, 0.7f, 1.1f) * num4;
                Vector2 dustVelocity = perpendicular * num6;

                // Secondary dust
                if (scythePro.dustType2 != -1 && Utils.NextBool(Main.rand))
                {
                    Dust secondaryDust = Dust.NewDustPerfect(
                        dustPosition,
                        scythePro.dustType2,
                        dustVelocity,
                        scythePro.dustAlpha2,
                        new Color(255, 255, 255),
                        scythePro.dustScale2
                    );

                    secondaryDust.noGravity = scythePro.dustNoGravity2;
                    secondaryDust.noLightEmittence = scythePro.dustNoLight2;
                }

                // Primary dust
                Dust primaryDust = Dust.NewDustPerfect(
                    dustPosition,
                    primaryDustType,
                    dustVelocity,
                    scythePro.dustAlpha,
                    new Color(255, 255, 255),
                    scythePro.dustScale
                );

                primaryDust.noGravity = scythePro.dustNoGravity;
                primaryDust.noLightEmittence = scythePro.dustNoLight;
            }
        }
        public void ModifyDust(Projectile projectile, Dust dust, Vector2 position, int scytheIndex)
        {
            if (projectile.ModProjectile is ScythePro scythePro)
            {
                //scythePro.ModifyDust(dust, position, scytheIndex);
            }
        }   
    }
}
