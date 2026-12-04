/************************************************************************
// File Name : ObjectGUID.cs
// Author : Arcadia Koederitz
// Creation Date : 10/20/2026
// Last Modified : 10/20/2026
//
// Brief Description : Component class for giving a game object a unique GUID that is preserved through prefabs.
*****************************************************************************/
using NaughtyAttributes;
using System;
using UnityEditor;
using UnityEngine;

namespace TFOOL
{
    public partial class ObjectGUID : MonoBehaviour
#if UNITY_EDITOR
        , ISerializationCallbackReceiver
#endif
    {
        [SerializeField, ReadOnly] private string _guidString;
        private Guid _guid;

        public string EnemyGUID => _guidString;
        public bool IsGUIDAssigned => _guidString != null && _guidString != "" && _guidString != Guid.Empty.ToString();

        #region Operators
        public static implicit operator string(ObjectGUID guid)
        {
            return guid._guidString;
        }
        public static bool operator ==(ObjectGUID guid1, ObjectGUID guid2)
        {
            return guid1._guidString == guid2._guidString;
        }
        public static bool operator !=(ObjectGUID guid1, ObjectGUID guid2)
        {
            return !(guid1 == guid2);
        }

        public override bool Equals(object obj)
        {
            return obj is ObjectGUID gUID &&
                   _guidString == gUID._guidString;
        }

        public override int GetHashCode()
        {
            HashCode hash = new HashCode();
            hash.Add(_guidString);
            return hash.ToHashCode();
        }
        #endregion

        /// <summary>
        /// Sets the GUID of this object at runtime.
        /// </summary>
        /// <param name="guidString"></param>
        public void SetGuid(string guidString)
        {
            _guidString = guidString;
        }

#if UNITY_EDITOR
        /// <summary>
        /// Creates a unique GUID for this enemy to be used for save data.
        /// </summary>
        [ContextMenu("Generate GUID")] 
        public void GenerateGUID()
        {
            if (!UnityEditor.EditorApplication.isPlaying)
            {
                _guid = Guid.NewGuid();
                _guidString = _guid.ToString();
            }
            else
            {
                Debug.LogError("Cannot generate a GUID for an enemy at runtime.");
            }
        }

        public void OnAfterDeserialize()
        {            

        }

        public void OnBeforeSerialize()
        {
            try
            {
                // Prefab should not have a serialized guid.
                if (PrefabUtility.IsPartOfPrefabAsset(gameObject))
                {
                    _guidString = "";
                }
                // If the _guidString was changeed via an external source (and therefore _guid was not changed), revert back to _guid.
                else if (_guid.ToString() != _guidString)
                {
                    // If this is the first time loading the guid, use the serialized guidString to set _guid.
                    // Should auto-exclude prefabs.

                    if (_guid == Guid.Empty)
                    {
                        if (IsGUIDAssigned)
                        {
                            _guid = new Guid(_guidString);
                        }
                    }
                    else
                    {
                        _guidString = _guid.ToString();
                    }
                }
            }
            catch (NullReferenceException)
            {
                // Do nothing if null reference occurs, just skip execution.
            }
            
        }
#endif
    }
}