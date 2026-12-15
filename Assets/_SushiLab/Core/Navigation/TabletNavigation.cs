
using UnityEngine;
using UnityEngine.SceneManagement;

public static class TabletNavigation
{
    public static bool ReturnToTablet { get; private set; }

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        ReturnToTablet = false;
    }

    public static void OpenFromTablet(string sceneName)
    {
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                "TabletNavigation: escena no registrada: "
                + sceneName
            );
            return;
        }

        ReturnToTablet = true;
        SceneManager.LoadScene(sceneName);
    }

    public static bool ConsumeReturn()
    {
        bool shouldOpenTablet = ReturnToTablet;
        ReturnToTablet = false;

        return shouldOpenTablet;
    }

    public static void Clear()
    {
        ReturnToTablet = false;
    }
}
