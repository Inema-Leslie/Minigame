using UnityEngine;

public class Bug : MonoBehaviour, ICollectible
{
    [SerializeField] private int points = 10;

    public void Collect()
    {
        GameManager.Instance.AddScore(points);
        GameEvents.RaiseBugCollected(points);
        Destroy(gameObject);
    }
}