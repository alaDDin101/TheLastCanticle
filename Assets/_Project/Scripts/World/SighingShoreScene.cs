using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Boots The Sighing Shore gameplay scene. Copied Test Room dressing is
/// hidden, then R01-R03 greybox rooms and the existing transition system
/// are built in this single scene.
/// </summary>
public class SighingShoreScene : MonoBehaviour
{
    public const string SceneName = "01_TheSighingShore";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Boot()
    {
        if (SceneManager.GetActiveScene().name != SceneName)
        {
            return;
        }

        if (FindAnyObjectByType<SighingShoreScene>() != null)
        {
            return;
        }

        new GameObject("SighingShoreScene").AddComponent<SighingShoreScene>();
    }

    private void Awake()
    {
        HideCopiedTestRoomDressing();

        GameObject root = new GameObject("SighingShoreRooms");
        SighingShoreGreybox.BuiltRooms rooms = SighingShoreGreybox.Build(root.transform);

        RoomTransition transition = gameObject.AddComponent<RoomTransition>();
        transition.ConfigureStartRoom(rooms.R01);

        GameObject player = GameObject.Find("Player");
        GreyboxPlayerFeedback.Attach(player);
        StartAmbient();

        if (player != null)
        {
            player.transform.position = rooms.SpawnR01.position;
            Rigidbody2D body = player.GetComponent<Rigidbody2D>();
            if (body != null)
            {
                body.position = rooms.SpawnR01.position;
                body.linearVelocity = Vector2.zero;
            }
        }
    }

    private void StartAmbient()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.clip = PlaceholderAudio.Ambient;
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = 0.16f;
        source.Play();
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
