/************************************************************************
// File Name : WorldManager.cs
// Author : Arcadia Koederitz
// Creation Date : 9/25/2026
// Last Modified : 9/25/2026
//
// Brief Description : 
*****************************************************************************/
using AriUtils;
using System;
using System.Threading;
using System.Threading.Tasks;
using TFOOL.ManagersAndServices;
using TFOOL.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TFOOL.World
{
    public class WorldManager : Manager
    {
        [SerializeField] private SceneField persistentObjectsScene;
        [SerializeField] private SceneField defaultRoom;
        [SerializeField] private Color loadFadeColor;

        private static WorldManager instance;

        private static CancellationTokenSource loadingCts;

        public override async Awaitable Initialize()
        {
            if (SingletonUtility.SetSingleton(ref instance, this))
            {
                DontDestroyOnLoad(this);
                await base.Initialize();
            }
        }

        public override void DeInitialize()
        {
            loadingCts.Cancel();
        }

        /// <summary>
        /// Loads the main game world from the main menu.
        /// </summary>
        public static async void LoadWorld()
        {
            if (instance == null)
            {
                Debug.LogError("Cannot Load World until the WorldManager has initialized.");
                return;
            }
            try
            {
                await ScreenFadeService.FadeScreenTo(instance.loadFadeColor); // Fade to Black.
                await SceneManager.LoadSceneAsync(instance.persistentObjectsScene); // Load the persistent data (Non-additively)
                PlayerManager.TogglePlayerActions(false); // Disable the player.

                // Delegate to the LevelStreamingService to load the starting room.
                await LevelStreamingService.SetRoom(GetStartingRoom());

                // Move the player to the correct save point.

                PlayerManager.TogglePlayerActions(true);
                await ScreenFadeService.FadeScreenOut();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }            
        }

        /// <summary>
        /// gets a service of a given type.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        private T GetService<T>() where T : Service<MonoBehaviour>
        {
            return ServiceInstances.Find(x => x is T) as T;
        }


        private static RoomData GetStartingRoom()
        {
            // This should query the SaveDataManager in the future.
            return new RoomData(instance.defaultRoom, -1);
        }
    }
}