using UnityEngine;

public class EnergySystem : MonoBehaviour
{
    [SerializeField] private int maxEnergy = 100;
    [SerializeField] private int drainPerMove = 1;
    [SerializeField] private float drainIntervalSeconds = 0.5f; // minimum time that must be btn drains
    [SerializeField] private float regenIntervalSeconds = 2f;
    [SerializeField] private int regenAmount = 5;

    private int currentEnergy;
    private float regenTimer;
    private float drainTimer; //how much time passes between drains

    public bool HasEnergy => currentEnergy > 0;

    private void Awake() => currentEnergy = maxEnergy;

    private void Update()
    {
        drainTimer += Time.deltaTime;
        regenTimer += Time.deltaTime;

        if (regenTimer >= regenIntervalSeconds)
        {
            regenTimer = 0f;
            RefillEnergy(regenAmount);
        }
    }

    public void DrainOnMove()
    {
        if (drainTimer < drainIntervalSeconds) return;
        drainTimer = 0f;

        currentEnergy = Mathf.Max(0, currentEnergy - drainPerMove);
        GameEvents.RaiseEnergyChanged(currentEnergy, maxEnergy);

        if (currentEnergy <= 0)
        {
            GameManager.Instance.EndRound();
            GameEvents.RaiseGameOver();
        }
    }

    public void RefillEnergy(int amount)
    {
        currentEnergy = Mathf.Min(maxEnergy, currentEnergy + amount);
        GameEvents.RaiseEnergyChanged(currentEnergy, maxEnergy);
    }
}