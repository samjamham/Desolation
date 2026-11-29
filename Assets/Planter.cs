using NUnit.Framework;
using Unity.Hierarchy;
using UnityEngine;

public class Planter : MonoBehaviour
{
    public bool m_HasPlant { get; private set; }
    public bool m_ReadyToHarvest { get; private set; }
    public Plantable m_Plantable;
    private int m_GrowthTimer = 0;
    [SerializeField] private StorageManager m_StorageManager;


    private void Start()
    {
        GameObject.FindGameObjectWithTag("CycleManager").GetComponent<CycleManager>().m_DayProgess.AddListener(OnDayChange);
    }
    private void OnApplicationQuit()
    {
        GameObject.FindGameObjectWithTag("CycleManager").GetComponent<CycleManager>().m_DayProgess.RemoveListener(OnDayChange);
    }

    void OnDayChange()
    {
        if (!m_HasPlant)
        {
            Debug.Log("Still Growing");
            return;
        }

        m_GrowthTimer--;
        if (m_GrowthTimer <= 0)
        {
            m_ReadyToHarvest = true;
            Debug.Log("ReadyToHarvest");
        }
    }

    public bool AttemptToHarvest()
    {
        if (!m_HasPlant)
            return false;
        if (!m_ReadyToHarvest)
        {
            CancelGrowth();
            return false;
        }

        m_HasPlant = false;
        m_ReadyToHarvest = false;
        m_StorageManager.AddItem(m_Plantable.m_HavestResult);
        m_Plantable = null;

        return true;
    }

    public void SetPlantable(Plantable P)
    {
        m_Plantable = P;
        m_HasPlant = true;
        m_ReadyToHarvest = false;
        m_GrowthTimer = P.m_GrowTime;
        m_StorageManager.RemoveItem(P);
    }
    public void CancelGrowth()
    {
        m_HasPlant = false;
        m_ReadyToHarvest = false;
        m_Plantable = null;
    }
}
