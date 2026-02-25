using Il2CppAssets.Scripts.Actors.Player;
using TrainerKit.Features;
using TrainerKit.Properties;
using UnityEngine;

namespace TrainerKit.Megabonk;

internal class UpgradeLevel : TriggerFeature
{
	public override string Name => Strings.FeatureUpgradeLevelName;
	public override string Description => Strings.FeatureUpgradeLevelDescription;

	public override KeyCode Key { get; set; } = KeyCode.KeypadPlus;

	protected override void UpdateOnceWhenTriggered()
	{		
		var instance = MyPlayer.Instance;
		if (instance == null)
			return;

		var inventory = instance.inventory;
		inventory?.AddLevel();
	}
}
