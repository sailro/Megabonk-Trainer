using Il2CppAssets.Scripts.Actors.Player;
using TrainerKit.Configuration;
using TrainerKit.Features;
using TrainerKit.Properties;
using UnityEngine;

namespace TrainerKit.Megabonk;

internal class GetSilver : TriggerFeature
{
	public override string Name => Strings.FeatureGetSilverName;
	public override string Description => Strings.FeatureGetSilverDescription;

	public override KeyCode Key { get; set; } = KeyCode.KeypadMultiply;

	[ConfigurationProperty]
	public int Amount { get; set; } = 1000;

	protected override void UpdateOnceWhenTriggered()
	{
		var instance = MyPlayer.Instance;
		if (instance == null)
			return;

		var inventory = instance.inventory;
		inventory?.AddSilver(Amount);
	}
}
