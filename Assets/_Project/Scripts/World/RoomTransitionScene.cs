using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Boots the throwaway greybox transition scene. The copied Test Room
/// dressing is hidden, then three room areas and their doors are built.
/// </summary>
public class RoomTransitionScene : MonoBehaviour
{
    public const string SceneName = "roomTransitionTest";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Boot()
    {
        if (SceneManager.GetActiveScene().name != SceneName)
        {
            return;
        }

        if (FindAnyObjectByType<RoomTransitionScene>() != null)
        {
            return;
        }

        new GameObject("RoomTransitionScene").AddComponent<RoomTransitionScene>();
    }

    private void Awake()
    {
        HideCopiedTestRoomDressing();

        GameObject root = new GameObject("GreyboxRooms");
        RoomGreybox.BuiltRooms rooms = RoomGreybox.Build(root.transform);

        RoomTransition transition = gameObject.AddComponent<RoomTransition>();
        transition.ConfigureStartRoom(rooms.RoomA);

        GameObject player = GameObject.Find("Player");
        if (player != null)
        {
            player.transform.position = rooms.SpawnA.position;
            Rigidbody2D body = player.GetComponent<Rigidbody2D>();
            if (body != null)
            {
                body.position = rooms.SpawnA.position;
                body.linearVelocity = Vector2.zero;
            }
        }
    }

    private static void HideCopiedTestRoomDressing()
    {
        string[] hideNames =
        {
            "Environment",
            "DummyTarget",
            "SpikeHazard",
            "PitHazard"
        };

        for (int i = 0; i < hideNames.Length; i++)
        {
            GameObject found = GameObject.Find(hideNames[i]);
            if (found != null)
            {
                found.SetActive(false);
            }
        }
    }
}
