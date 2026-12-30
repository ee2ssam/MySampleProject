using UnityEngine;

/// <summary>
/// This class is used for Events that have one gameobject argument.
/// Example: A game object pick up event event, where the GameObject is the object we are interacting with.
/// </summary>

[CreateAssetMenu(menuName = "Events/EffectData Event Channel")]
public class EffectEventChannelSO : ScriptableObject
{
	public EffectPlayAction OnEffectPlayRequested;

    public GameObject RaiseEvent(MySample.EffectList effectList, Vector3 position)
	{
		if (OnEffectPlayRequested != null)
		{
			return OnEffectPlayRequested.Invoke(effectList, position);
        }

		return null;
	}
}

public delegate GameObject EffectPlayAction(MySample.EffectList effectList, Vector3 position);
