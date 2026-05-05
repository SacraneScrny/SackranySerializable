using Cysharp.Threading.Tasks;

using SackranySerializable.Converters;
using SackranySerializable.Storage;

using UnityEngine;

namespace SackranySerializable
{
    internal static class DataManagerBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Bootstrap()
        {
            JsonSettings.Reset();
            JsonSettings.RegisterConverter(new Vector3Converter());
            JsonSettings.RegisterConverter(new Vector2Converter());
            JsonSettings.RegisterConverter(new Vector2IntConverter());
            JsonSettings.RegisterConverter(new QuaternionConverter());
            JsonSettings.ApplyDefaults();

            SaveDataStorage.Initialize(
                Application.persistentDataPath + "/Saves/",
                Application.platform == RuntimePlatform.WebGLPlayer);

            DataManager.Initialize();
        }

#if UNITY_EDITOR
        [UnityEditor.MenuItem("Sackrany/Save Data/Save Now &s")]
        static void EditorSave() => DataManager.SaveAllData(true).Forget();

        [UnityEditor.MenuItem("Sackrany/Save Data/Reset Current Slot")]
        static void EditorReset() => DataManager.ResetSaveData();
#endif
    }
}
