// TasteBuds Cleanup 1.0.0 for Eco 0.14.2.1 (by JoranTibor, Liberiania)
// Fixes a server-side crash loop: when a mod changes an item that was food into a non-food item (for example a durable
// item), players who once tasted it keep that item type in their taste profile (Stomach.TasteBuds). Every tick,
// Cravings.CravableFoods() then fails inside Stomach.Tick()/User.Tick() and the log fills with exceptions.
// This mod removes taste entries that are no longer a FoodItem: at startup, two minutes after startup (when all player
// data is loaded) and whenever a player logs in. Real food entries are never touched.
// Admin command: /tasteBudsCleanup runs the cleanup for every player on demand.
// Server-side only (UserCode), no client download, works on a running world. Remove the folder to uninstall.
// Live on Liberiania since 18-09-2026 (fixed a crash caused by a Beekeeping mod update that turned Queen Bee into a durable item).
namespace TasteBudsCleanup
{
    using System;
    using System.Collections;
    using System.Linq;
    using System.Reflection;
    using System.Threading.Tasks;
    using Eco.Core.Plugins.Interfaces;
    using Eco.Core.Utils;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Systems.Messaging.Chat.Commands;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;

    public class TasteBudsCleanupPlugin : IModKitPlugin, IInitializablePlugin, IModInit
    {
        /// <summary>Registration for Strange Loop Games' Registered Mods programme (https://wiki.play.eco/en/Registered_Mods).</summary>
        public static ModRegistration Register() => new()
        {
            ModName = "TasteBudsCleanup",
            ModDisplayName = "TasteBuds Cleanup",
            ModDescription = "Removes non-food items from player taste profiles, so a mod update that changes a food item can no longer crash player ticks.",
        };

        static TasteBudsCleanupPlugin instance;
        string status = "Not run yet";

        public string GetCategory() => Localizer.DoStr("Mods");
        public string GetStatus() => this.status;
        public override string ToString() => "TasteBuds Cleanup";

        public void Initialize(TimedTask timer)
        {
            instance = this;
            try
            {
                UserManager.OnUserLoggedIn.Add(user => Clean(user));
                CleanAll("startup");
                Task.Delay(TimeSpan.FromMinutes(2)).ContinueWith(_ => CleanAll("startup+2min"));
            }
            catch (Exception e)
            {
                this.status = "Initialize failed: " + e.Message;
                Log.WriteLine(Localizer.DoStr("[TasteBuds Cleanup] init failed: " + e.Message));
            }
        }

        internal static int CleanAll(string when)
        {
            int removed = 0;
            try
            {
                foreach (User user in UserManager.Users.ToList()) removed += Clean(user);
                if (instance != null) instance.status = when + ": " + removed + " invalid taste entries removed";
                Log.WriteLine(Localizer.DoStr("[TasteBuds Cleanup] " + when + ": " + removed + " removed."));
            }
            catch (Exception e)
            {
                if (instance != null) instance.status = when + " failed: " + e.Message;
                Log.WriteLine(Localizer.DoStr("[TasteBuds Cleanup] " + when + " failed: " + e.Message));
            }
            return removed;
        }

        static object Member(object obj, string name)
        {
            if (obj == null) return null;
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            Type type = obj.GetType();
            PropertyInfo prop = type.GetProperty(name, flags);
            if (prop != null) return prop.GetValue(obj);
            FieldInfo field = type.GetField(name, flags);
            return field != null ? field.GetValue(obj) : null;
        }

        static int Clean(User user)
        {
            try
            {
                if (user == null || user.Stomach == null) return 0;
                object tasteBuds = Member(user.Stomach, "TasteBuds");
                if (Member(tasteBuds, "FoodToTaste") is not IDictionary foodToTaste) return 0;

                var invalid = foodToTaste.Keys.OfType<Type>()
                    .Where(t => !typeof(FoodItem).IsAssignableFrom(t))
                    .ToList();

                foreach (Type type in invalid)
                {
                    foodToTaste.Remove(type);
                    Log.WriteLine(Localizer.DoStr("[TasteBuds Cleanup] Removed taste '" + type.Name + "' from " + user.Name));
                }
                return invalid.Count;
            }
            catch (Exception e)
            {
                Log.WriteLine(Localizer.DoStr("[TasteBuds Cleanup] failed for a player: " + e.Message));
                return 0;
            }
        }
    }

    [ChatCommandHandler]
    public static class TasteBudsCleanupCommands
    {
        [ChatCommand("TasteBuds Cleanup: remove non-food items from every player's taste profile now.", ChatAuthorizationLevel.Admin)]
        public static void TasteBudsCleanup(User user)
        {
            int removed = TasteBudsCleanupPlugin.CleanAll("command by " + user.Name);
            user.MsgLocStr($"TasteBuds Cleanup: {removed} invalid taste entries removed.");
        }
    }
}
