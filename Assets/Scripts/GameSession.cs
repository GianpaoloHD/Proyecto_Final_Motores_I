using System.Collections.Generic;

public static class GameSession
{
    public static int lives = 3;
    public static int documents = 0;
    public static bool initialized = false;

    public static HashSet<string> collectedDocumentIDs =
        new HashSet<string>();

    // Reinicia los datos cada vez que comienza Play en Unity.
    [UnityEngine.RuntimeInitializeOnLoadMethod(
        UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        lives = 3;
        documents = 0;
        initialized = false;
        collectedDocumentIDs.Clear();
    }

    public static void StartNewGame()
    {
        lives = 3;
        documents = 0;
        collectedDocumentIDs.Clear();
        initialized = true;
    }
}