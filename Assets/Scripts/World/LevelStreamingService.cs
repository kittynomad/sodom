/************************************************************************
// File Name : LevelStreamingService.cs
// Author : Arcadia Koederitz
// Creation Date : 9/25/2026
// Last Modified : 9/25/2026
//
// Brief Description : Controls loading and unloading levels based on player location.
*****************************************************************************/
using System.Linq;
using System.Threading;
using TFOOL.ManagersAndServices;
using TFOOL.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TFOOL.World
{
    public class LevelStreamingService : Service<LevelStreamingService>
    {
        private const float DOOR_BUFFER_TIME = 0.1f;

        [SerializeField] private Color fadeColor;

        private static string currentRoom;

        private static CancellationTokenSource _mainCts;

        private static CancellationToken mainCt => _mainCts.Token;
        private static LevelStreamingService instance;

        public override async Awaitable Initialize()
        {
            _mainCts = new CancellationTokenSource();
            SingletonUtility.SetSingleton(ref instance, this);
        }

        public override void DeInitialize()
        {
            _mainCts.Cancel();
        }
        
        /// <summary>
        /// Checks if a 
        /// </summary>
        /// <param name="toCompare"></param>
        /// <returns></returns>
        public static bool IsCurrent(string toCompare)
        {
            return toCompare == currentRoom;
        }

        /// <summary>
        /// Loads a new room from a given current room with player management, checking, and screen fades.
        /// </summary>
        /// <param name="toRoom">The room to load</param>
        /// <returns></returns>
        public static async void EnterRoom(RoomData toRoom)
        {
            if (toRoom.Scene != currentRoom)
            {
                PlayerManager.TogglePlayerActions(false);

                if (instance != null)
                {
                    // Fade the screen to black.
                    await ScreenFadeService.FadeScreenTo(instance.fadeColor);
                }

                await SetRoom(toRoom);

                // Move the player to the correct position.
                if (toRoom.EntryIndex >= 0)
                {
                    float timer = DOOR_BUFFER_TIME;
                    while (TransitionZone.AllZones[toRoom.EntryIndex] == null && timer > 0)
                    {
                        timer -= Time.deltaTime;
                        await Awaitable.NextFrameAsync(mainCt);
                    }
                    if (TransitionZone.AllZones[toRoom.EntryIndex] != null)
                    {
                        PlayerManager.MovePlayerFeetTo((Vector2)TransitionZone.AllZones[toRoom.EntryIndex].SpawnPosition);
                    }
                }

                if (instance != null)
                {
                    // Fade back in.
                    await ScreenFadeService.FadeScreenOut();
                }
                PlayerManager.TogglePlayerActions(true);
                PlayerManager.ClearInput();
            }
        }

        /// <summary>
        /// Sets the current room that is loaded.
        /// </summary>
        /// <remarks>Does NOT check the current room.</remarks>
        /// <param name="toRoom"></param>
        public static async Awaitable SetRoom(RoomData toRoom)
        {
            //Awaitable unloadScenesOp = null;
            //// Unload rooms asssociated with the previous room (Unless it is also listed in new room).
            //if (currentRoom != null)
            //{
            //    string[] validUnloadRooms = currentRoom.AllScenes.Except(toRoom.AllScenes).ToArray();
            //    unloadScenesOp = UnloadScenes(validUnloadRooms);
            //}

            //// Load rooms associated with the to room.
            //string[] validLoadRooms = currentRoom == null ? toRoom.AllScenes : toRoom.AllScenes.Except(currentRoom.AllScenes).ToArray();

            //// Await until all scenes are loaded.
            //await LoadScenes(validLoadRooms);
            //if (unloadScenesOp != null)
            //{
            //    await unloadScenesOp;
            //}
            //currentRoom = toRoom;

            // Unload the current room.
            if (currentRoom != null && currentRoom != "")
            {
                await SceneManager.UnloadSceneAsync(currentRoom);
            }

            // Start loading the new room.
            AsyncOperation loadScenesOp = SceneManager.LoadSceneAsync(toRoom.Scene, LoadSceneMode.Additive);
            // Wait until the scene is loaded.
            await loadScenesOp;

            currentRoom = toRoom.Scene;

            Debug.Log("Current room is now: " + currentRoom);
        }

        private static async Awaitable UnloadScenes(string[] scenes)
        {
            foreach (string scene in scenes)
            {
                if (mainCt.IsCancellationRequested) { return; }
                for(int i = 0; i < SceneManager.sceneCount; i++)
                {
                    Scene sceneStruct = SceneManager.GetSceneAt(i);
                    if (scene == sceneStruct.name)
                    {
                        await SceneManager.UnloadSceneAsync(sceneStruct);
                    }
                }
            }
        }

        private static async Awaitable LoadScenes(string[] scenes)
        {
            foreach (string scene in scenes)
            {
                if (mainCt.IsCancellationRequested) { return; }
                bool isLoaded = false;
                for (int i = 0; i < SceneManager.sceneCount; i++)
                {
                    Scene sceneStruct = SceneManager.GetSceneAt(i);
                    if (scene == sceneStruct.name)
                    {
                        isLoaded = true;
                        return;
                    }
                }

                if (!isLoaded)
                {
                    await SceneManager.LoadSceneAsync(scene, LoadSceneMode.Additive);
                }
            }
        }
    }

}