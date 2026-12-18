using System;
using System.IO;
using UnityEngine;

namespace GreenFields.Core
{
    internal sealed class SaveService
    {
        readonly string path;
        internal SaveService(string folder) => path = Path.Combine(folder, "save_slot0.json");
        internal SaveData Read()
        {
            if (!File.Exists(path)) return null;
            return Migrate(JsonUtility.FromJson<SaveData>(File.ReadAllText(path)));
        }
        static SaveData Migrate(SaveData save)
        {
            if (save == null || save.version != 1 || save.stock == null)
                throw new InvalidDataException("Phiên bản dữ liệu chưa hỗ trợ");
            return save;
        }
        internal void Write(Farm farm)
        {
            farm.S.savedAtUnix = farm.Now;
            string temp = path+".tmp";
            File.WriteAllText(temp, JsonUtility.ToJson(farm.S));
            if (File.Exists(path)) File.Replace(temp,path,null);
            else File.Move(temp,path);
#if UNITY_WEBGL && !UNITY_EDITOR
            FlushFarm();
#endif
        }
#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")]
        static extern void FlushFarm();
#endif
    }
}
