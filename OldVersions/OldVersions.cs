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
    [HasCallAfterGameLoaded]
    public class SurvivalModeOldVersions : IPlayerPart
    {
        public static readonly string MOD_NAME = "{{psychalflesh|Survival Mode}}";

        [CallAfterGameLoaded]
        public static void LoadGameCallback()
        {
            XRL.UI.Popup.ShowFail("The " + MOD_NAME + " mod presently only works on the Diaspora testing branch.");
        }
	}

    [PlayerMutator]
    public class SurvivalModeMyPlayerMutator : IPlayerMutator
    {
        public static readonly string MOD_NAME = "{{psychalflesh|Survival Mode}}";

        public void mutate(GameObject player)
        {
            XRL.UI.Popup.ShowFail("The " + MOD_NAME + " mod presently only works on the Diaspora testing branch.");
        }
    }
}
