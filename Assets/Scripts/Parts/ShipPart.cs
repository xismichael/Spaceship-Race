using UnityEngine;

public enum PartCategory { Engine, Wings, Accessory }

/// <summary>
/// One ship part, as a data asset. A part has a name, a category, a model,
/// and the amount that it adds to or subtracts from each stat. The model and
/// the stat change are independent: you can replace one and keep the other.
/// To add a part to the game, make a new asset. No code change is necessary.
/// </summary>
[CreateAssetMenu(fileName = "NewPart", menuName = "Spaceship/Ship Part")]
public class ShipPart : ScriptableObject
{
    public string displayName = "New Part";
    public PartCategory category;
    [Tooltip("The model of the part. Its origin is the joint with the hull.")]
    public GameObject prefab;
    [Tooltip("The change that this part makes to each stat. Example: +1 or -2.")]
    public ShipStats statChange;
}
