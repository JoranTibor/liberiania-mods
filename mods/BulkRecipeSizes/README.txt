Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) 1.0.2 - Eco 0.14.2.1 - server side only

WHAT IT DOES
Every recipe from Bulk Recipes now comes in three sizes. The bigger the batch, the more you save
and the higher the skill level you need, so big batches are a reward for levelling up.

 Size         Input       Output        Craft time per item   Skill level needed
 Small Bulk   10x recipe  +10% (11)     1.25x                 normal recipe level + 2
 Medium Bulk  25x recipe  +20% (30)     1.25x                 halfway between Small and 7
 Large Bulk   50x recipe  +30% (65)     1.25x                 7 (mastery)
 Example Iron Gear (Mechanics 1): Small at Mechanics 3, Medium at 5, Large at 7.

Bulk Recipes' own recipe for an item becomes the size that matches its old tier
(Tiny Bulk -> Small Bulk, Small Bulk -> Medium Bulk, Bulk -> Large Bulk): this add-on renames it
and sets its skill level when the server starts. The two missing sizes are added as new recipes
(1,074 new recipes, generated from Bulk Recipes 14.0.3_0.1.20).

INSTALL (needs Bulk Recipes by GadgetPapa: https://mod.io/g/eco/m/bulk-recipes)
1. Stop the server.
2. Copy Mods/UserCode/BulkRecipeSizes into your server's Mods/UserCode/.
3. Set the amounts in Bulk Recipes' BulkSettings.cs (Mods/UserCode/GadgetPaPa/BulkRecipes/BulkSettings.cs)
   so the original recipes match their new size:
        TinyBulkMultiplier  = 10f;  TinyBulkOutput  = 1.1001f;  TinyBulkCraft  = 1.375f;
        SmallBulkMultiplier = 25f;  SmallBulkOutput = 1.2001f;  SmallBulkCraft = 1.5f;
        BulkMultiplier      = 50f;  BulkOutput      = 1.3001f;  BulkCraft      = 1.625f;
   (The new recipes use the same values from BulkRecipeSizes.cs; change both together if you want
   other amounts.)
4. Start the server. The log shows "[BulkRecipeSizes] 543 Bulk Recipes recipes set to their size".

NOTES
- Five Bulk Recipes recipes mix two tiers in one recipe (e.g. Processed Camas Paste); they are left
  as they are.
- After an update of Bulk Recipes with new or renamed recipes, wait for an update of this add-on.
- Remove: delete the BulkRecipeSizes folder and set BulkSettings.cs back.

CREDITS
All bulk recipes are by GadgetPapa (Bulk Recipes); recipe data by Strange Loop Games. This add-on
only adds sizes. Made by JoranTibor for Liberiania [Sv Liber]. MIT licence (LICENSE.txt).

CHANGELOG
1.0.2 (23 November 2026): no duplicate recipe names any more. Lv2/Lv3 recipes (Flax Seed, Lubricant, Rugs, Garden Gravel, Zen Garden) and Processed Wax now show their level or name in every size; 12 duplicate sizes removed (Cellulose Fiber, Iron Gear, Waterwheel, Windmill had two full sets); duplicate internal recipe names fixed; Zen Garden sizes use their own recipe type. Work orders for a removed size are cancelled by Eco at the next start and the ingredients go back to the owner.
1.0.1 (19 November 2026): fix - the original Bulk Recipes recipes were not renamed and kept their old skill level (Eco only allows cached skill attributes); now the level is set on the existing attribute.
1.0.0 (19 November 2026): first release.
