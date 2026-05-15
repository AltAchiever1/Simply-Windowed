using BepInEx;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Simple_Windowed
{
    [BepInPlugin(PluginInfo.GUID, PluginInfo.Name, PluginInfo.Version)]
    public class WindowedMode : BaseUnityPlugin
    {
        private bool isFullscreen = false;

        void Start()
        {
            Invoke(nameof(SetWindowed), 1f);
        }

        void SetWindowed()
        {
            Screen.fullScreen = false;
            Screen.SetResolution(1280, 720, false);
            isFullscreen = false;
        }

        void Update()
        {
            if (Keyboard.current != null && Keyboard.current.f11Key.wasPressedThisFrame)
            {
                ToggleFullscreen();
            }
        }

        void ToggleFullscreen()
        {
            isFullscreen = !isFullscreen;

            if (isFullscreen)
            {
                Resolution res = Screen.currentResolution;
                Screen.SetResolution(res.width, res.height, true);
                Screen.fullScreen = true;
            }
            else
            {
                Screen.fullScreen = false;
                Screen.SetResolution(1280, 720, false);
            }
        }
    }
}
