using UnityEngine;

/// <summary>
/// Tiny world-space key prompt used only at tutorial teach beats.
/// </summary>
public class TutorialPrompt : MonoBehaviour
{
    public static TutorialPrompt Create(Transform parent, string name, Vector3 position, string text)
    {
        GameObject promptObject = new GameObject(name);
        promptObject.transform.SetParent(parent, false);
        promptObject.transform.position = position;

        TextMesh mesh = promptObject.AddComponent<TextMesh>();
        mesh.text = text;
        mesh.fontSize = 32;
        mesh.characterSize = 0.08f;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.color = new Color(0.95f, 0.88f, 0.7f, 0.95f);
        mesh.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        MeshRenderer renderer = promptObject.GetComponent<MeshRenderer>();
        if (renderer != null)
        {
            renderer.sortingOrder = 8;
            if (mesh.font != null)
            {
                renderer.sharedMaterial = mesh.font.material;
            }
        }

        return promptObject.AddComponent<TutorialPrompt>();
    }
}
