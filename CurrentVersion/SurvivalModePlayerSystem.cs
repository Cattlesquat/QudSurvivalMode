using System;
using System.Collections.Generic;
using HistoryKit;
using Qud.API;
using XRL.World.Parts;
using XRL.World.Skills;
using XRL.UI;
using XRL.World.Parts.Skill;
using XRL.World.Tinkering;
using XRL.World.Parts.Mutation;
using XRL.World.Encounters;
using static XRL.Language.Strings;

namespace XRL.World.Parts
{
	/// <summary>
	/// Have to sell more secrets to get same reputation
	/// Gaining a companion x2 cost
	/// Examining artifacts much harder
	/// </summary>
	[Serializable]
	public class MODSurvivalModePlayerSystem : IPlayerSystem
	{
		/// <summary># times player has restored prior game state using precognition</summary>
		public int MuadDib = 0;
		
		/// <summary># times player has dismembered a body part this round</summary>
		public int ChopChop = 0;
		
		/// <summary># times player has dismembered a body part "recently"</summary>
		public int ChopChopChop = 0;

		public override void Register(XRLGame Game, IEventRegistrar Registrar) {
			Registrar.Register(GetWaterRitualSellSecretBehaviorEvent.ID);
			Registrar.Register(GetWaterRitualCostEvent.ID);
			Registrar.Register(TinkeringIdentifyEvent.ID);
			Registrar.Register(ModifyBitCostEvent.ID);
			Registrar.Register(TinkeringModifyRechargeCostEvent.ID);
			Registrar.Register(AfterPrecognitionRestoreEvent.ID);
			Registrar.Register(GetPsychicGlimmerEvent.ID);
			Registrar.Register(AfterForcefieldCreatedEvent.ID);
			Registrar.Register(GetHostilesNearbyForRecoilerEvent.ID);
			Registrar.Register(GetBerserkSuccessEvent.ID);
			Registrar.Register(AfterDismemberEvent.ID);
		}

		public override void RegisterPlayer(GameObject Player, IEventRegistrar Registrar)
		{
			Registrar.Register(BeforeTakeActionEvent.ID); // This one seems to need to be registered like this. Some events are weird. 
		}
		
		/// <summary>
		/// Have to sell more secrets to get same amount of faction
		/// </summary>
		public override bool HandleEvent(GetWaterRitualSellSecretBehaviorEvent E)
		{
			E.ReputationProvided = (E.ReputationProvided * 2 + 2) / 3;
			return base.HandleEvent(E);
		}

		/// <summary>
		/// Companions cost more faction points
		/// </summary>
		public override bool HandleEvent(GetWaterRitualCostEvent E)
		{
			if (E.Type == "Join")
			{
				E.Cost *= 2;
			}
			return base.HandleEvent(E);
		}

		/// <summary>
		/// Replaces existing identify system with a harder one. The old modifiers all still count, it's just that
		/// the die rolls themselves now need the modifiers a lot more in order to succeed (and not break things)
		/// </summary>
		public override bool HandleEvent(TinkeringIdentifyEvent E)
		{
			//E.Actor = Actor;
			//E.Item = Item;
			//E.Result = Result;
			//E.Difficulty = Difficulty;
			//E.Understanding = Understanding;
			//E.Complexity = Complexity;
			//E.InspectRating = InspectRating;
			//E.InspectBonus = InspectBonus;

			int Roll = XRL.Rules.Stat.Rnd.Next(1, 100);
			if (Roll <= 5)
			{
				E.Result = 0; // Critical failure
			} else if (Roll > 95)
			{
				E.Result = 10; // Critical success
			}
			else
			{
				int BreakThreshold = ((E.Complexity - E.Understanding) * 5) + 40 - E.InspectRating - The.Player.Level;
				if (Roll <= BreakThreshold)
				{
					E.Result = 0; // Fail, break
				}
				else
				{
					int SucceedThreshold = 40 - (E.Complexity * 5) + E.InspectRating + The.Player.Level;
					if (Roll >= 101 - SucceedThreshold)
					{
						int AmountOfSuccessPossible = Math.Max(1, E.Actor.StatMod("Intelligence") + ((E.InspectBonus + E.Actor.Level) / 10));
						E.Result = E.Understanding + XRL.Rules.Stat.Rnd.Next(1, AmountOfSuccessPossible);
					}
					else
					{
						E.Result = 1; // Puzzled (failed, didn't break, except with no-comprehension-yet items counts as success)
					}
					
					if ((E.Understanding == 0) && (E.Complexity > 1) && (E.Understanding + E.Result < E.Complexity))
					{
						// If it's our very first try and we didn't break it, give a little clue about 
                        // how hard this is going to be. (A chance to reassess, since otherwise the player
                        // really has nothing else to go on about whether continuing to try is a good idea) 
						if (E.Complexity <= 3)
						{
							XRL.UI.Popup.Show("Well it's not the most complicated thing you've ever run across, let's see how this goes.");
						} else if (E.Complexity <= 5)
						{
							XRL.UI.Popup.Show("Hmm, this seems a bit complicated.");
						} else if (E.Complexity <= 7)
						{
							XRL.UI.Popup.Show("It seems like quite a complicated device.");
						}
						else
						{
							XRL.UI.Popup.Show("This artifact seems insanely complicated.");
						}							
					} 
				}
			}

			return base.HandleEvent(E);
		}

		/// <summary>
		/// Make tinkering costs higher
		/// </summary>
		public override bool HandleEvent(ModifyBitCostEvent E)
		{
			// Alas this event doesn't touch "Ingredient" field. (And really I'd love to be able to require liquids in recipes) 

			if ((E.Context == "Build") || (E.Context == "DataDisk") || (E.Context == "Mod") || (E.Context == "Repair"))
			{
				bool AnyBigBoys = false;
				for (char bit = '1'; bit <= '8'; bit++)
				{
					BitType type = BitType.FetchBitByCode(bit); // The actual dictionary index is not the display character, it's ... the old color code character (!!!) 
					char key = type.BitID; 
					if (E.Bits.ContainsKey(key))
					{
						if ((bit >= '3') && E.Bits[key] > 0) AnyBigBoys = true;
						E.Bits[key] = E.Bits[key] * 2;
					}
				}

				for (char bit = 'A'; bit <= 'D'; bit++)
				{
					BitType type = BitType.FetchBitByCode(bit); // The actual dictionary index is not the display character, it's ... the old color code character(!!!) 
					char key = type.BitID; 
					if (E.Bits.ContainsKey(key)) E.Bits[key] = E.Bits[key] * (AnyBigBoys ? 3 : 2);
				}

            	if ((E.Context == "Mod") || (E.Context == "Repair")) {
					int high = 0;
					foreach (char bit in E.Bits.Keys)
					{
						int tier = BitType.GetBitTier(bit);
						if (tier > high)
						{
							high = tier;
						}
					}

					if (high > 0)
					{
						char highkey = BitType.FetchBitByCode((char)('0' + high)).BitID;
	                    char nextkey = BitType.FetchBitByCode((char)('0' + high - 1)).BitID; 
	                    char next2key = BitType.FetchBitByCode((char)('0' + high - 2)).BitID;

                        if (E.Context == "Mod") {
							E.Bits[highkey]--;

							if (high > 4)
							{
								E.Bits[nextkey]++;
								E.Bits[next2key] += 2;
							} else if (high >= 2)
							{
								E.Bits[nextkey]++; 
							}
						} else if (E.Context == "Repair") {
							E.Bits[highkey]--;

							if (high > 2)
							{
								E.Bits[next2key]++;
							}
							else if (high == 2)
							{
								E.Bits[nextkey]++;
							}
						}
	                }
				}
            }			
			return base.HandleEvent(E);
		}

        public override bool HandleEvent(TinkeringModifyRechargeCostEvent E) 
        {
            E.RechargeValue = 1;
            return base.HandleEvent(E);
        }

		public override bool HandleEvent(AfterPrecognitionRestoreEvent E)
		{
			MuadDib++;
			Popup.Show("{{K|Your psyche flares briefly as you dissolve your vision. Not all of the resulting glimmer fades.}}");
            if (The.Player != null) GlimmerChangeEvent.Send(The.Player);

			return base.HandleEvent(E);
		}

		public override bool HandleEvent(GetPsychicGlimmerEvent E)
		{
            for (int Usul = 0; Usul < MuadDib; Usul++) {
				E.Level += (Usul + 4) / 4;  // 1 2 3 4 6 8 10 12 15 18 21 24 28 32 36 40 ...
			}
			return base.HandleEvent(E);
		}

		public override bool HandleEvent(AfterForcefieldCreatedEvent E)
        {
			if ((E.Forcefield != null) && (E.Creator != null) && (E.Creator.IsPlayer() || E.Creator.IsPlayerLed())) {
				foreach (var Object in E.Forcefield.Values) {
					var Field = Object.GetPart<Forcefield>();
					if (Field != null) {
						Field.RejectOwner = true; // You can't shoot through your own force fields (unless you can shoot through all force fields)
					}  
				}
			}
			return base.HandleEvent(E);
        }

		public override bool HandleEvent(GetHostilesNearbyForRecoilerEvent E)
        {
            E.Hostiles = E.Actor.AreHostilesNearby(true); // Your force field isn't enough to let you recoil away
			return base.HandleEvent(E);
        }

		public override bool HandleEvent(GetBerserkSuccessEvent E)
		{
			if (ChopChop + ChopChopChop > 0)
			{
				E.BerserkSuccess = false; // Berserk no longer auto-succeeds
			}

			if (ChopChop == 0)
			{
				E.Chance = Math.Max(E.Chance * 2, 100 / (ChopChopChop + 1));
			}
			else
			{
				E.Chance *= 2;
			}
			
			XRL.Messages.MessageQueue.AddPlayerMessage("Chance: " + E.Chance + "   ChopChopChop: " + ChopChopChop + "   ChopChop: " + ChopChop);

			return base.HandleEvent(E);
		}

		public override bool HandleEvent(AfterDismemberEvent E)
		{
			if ((E.Actor != null) && E.Actor.IsPlayer())
			{
				ChopChop++;
				ChopChopChop++;
			}
			return base.HandleEvent(E);
		}

		public override bool HandleEvent(BeforeTakeActionEvent E)
		{
			if ((ChopChopChop > 0) && (ChopChop == 0)) ChopChopChop--;
			ChopChop = 0;
			return base.HandleEvent(E);
		}
	}
}