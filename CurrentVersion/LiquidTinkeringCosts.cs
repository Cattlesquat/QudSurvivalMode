using System;
using System.Collections;
using System.Collections.Generic;
using HarmonyLib;
using XRL;
using XRL.Core;
using XRL.UI;
using XRL.UI.Framework;
using XRL.World;
using XRL.World.Capabilities;
using XRL.World.Parts;
using XRL.World.Tinkering;
using XRL.World.Effects;
using XRL.Liquids;
using UnityEngine;

namespace XRL.World
{
    public partial class MODSurvivalModeSystem : IGameSystem
    {
        /// <summary>
        /// Though this could be done in XML it would be a zillion teeny irritating spread out patches, AND it wouldn't update games-in-progress.
        /// </summary>
        public void AddLiquidTinkeringCosts()
        {
            // Tinkering 1 Items
            PatchRecipe("AcidGasGrenade1", LiquidID.Acid, 1);
            PatchRecipe("AcidGasGrenade2", LiquidID.Acid, 5);
            PatchRecipe("AcidGasGrenade3", LiquidID.Acid, 10);
            PatchRecipe("Chem Cell", LiquidID.Acid, 2);
            PatchRecipe("ColdGrenade1", LiquidID.Convalessence, 1);
            PatchRecipe("ColdGrenade2", LiquidID.Convalessence, 5);
            PatchRecipe("ColdGrenade3", LiquidID.Convalessence, 10);
            PatchRecipe("Combustion Cell", LiquidID.Salt, 10);
            PatchRecipe("DefoliantGrenade1", LiquidID.Sap, 1);
            PatchRecipe("DefoliantGrenade2", LiquidID.Sap, 5);
            PatchRecipe("DefoliantGrenade3", LiquidID.Sap, 10);
            PatchRecipe("EMPGrenade1", LiquidID.Water, 10);
            PatchRecipe("EMPGrenade2", LiquidID.Water, 20);
            PatchRecipe("EMPGrenade3", LiquidID.Water, 40);
            //PatchRecipe("Fidget Cell", LiquidID.Acid, 1);
            PatchRecipe("FireSupportGrenade1", LiquidID.Oil, 1);
            PatchRecipe("FireSupportGrenade2", LiquidID.Oil, 5);
            PatchRecipe("FireSupportGrenade3", LiquidID.Oil, 10);
            PatchRecipe("FlashbangGrenade1", LiquidID.Water, 5);
            PatchRecipe("FlashbangGrenade2", LiquidID.Water, 10);
            PatchRecipe("FlashbangGrenade3", LiquidID.Water, 15);
            PatchRecipe("FungicideGrenade1", LiquidID.Sap, 1);
            PatchRecipe("FungicideGrenade2", LiquidID.Sap, 5);
            PatchRecipe("FungicideGrenade3", LiquidID.Sap, 10);
            PatchRecipe("GravityGrenade1", LiquidID.Convalessence, 1);
            PatchRecipe("GravityGrenade2", LiquidID.Convalessence, 5);
            PatchRecipe("GravityGrenade3", LiquidID.Convalessence, 10);
            PatchRecipe("HE Missile", LiquidID.Lava, 1);
            PatchRecipe("HeatGrenade1", LiquidID.Asphalt, 1);
            PatchRecipe("HeatGrenade2", LiquidID.Asphalt, 5);
            PatchRecipe("HeatGrenade3", LiquidID.Lava, 1);
            PatchRecipe("HEGrenade1", LiquidID.Acid, 1);
            PatchRecipe("HEGrenade2", LiquidID.Acid, 5);
            PatchRecipe("HEGrenade3", LiquidID.Acid, 10);
            PatchRecipe("Lead Slug", LiquidID.Salt, 2);
            PatchRecipe("Lead-Acid Cell", LiquidID.Salt, 10);
            //PatchRecipe("Magnetized Boots");
            PatchRecipe("Mirrorshades", LiquidID.Gel, 2);
            PatchRecipe("Nanopneumatic Jackhammer", LiquidID.Oil, 20);
            PatchRecipe("Night-vision Goggles", LiquidID.Acid, 10);
            PatchRecipe("NormalityGasGrenade1", LiquidID.ProteanGunk, 1);
            PatchRecipe("NormalityGasGrenade2", LiquidID.ProteanGunk, 5);
            PatchRecipe("NormalityGasGrenade3", LiquidID.ProteanGunk, 10);
            PatchRecipe("PhaseGrenade1", LiquidID.ProteanGunk, 1);
            //PatchRecipe("PhaseGrenade2", LiquidID.ProteanGunk, 5);
            //PatchRecipe("PhaseGrenade3", LiquidID.ProteanGunk, 10);
            PatchRecipe("PoisonGasGrenade1", LiquidID.Putrescence, 1);
            PatchRecipe("PoisonGasGrenade2", LiquidID.Putrescence, 5);
            PatchRecipe("PoisonGasGrenade3", LiquidID.Putrescence, 10);
            PatchRecipe("Semi-Automatic Pistol", LiquidID.Oil, 10);
            PatchRecipe("Shotgun Shell", LiquidID.Salt, 10);
            PatchRecipe("SleepGasGrenade1", LiquidID.Gel, 1);
            PatchRecipe("SleepGasGrenade2", LiquidID.Gel, 5);
            PatchRecipe("SleepGasGrenade3", LiquidID.Gel, 10);
            PatchRecipe("Solar Cell", LiquidID.Salt, 10);
            PatchRecipe("StasisGrenade1", LiquidID.WarmStatic, 1);
            PatchRecipe("StasisGrenade2", LiquidID.WarmStatic, 1);
            PatchRecipe("StasisGrenade3", LiquidID.WarmStatic, 1);
            PatchRecipe("Stun Rod", LiquidID.Acid, 10);
            PatchRecipe("StunGasGrenade1", LiquidID.Slime, 1);
            PatchRecipe("StunGasGrenade2", LiquidID.Slime, 5);
            PatchRecipe("StunGasGrenade3", LiquidID.Slime, 10);
            PatchRecipe("SunderGrenade1", LiquidID.Goo, 1);
            PatchRecipe("SunderGrenade2", LiquidID.Goo, 5);
            PatchRecipe("SunderGrenade3", LiquidID.Goo, 10);
            //PatchRecipe("TimeDilationGrenade1", LiquidID.);
            
            
            

            // Tinkering 1 Mods
            PatchRecipe("Slender", LiquidID.Acid, 5);            
            PatchRecipe("Willowy", LiquidID.Acid, 30);            
            PatchRecipe("Counterweighted", LiquidID.Wax, 20);
            PatchRecipe("Masterwork", LiquidID.Blood, 25);
            PatchRecipe("Airfoil", LiquidID.Gel, 5);
            PatchRecipe("Scoped", LiquidID.Oil, 40);
            PatchRecipe("Sharp", LiquidID.Water, 50);
            PatchRecipe("Cleated", LiquidID.Sap, 10);
            PatchRecipe("Lacquered", LiquidID.Sap, 10);
            PatchRecipe("Sturdy", LiquidID.Water, 50);
            PatchRecipe("HighCapacity", LiquidID.Acid, 10);
            //PatchRecipe("Padded");
            //PatchRecipe("Metered");
            PatchRecipe("Scaled", LiquidID.Sap, 5);
            PatchRecipe("SpringLoaded", LiquidID.Water, 20);
            PatchRecipe("Flexiweaved", LiquidID.Water, 30);
            PatchRecipe("Lanterned", LiquidID.Oil, 5);
            PatchRecipe("DrumLoaded", LiquidID.Oil, 40);
            PatchRecipe("Freezing", LiquidID.Convalessence, 10);
            PatchRecipe("Flaming", LiquidID.Lava, 1);
            PatchRecipe("Electrified", LiquidID.Acid, 10);
            PatchRecipe("Polarized", LiquidID.Acid, 10);
            PatchRecipe("Wooly", LiquidID.Water, 10);
            PatchRecipe("Filters", LiquidID.Oil, 10);
            PatchRecipe("Reinforced", LiquidID.Water, 50);
            PatchRecipe("Feathered", LiquidID.Sap, 5);
            //PatchRecipe("Recycling");
            PatchRecipe("TwoFaced", LiquidID.Sap, 30);
            PatchRecipe("SixFingered", LiquidID.Cloning, 1);
            PatchRecipe("Nav", LiquidID.Water, 20);
            PatchRecipe("Serrated", LiquidID.Acid, 50);
            PatchRecipe("Spiked", LiquidID.Water, 10);
            PatchRecipe("SereneVisage", LiquidID.Honey, 10);
            PatchRecipe("TerrifyingVisage", LiquidID.Ooze, 10);
            PatchRecipe("Gesticulating", LiquidID.Oil, 20);
            PatchRecipe("LiquidCooled", LiquidID.Gel, 20);
            
            // Tinkering 2 Mods
            PatchRecipe("Jacked", LiquidID.Acid, 20);
            PatchRecipe("Jacked", LiquidID.Convalessence, 20);
            PatchRecipe("RadioPowered", LiquidID.Acid, 20);
            //PatchRecipe("Refractive");
            //PatchRecipe("Hardened"); // Electromagnetically Hardened
            PatchRecipe("Overloaded", LiquidID.Lava, 5);
            PatchRecipe("Nulling", LiquidID.ProteanGunk, 10);
            PatchRecipe("PhaseConjugate", LiquidID.WarmStatic, 1);
            PatchRecipe("PhaseHarmonic", LiquidID.WarmStatic, 1);
            PatchRecipe("CoProcessor", LiquidID.BrainBrine, 1);
            PatchRecipe("Beamsplitter", LiquidID.Wax, 20);
            PatchRecipe("Displacer", LiquidID.ProteanGunk, 10);
            
            // Tinkering 3 Mods
            PatchRecipe("Morphogenetic", LiquidID.Cloning, 1);
            PatchRecipe("Nanon", LiquidID.WarmStatic, 1);
            PatchRecipe("Suspensor", LiquidID.Acid, 50);
        }

        /// <summary>
        /// Patch a liquid in to both the main list *and* the known recipes list (the latter of which seems to control recipes that have been filled into it)
        /// </summary>
        public void PatchRecipe(string Blueprint, string LiquidID, int amount)
        {
            var Recipe = FindRecipeByBlueprint(Blueprint);
            if (Recipe == null)
            {
                Messages.MessageQueue.AddPlayerMessage($"{{{{R|[SURVIVAL MODE]] No recipe found for: {Blueprint}}}}}");
            }

            if (Recipe.LiquidsRequired == null)
            {
                Recipe.LiquidsRequired = new Dictionary<string, int>();
            }
            
            Recipe.LiquidsRequired[LiquidID] = amount;

            var KnownRecipe = FindKnownRecipeByBlueprint(Blueprint);
            if (KnownRecipe != null)
            {
                if (KnownRecipe.LiquidsRequired == null)
                {
                    KnownRecipe.LiquidsRequired = new Dictionary<string, int>();
                }
            
                KnownRecipe.LiquidsRequired[LiquidID] = amount;
            }
        } 

        public TinkerData FindRecipeByBlueprint(string Blueprint)
        {
            return FindRecipeByBlueprintAndList(Blueprint, TinkerData.TinkerRecipes);
        }
        
        public TinkerData FindKnownRecipeByBlueprint(string Blueprint)
        {
            return FindRecipeByBlueprintAndList(Blueprint, TinkerData.KnownRecipes);
        }

        /// <summary>
        /// The main blueprint patterns are either:
        /// (1) Just the name for a buildable
        /// (2) [Mod]Mod + the name for a mod 
        /// </summary>
        public TinkerData FindRecipeByBlueprintAndList(string Blueprint, List<TinkerData> Recipes)
        {
            foreach (var Recipe in Recipes) {
                if (Recipe.Blueprint == Blueprint) return Recipe;
            }
            
            foreach (var Recipe in Recipes)
            {
                if (!Recipe.Blueprint.StartsWith(TinkerData.MOD_BLUEPRINT_PREFIX)) continue;
                if (Recipe.Blueprint.Substring(TinkerData.MOD_BLUEPRINT_PREFIX.Length + "Mod".Length) == Blueprint) return Recipe;
            }

            return null;
        }
    }
}