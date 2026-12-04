/*****************************************************************************
// File Name: Service.cs
// Author: Pierce Nunnelley
// Contributors:
// Creation Date: 9/16/2026
//
// Brief Description:
// The base class which Services inherit from.
*****************************************************************************/
using UnityEngine;


namespace TFOOL.ManagersAndServices
{
    public abstract class Service : MonoBehaviour, IInitializable
    {
        public virtual bool HasFinishedInitializing => throw new System.NotImplementedException();

        public virtual void DeInitialize()
        {
            throw new System.NotImplementedException();
        }

        public virtual Awaitable Initialize()
        {
            throw new System.NotImplementedException();
        }
    }

    public class Service<T> : Service where T : MonoBehaviour
    {
        public static T Instance;

        private bool hasFinishedInitializing = false;
        public override bool HasFinishedInitializing { get => hasFinishedInitializing; }

        public override async Awaitable Initialize()
        {
            #region Singleton
            if(Instance == null)
            {
                Instance = this as T;
                DontDestroyOnLoad(this);
            }
            else if (Instance != this)
            {
                Destroy(this);
            }
            #endregion

            await Awaitable.WaitForSecondsAsync(0.1f);
            Debug.Log(this.GetType().Name + " has finished initializing");
            hasFinishedInitializing = true;
            return;
        }

        public override void DeInitialize()
        {

        }
    }
}


