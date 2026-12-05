using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ConsoleLib.Console;
using Qud.UI;
using XRL;
using XRL.UI;
using XRL.World;
using XRL.World.Parts;

namespace OldVersions
{
    // Peacefully handle attempts to load this with old/incompatible versions of the game or whatever

    public class SurvivalModeName
    {
        public static readonly string MOD_NAME = "{{psychalflesh|Survival Mode}}";
    }
    
    [HasCallAfterGameLoaded]
    public class SurvivalModeOldVersions : IPlayerPart
    {
        [CallAfterGameLoaded]
        public static void LoadGameCallback()
        {
            Popup.ShowFail("The " + SurvivalModeName.MOD_NAME + " mod presently only works on the Diaspora testing branch.");
        }
	}

    [PlayerMutator]
    public class SurvivalModeMyPlayerMutator : IPlayerMutator
    {
        public void mutate(GameObject player)
        {
            Popup.ShowFail("The " + SurvivalModeName.MOD_NAME + " mod presently only works on the Diaspora testing branch.");
        }
    }
}
