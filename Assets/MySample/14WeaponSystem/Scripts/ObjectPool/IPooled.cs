using UnityEngine;


public interface IPooled<T> where T : MonoBehaviour, IPooled<T>
{
    int poolID { get; set; }
    public ObjectPooler<T> pool { get; set; }
}
