using UnityEngine;
using TFOOL.ManagersAndServices;

public class FXService : Service<FXService>
{
    [Header("Gore Effects")]
    [SerializeField] private GameObject _gibParticles;
    [SerializeField] private GameObject _bloodParticles;
    [SerializeField] private GameObject _bloodSmearFX;

    public void CreateEnemyDeathEffects(Transform enemyTransform)
    {
        Instantiate(_bloodParticles, enemyTransform.position, enemyTransform.rotation);
        Instantiate(_bloodSmearFX, enemyTransform.position, enemyTransform.rotation);
        CreateGibs(enemyTransform);
    }

    public void CreateGibs(Transform jibPosition)
    {
        Instantiate(_gibParticles, jibPosition.position, jibPosition.rotation);
    }
}
