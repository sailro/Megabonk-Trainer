using Il2CppAssets.Scripts.Actors.Player;
using Il2CppAssets.Scripts.Menu.Shop;
using Il2CppSystem.Collections.Generic;
using TrainerKit.Features;
using TrainerKit.Properties;
using UnityEngine;

namespace TrainerKit.Megabonk
{
	internal class BerserkMode : ToggleFeature
	{
		public override string Name => Strings.FeatureBerserkModeName;
		public override string Description => Strings.FeatureBerserkModeDescription;

		public override bool Enabled { get; set; } = false;
		public override KeyCode Key { get; set; } = KeyCode.KeypadPeriod;

		private readonly Dictionary<EStat, float> _originalStats = new();

		protected override void UpdateWhenEnabled()
		{
			var instance = MyPlayer.Instance;
			if (instance == null)
				return;

			var inventory = instance.inventory;
			var playerStatsStats = inventory?.playerStats?.stats;
			
			if (playerStatsStats == null)
				return;

			if (_originalStats.Count == 0)
			{
				foreach (var stat in playerStatsStats)
					_originalStats[stat.Key] = stat.Value;
			}

			playerStatsStats[EStat.Armor] = 100;
			playerStatsStats[EStat.Evasion] = 100;
			playerStatsStats[EStat.Lifesteal] = 100;
			playerStatsStats[EStat.Lifesteal] = 100;
			playerStatsStats[EStat.DamageMultiplier] = 100;
			playerStatsStats[EStat.CritChance] = 100;
			playerStatsStats[EStat.CritDamage] = 100;
			playerStatsStats[EStat.AttackSpeed] = 900;
			playerStatsStats[EStat.Projectiles] = 100;
			playerStatsStats[EStat.ProjectileBounces] = 100;
			playerStatsStats[EStat.SizeMultiplier] = 10;
			playerStatsStats[EStat.ProjectileSpeedMultiplier] = 10;
			playerStatsStats[EStat.DurationMultiplier] = 10;
			playerStatsStats[EStat.EliteDamageMultiplier] = 10;
			playerStatsStats[EStat.KnockbackMultiplier] = 10;
			playerStatsStats[EStat.MoveSpeedMultiplier] = 10;
			playerStatsStats[EStat.JumpHeight] = 30;
			playerStatsStats[EStat.Luck] = 100;
			playerStatsStats[EStat.PickupRange] = 100;
			playerStatsStats[EStat.XpIncreaseMultiplier] = 100;
			playerStatsStats[EStat.GoldIncreaseMultiplier] = 100;
			playerStatsStats[EStat.SilverIncreaseMultiplier] = 100;
			playerStatsStats[EStat.PowerupBoostMultiplier] = 10;
			playerStatsStats[EStat.PowerupChance] = 10;
		}

		protected override void UpdateWhenDisabled()
		{
			var instance = MyPlayer.Instance;
			if (instance == null)
				return;

			var inventory = instance.inventory;
			var playerStatsStats = inventory?.playerStats?.stats;
			
			if (playerStatsStats == null)
				return;

			if (_originalStats.Count != 0)
			{
				foreach (var stat in _originalStats)
					playerStatsStats[stat.Key] = stat.Value;

				_originalStats.Clear();
			}
		}
	}
}
