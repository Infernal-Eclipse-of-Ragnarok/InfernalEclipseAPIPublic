using System.Collections.Generic;
using System.Reflection;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using Terraria.ModLoader;

namespace InfernalEclipseAPI.Core.Systems.Hooks.ILItemChanges.ThoriumItemHooks
{
    // WH
    public class ScytheGlowmaskPostDrawIL : ModSystem
    {
        private readonly List<ILHook> postDrawHooks = new();

        private static readonly string[] ProjectileNames =
        {
            "ThoriumMod.Projectiles.Scythe.MoltenThresherPro",
            "ThoriumMod.Projectiles.Scythe.TitanScythePro",
            "ThoriumMod.Projectiles.Scythe.TrueFallingTwilightPro",
            "ThoriumMod.Projectiles.Scythe.TrueBloodHarvestPro",
            "ThoriumMod.Projectiles.Scythe.TerraScythePro",
            "ThoriumMod.Projectiles.Scythe.MorningDewPro",
            "ThoriumMod.Projectiles.Scythe.BoneBatonPro",
        };

        public override void Load()
        {
            // Only run if Thorium is loaded
            if (!ModLoader.TryGetMod("ThoriumMod", out Mod thorium) ||
                ModLoader.TryGetMod("WHummusMultiModBalancing", out _))
                return;

            foreach (string projectileName in ProjectileNames)
            {
                var projType = thorium.Code?.GetType(projectileName);
                if (projType == null)
                    continue;

                // Get the PostDraw method (instance, any visibility)
                var method = projType.GetMethod(
                    "PostDraw",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
                );

                if (method == null)
                    continue;

                // Prevent the original PostDraw from running
                ILHook hook = new(method, il =>
                {
                    var c = new ILCursor(il);
                    c.Goto(0);
                    c.Emit(OpCodes.Ret);
                });

                postDrawHooks.Add(hook);
            }
        }

        public override void Unload()
        {
            foreach (ILHook hook in postDrawHooks)
                hook?.Dispose();

            postDrawHooks.Clear();
        }
    }
}