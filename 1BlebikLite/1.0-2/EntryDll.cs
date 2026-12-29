using System;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace BlebikLiteEntry
{
    public class Entry
    {
        private const string MOD_DLL = "BlebikLite.dll";
        private const string MOD_ENTRY = "BlebikLite.Mod";

        private static Type modMain;

        public static void OnLoad()
        {
            string modName = ModAPI.Metadata.Name;
            try
            {
                Assembly asm = Assembly.Load(File.ReadAllBytes(Path.Combine(ModAPI.Metadata.MetaLocation, MOD_DLL)));
                modMain = asm.GetType(MOD_ENTRY, true);
                modMain.GetMethod("OnLoad", BindingFlags.Public | BindingFlags.Static).Invoke(null, null);
            }
            catch (Exception e)
            {
                Debug.LogError("[" + modName + "] OnLoad failed: " + e);
            }
        }

        public static void Main()
        {
            if (modMain == null) OnLoad();
            if (modMain == null) return;
            try
            {
                modMain.GetMethod("Main", BindingFlags.Public | BindingFlags.Static).Invoke(null, null);
            }
            catch (Exception e)
            {
                Debug.LogError("[" + ModAPI.Metadata.Name + "] Main failed: " + e);
            }
        }
    }
}
