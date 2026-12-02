using System;
using XRL.World;
using XRL.World.Parts;
using XRL.World.AI;
using XRL.UI;
using UnityEngine;

namespace XRL.World.Effects
{
    /// <summary>
    /// Range limits for Domination
    /// </summary>
    [Serializable]
    [Unreplicable]
    public class MODDominationLimits : IScribedEffect
    {
        public GameObject Dominator;
        public bool WarnedHoriz = false;
        public bool WarnedVert = false;

        public static int DOMINATION_VERTICAL_LIMIT = 1;   // Levels
        public static int DOMINATION_HORIZONTAL_LIMIT = 4; // Zones

        public override int GetEffectType()
        {
            return (int)EffectType.Mental;
        }
        
        public override bool Apply(GameObject Object)
        {
            DisplayName = "";

            Dominated Dominated = Object.GetEffect<Dominated>();
            if (Dominated != null)
            {
                Dominator = Dominated.Dominator;
                Duration = Dominated.Duration;
            }

            return true;
        }
        
        public override bool WantEvent(int ID, int cascade)
        {
            return base.WantEvent(ID, cascade)
                   || ID == BeginTakeActionEvent.ID
                   || ID == EffectRemovedEvent.ID;
        }
        
        public override void Register(GameObject Object, IEventRegistrar Registrar)
        {
            Registrar.Register(BeginTakeActionEvent.ID);
            Registrar.Register(EffectRemovedEvent.ID);
            base.Register(Object, Registrar);
        }
        
        public override bool HandleEvent(BeginTakeActionEvent E)
        {
            if (!GameObject.Validate(ref Dominator))
            {
                Object.RemoveEffect(this);
            }

            Cell Cell = Object.CurrentCell;
            if ((Cell != null) && !Cell.ParentZone.IsWorldMap())
            {
                bool BreakDomination = false;
                bool WarnVert = false;
                bool WarnHoriz = false;
                
                Cell DomCell = Dominator.CurrentCell;
                if (DomCell != null)
                {
                    if (Cell.ParentZone != DomCell.ParentZone)
                    {
                        if (DomCell.ParentZone.IsWorldMap())
                        {
                            BreakDomination = true;
                        } else if (Cell.ParentZone.ZoneWorld != DomCell.ParentZone.ZoneWorld)
                        {
                            BreakDomination = true;
                        }
                        else
                        {
                            int z1 = Cell.ParentZone.GetZoneZ();
                            int z2 = DomCell.ParentZone.GetZoneZ();
                            int Floors = Math.Abs(z2 - z1);
                            if (Floors > DOMINATION_VERTICAL_LIMIT - 1)
                            {
                                WarnVert = true;
                                if (Floors > DOMINATION_VERTICAL_LIMIT) BreakDomination = true;
                            }

                            int x1 = (Cell.ParentZone.GetZonewX() * XRL.World.Definitions.Width * 80) + (Cell.ParentZone.GetZoneX() * 80) + Cell.X;
                            int y1 = (Cell.ParentZone.GetZonewY() * XRL.World.Definitions.Height * 25) + (Cell.ParentZone.GetZoneY() * 25) + Cell.Y;
                            int x2 = (DomCell.ParentZone.GetZonewX() * XRL.World.Definitions.Width * 80) + (DomCell.ParentZone.GetZoneX() * 80) + DomCell.X;
                            int y2 = (DomCell.ParentZone.GetZonewY() * XRL.World.Definitions.Height * 25) + (DomCell.ParentZone.GetZoneY() * 25) + DomCell.Y;

                            int xZones = Math.Abs(x2 - x1) / 80;
                            int yZones = Math.Abs(y2 - y1) / 25;

                            if ((xZones > DOMINATION_HORIZONTAL_LIMIT - 1) || (yZones > DOMINATION_HORIZONTAL_LIMIT - 1))
                            {
                                WarnHoriz = true;
                                if ((xZones > DOMINATION_HORIZONTAL_LIMIT) || (yZones > DOMINATION_HORIZONTAL_LIMIT)) BreakDomination = true;
                            }
                        }
                        
                        if (BreakDomination)
                        {
                            Dominated Dominated = Object.GetEffect<Dominated>();
                            if (Dominated != null)
                            {
                                Popup.Show("Your domination frays and snaps at long range.");
                                Object.RemoveEffect(Dominated);
                            }
                            else
                            {
                                Object.RemoveEffect(this);
                            }
                        }
                        else
                        {
                            if (WarnHoriz && !WarnedHoriz)
                            {
                                Messages.MessageQueue.AddPlayerMessage("You feel the strands of your domination begin to fray at long range.");
                                WarnedHoriz = true;
                            }
                            
                            if (WarnVert && !WarnedVert)
                            {
                                Messages.MessageQueue.AddPlayerMessage("You feel the strands of your domination begin to fray at its limits of depth.");
                                WarnedVert = true;
                            }

                            if (WarnedHoriz && !WarnHoriz)
                            {
                                WarnedHoriz = false;
                            }

                            if (WarnedVert && !WarnVert)
                            {
                                WarnedVert = false;
                            }
                        }
                    }
                }
            }
            return base.HandleEvent(E);
        }
        
        public override void Remove(GameObject Object)
        {
            base.Remove(Object);
        }
        
        public override bool HandleEvent(EffectRemovedEvent E)
        {
            if (E.Effect is Dominated Dominated)
            {
                Object.RemoveEffect(this);
            }
            return base.HandleEvent(E);
        }
    }
}