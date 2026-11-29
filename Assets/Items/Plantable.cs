using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/Items/Plantable")]
public class Plantable : Item
{
    [Header("Plantable")]
    public Item m_HavestResult;
    public int m_GrowTime;
}
