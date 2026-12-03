using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ConsoleLib.Console;
using Qud.UI;
using Qud.API;
using XRL;
using XRL.Core;
using XRL.UI;
using XRL.UI.Framework;
using XRL.World.Capabilities;
using XRL.World.Parts;
using static XRL.Language.Strings;
using UnityEngine;

namespace XRL.World.Parts
{
    /// <summary>
    /// Force bracelets draw more and more power the longer they are on 
    /// </summary>
    [Serializable]
    public class MODForceBraceletPowerDraw : IScribedPart
    {
        public int TurnsInUse = 0;
        public bool UsedThisTurn = false;
        public bool FirstBoot = true;
        
        public override bool WantEvent(int ID, int cascade)
        {
            return
                base.WantEvent(ID, cascade) ||
                ID == ChargeUsedEvent.ID ||
                ID == BeforeTakeActionEvent.ID                
                ;
        }

        public override bool HandleEvent(BeforeTakeActionEvent E)
        {
            // If we aren't drawing power, start cooling down
            if (UsedThisTurn)
            {
                UsedThisTurn = false;
            }
            else
            {
                if (TurnsInUse > 0)
                {
                    TurnsInUse--;
                    AdjustChargeUse(ParentObject, false);
                } else if (FirstBoot)
                {
                    AdjustChargeUse(ParentObject, false);
                    FirstBoot = false;
                } 
            }
            
            return base.HandleEvent(E);
        }
        
        public override bool HandleEvent(ChargeUsedEvent E)
        {
            // Drawing power! Heat up!
            UsedThisTurn = true;
            TurnsInUse++;
            AdjustChargeUse(ParentObject, true);
            return base.HandleEvent(E);
        }

        public void AdjustChargeUse(GameObject Object, bool HeatingUp)
        {
            var ForceEmitter = Object.GetPart<ForceEmitter>();
            if (ForceEmitter != null)
            {
                GameObject Whose = Object.Equipped ?? Object.InInventory ?? Object;
                if (Whose.IsPlayer() || Whose.IsPlayerLed())
                {
                    if (((TurnsInUse % 10) == 0) || FirstBoot)
                    {
                        var LastChargeUse = ForceEmitter.ChargeUse;
                        ForceEmitter.ChargeUse = 1000 + (TurnsInUse / 10) * 500; // 1000x10, 1500x10, 2000x10, etc 
                        if (!FirstBoot && (ForceEmitter.ChargeUse != LastChargeUse))
                        {
                            if (HeatingUp)
                            {
                                ((TurnsInUse / 10) switch
                                    {
                                        <= 1 => _T("ForceBraceletPowerDraw Heating1", "Your =object.the.name= begins to heat up as it draws more power.").Color("W"),
                                        2 => _T("ForceBraceletPowerDraw Heating2", "Your =object.the.name= whirs as it gets hotter.").Color("O"),
                                        3 => _T("ForceBraceletPowerDraw Heating3", "Your =object.the.name= strains as it gets even hotter.").Color("r"),
                                        4 => _T("ForceBraceletPowerDraw Heating4", "Your =object.the.name= sputters and glows bright orange.").Color("o"),
                                        _ => _T("ForceBraceletPowerDraw Heating5", "Your =object.the.name= screams and glows with heat as it strains to draw power.").Color("R"),
                                    })
                                    .SetSubject(The.Player)
                                    .SetObject(Object)
                                    .EmitMessage();
                            }
                            else
                            {
                                ((TurnsInUse / 10) switch
                                    {
                                        <= 0 => _T("ForceBraceletPowerDraw Cooling0", "Your =object.the.name= cools off.").Color("c"),
                                        1 => _T("ForceBraceletPowerDraw Cooling1", "Your =object.the.name= cools a bit.").Color("W"),
                                        2 => _T("ForceBraceletPowerDraw Cooling2", "Your =object.the.name= cools a bit.").Color("O"),
                                        3 => _T("ForceBraceletPowerDraw Cooling3", "Your =object.the.name= cools a bit.").Color("r"),
                                        4 => _T("ForceBraceletPowerDraw Cooling4", "Your =object.the.name= cools a bit.").Color("o"),
                                        _ => _T("ForceBraceletPowerDraw Cooling5", "Your =object.the.name= cools a bit.").Color("R"),
                                    })
                                    .SetSubject(The.Player)
                                    .SetObject(Object)
                                    .EmitMessage();
                            }
                        }
                    }
                }
                else
                {
                    ForceEmitter.ChargeUse = 500;
                }
            }
        }
    }
}