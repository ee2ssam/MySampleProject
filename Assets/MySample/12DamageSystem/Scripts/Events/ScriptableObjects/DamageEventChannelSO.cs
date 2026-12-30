using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Events/Damage Event Channel")]
public class DamageEventChannelSO : ScriptableObject
{
    public UnityAction<float, GameObject> OnEventRaised;

    public void RaiseEvent(float value1, GameObject value2)
    {
        if (OnEventRaised != null)
            OnEventRaised.Invoke(value1, value2);
    }
}
