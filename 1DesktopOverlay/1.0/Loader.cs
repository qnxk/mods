using System;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace DesktopOverlayLoader
{
    public class Loader
    {
        private const string MOD_DLL = "DesktopOverlay.Core.dll";
        private const string MOD_ASSEMBLY = "DesktopOverlay.Core";
        private const string MOD_ENTRY = "DesktopOverlay.Mod";

        private static Type modMain;

        public static void OnLoad()
        {
            if (!EnsureLoaded())
            {
                return;
            }

            try
            {
                MethodInfo onLoad = modMain.GetMethod("OnLoad", BindingFlags.Public | BindingFlags.Static);
                if (onLoad != null)
                {
                    onLoad.Invoke(null, null);
                }
            }
            catch (Exception e)
            {
                Debug.LogError("[" + ModAPI.Metadata.Name + "] OnLoad failed: " + e);
            }
        }

        public static void Main()
        {
            if (!EnsureLoaded())
            {
                return;
            }

            try
            {
                ModAPI.Metadata.MetaLocation = Path.GetFullPath(ModAPI.Metadata.MetaLocation);
                modMain.GetMethod("Main", BindingFlags.Public | BindingFlags.Static).Invoke(null, null);
            }
            catch (Exception e)
            {
                Debug.LogError("[" + ModAPI.Metadata.Name + "] Main failed: " + e);
            }
        }

        private static bool EnsureLoaded()
        {
            if (modMain != null)
            {
                return true;
            }

            try
            {
                Assembly asm = FindLoaded(MOD_ASSEMBLY);
                if (asm == null)
                {
                    string meta = Path.GetFullPath(ModAPI.Metadata.MetaLocation);
                    asm = Assembly.Load(File.ReadAllBytes(Path.Combine(meta, MOD_DLL)));
                }
                modMain = asm.GetType(MOD_ENTRY, true);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError("[" + ModAPI.Metadata.Name + "] Failed to load " + MOD_DLL + ": " + e);
                return false;
            }
        }

        private static Assembly FindLoaded(string name)
        {
            Type domainType = Type.GetType("System.AppDomain");
            object domain = domainType.GetProperty("CurrentDomain", BindingFlags.Public | BindingFlags.Static).GetValue(null, null);
            var assemblies = (Assembly[])domainType.GetMethod("GetAssemblies", BindingFlags.Public | BindingFlags.Instance).Invoke(domain, null);
            foreach (Assembly a in assemblies)
            {
                if (a.GetName().Name == name)
                {
                    return a;
                }
            }
            return null;
        }
    }
}
