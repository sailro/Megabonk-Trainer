using Il2CppAssets.Scripts.Actors.Player;
using TrainerKit.Configuration;
using TrainerKit.Features;
using TrainerKit.Properties;
using UnityEngine;

namespace TrainerKit.Megabonk;

internal class GetGold : TriggerFeature
{
	public override string Name => Strings.FeatureGetGoldName;
	public override string Description => Strings.FeatureGetGoldDescription;

	public override KeyCode Key { get; set; } = KeyCode.KeypadMinus;

	[ConfigurationProperty]
	public int Amount { get; set; } = 10000;

	protected override void UpdateOnceWhenTriggered()
	{
		var instance = MyPlayer.Instance;
		if (instance == null)
			return;

		var inventory = instance.inventory;
		inventory?.ChangeGold(Amount);
	}
}
