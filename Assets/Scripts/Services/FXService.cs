using UnityEngine;
using TFOOL.ManagersAndServices;

public class FXService : Service<FXService>
{
    [Header("Gore Effects")]
    [SerializeField] private GameObject _gibParticles;
    [SerializeField] private GameObject _bloodParticles;
    [SerializeField] private GameObject _bloodSmearFX;

    public void CreateEnemyDeathEffects(Transform enemyTransform, Transform damageSource = null)
    {
        CreateBloodEffects(enemyTransform);
        GameObject temp = Instantiate(_bloodSmearFX, enemyTransform.position, enemyTransform.rotation);
        CreateGibs(enemyTransform);
        if(damageSource != null)
        {
            bool damageSourceIsRight = damageSource.position.x > enemyTransform.position.x;
            if (damageSourceIsRight) temp.transform.localScale = new Vector3(-1, 1, 1);

        }

    }

    public void CreateBloodEffects(Transform bloodTransform)
    {
        Instantiate(_bloodParticles, bloodTransform.position, bloodTransform.rotation);
    }

    public void CreateGibs(Transform jibPosition)
    {
        Instantiate(_gibParticles, jibPosition.position, jibPosition.rotation);
    }
}
