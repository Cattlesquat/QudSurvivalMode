using XRL;
using XRL.UI;
using XRL.World;

// Peacefully handle attempts to load this with old/incompatible versions of the game or whatever
namespace Cattlesquat.SurvivalMode 
{
    [HasCallAfterGameLoaded]
    [PlayerMutator]
    public class OldVersionWarning : IPlayerMutator
    {
        static readonly string MOD_NAME = "{{psychalflesh|Survival Mode}}";
        static void Fail() => Popup.ShowFail($"The {MOD_NAME} mod only works with the Diaspora DLC 'Early Access' branch.");

        [CallAfterGameLoaded]
        public static void LoadGameCallback() => Fail();

        public void mutate(GameObject player) => Fail();
    }
}
