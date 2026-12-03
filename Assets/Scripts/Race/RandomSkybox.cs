using UnityEngine;

/// <summary>
/// Selects one skybox material at random each time the scene starts, and
/// turns it by a random angle. The sky thus looks different on each play,
/// also when the list has only one material.
/// </summary>
public class RandomSkybox : MonoBehaviour
{
    public Material[] skyboxes;
    [Tooltip("Turn the sky by a random angle around the vertical axis.")]
    public bool randomRotation = true;

    Material instance;

    void Awake()
    {
        if (skyboxes == null || skyboxes.Length == 0) return;
        Material selected = skyboxes[Random.Range(0, skyboxes.Length)];
        if (selected == null) return;

        // Use a copy so the material asset on disk does not change.
        instance = new Material(selected);
        if (randomRotation && instance.HasProperty("_Rotation"))
            instance.SetFloat("_Rotation", Random.Range(0f, 360f));

        RenderSettings.skybox = instance;
        DynamicGI.UpdateEnvironment();
    }

    void OnDestroy()
    {
        if (instance != null) Destroy(instance);
    }
}
