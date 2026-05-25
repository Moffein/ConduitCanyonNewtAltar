using BepInEx;
using RoR2;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;

namespace ConduitCanyonNewtAltar
{
    [BepInPlugin("com.Moffein.ConduitCanyonNewtAltar", "ConduitCanyonNewtAltar", "1.0.0")]
    public class ConduitCanyonNewtAltarPlugin : BaseUnityPlugin
    {
        public struct NewtPosition
        {
            public Vector3 position;
            public Vector3 rotation;
        }

        public static NewtPosition[] newtPositions = new NewtPosition[]
        {
            new NewtPosition
            {
                position = new Vector3(-402.96f, 46.5f, -327f),
                rotation = new Vector3(0f, -120f, 0f)
            },
            new NewtPosition
            {
                position = new Vector3(116.3f, 109.2f, 610.8f),
                rotation = new Vector3(0f, -57f, 0f)
            },
            new NewtPosition
            {
                position = new Vector3(49.25f, 2.35f, 186.1f),
                rotation = new Vector3(0f, 25f, 0f)
            },
            new NewtPosition
            {
                position = new Vector3(160.6f, 84.5f, -129.4f),
                rotation = new Vector3(27f, 120f, 0f)
            },
            new NewtPosition
            {
                position = new Vector3(37.838f, 34.261f, 116.812f),
                rotation = new Vector3(0f, -150f, 0f)
            },
            new NewtPosition
            {
                position = new Vector3(-0.57f, 135.07f, 437.33f),
                rotation = new Vector3(0f,-77.596f, 0f)
            }
        };

        private void Awake()
        {
            RoR2.SceneDirector.onPrePopulateSceneServer += SceneDirector_onPrePopulateSceneServer;
        }

        private void SceneDirector_onPrePopulateSceneServer(RoR2.SceneDirector director)
        {
            SceneDef currentScene = SceneCatalog.GetSceneDefForCurrentScene();
            if (currentScene && currentScene.baseSceneName == "conduitcanyon" && newtPositions != null && newtPositions.Length > 0)
            {
                GameObject prefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/NewtStatue/NewtStatue.prefab").WaitForCompletion();
                if (prefab)
                {
                    int index = UnityEngine.Random.Range(0, newtPositions.Length);
                    NewtPosition info = newtPositions[index];

                    GameObject instance = UnityEngine.GameObject.Instantiate(prefab);
                    if (instance)
                    {
                        NetworkServer.Spawn(instance);
                        instance.transform.position = info.position;
                        instance.transform.rotation = Quaternion.Euler(info.rotation);
                    }
                }
            }
        }
    }
}

namespace R2API.Utils
{
    [AttributeUsage(AttributeTargets.Assembly)]
    public class ManualNetworkRegistrationAttribute : Attribute
    {
    }
}
