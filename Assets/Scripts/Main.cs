using Unity.VisualScripting;
using UnityEngine;

public static class Main
{
    public static i18n i18n;
    public static CustomEvents CustomEvents;
    public static CustomConfiguration customConfiguration;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Start()
    {
        
        CustomEvents = new CustomEvents();
        customConfiguration = new CustomConfiguration();
        i18n = new i18n(Main.customConfiguration.Language);
    }
}
