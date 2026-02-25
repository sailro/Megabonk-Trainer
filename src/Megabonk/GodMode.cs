using Il2CppAssets.Scripts.Actors.Player;
using Il2CppAssets.Scripts.Menu.Shop;
using TrainerKit.Features;
using TrainerKit.Properties;
using UnityEngine;

namespace TrainerKit.Megabonk
{
	internal class GodMode : ToggleFeature
	{
		public override string Name => Strings.FeatureGodModeName;
		public override string Description => Strings.FeatureGodModeDescription;

		public override KeyCode Key { get; set; } = KeyCode.KeypadDivide;

		protected override void UpdateWhenEnabled()
		{
			var instance = MyPlayer.Instance;
			if (instance == null)
				return;

			var inventory = instance.inventory;
			var playerStatsStats = inventory?.playerStats?.stats;
			if (playerStatsStats == null)
				return;

			playerStatsStats[EStat.Shield] = 10000;
			playerStatsStats[EStat.MaxHealth] = 10000;
			playerStatsStats[EStat.HealthRegen] = 10000;
			playerStatsStats[EStat.Overheal] = 10000;

			var health = inventory.playerHealth;
			if (health == null)
				return;

			health.hp = health.maxHp;
			health.shield = health.maxShield;
			health.fallDamageTakenAtTime = 0;
		}

		protected override void UpdateWhenDisabled()
		{
		}
	}
}
