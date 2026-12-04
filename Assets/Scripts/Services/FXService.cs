using UnityEngine;
using TFOOL.ManagersAndServices;

public class FXService : Service<FXService>
{
    [SerializeField] private GameObject _gibParticles;

    public void CreateGibs(Transform jibPosition)
    {
        Instantiate(_gibParticles, jibPosition.position, jibPosition.rotation);
    }
}
