using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlanterUI : FirstPersonInteractableUI
{
    [SerializeField] private GameObject m_PlantableLayout;
    [SerializeField] private GameObject m_PlantableLayoutElementPrefab;
    [SerializeField] private StorageManager m_StorageManager;
    public Planter m_Planter;
    [SerializeField] Button m_Close;
    public override void DisplayUI()
    {
        m_DisplayEvent.Invoke();
        ClearDisplay();
        foreach (KeyValuePair<Item, int> item in m_StorageManager.m_Items)
        {
            if (item.Key is not Plantable)
                continue;
            CreateItemDisplay(item);
        }
    }
    public override void HideUI()
    {
        m_HideEvent.Invoke();
    }

    private void CreateItemDisplay(KeyValuePair<Item, int> item)
    {
        GameObject prefab = GameObject.Instantiate(m_PlantableLayoutElementPrefab, m_PlantableLayout.transform); //Create a layout element as a child of the layout group. The group will automatically resize to fit
        prefab.GetComponent<LayoutElementItem>().SetItem(item.Key);
        prefab.GetComponent<LayoutElementItem>().SetStackSize(item.Value);
        prefab.GetComponent<ToolTipTriggerUI>().SetHeader(item.Key.name);
        prefab.GetComponent<ToolTipTriggerUI>().SetBody("");
        Plantable P = item.Key as Plantable;
        prefab.GetComponent<Button>().onClick.AddListener(delegate { m_Planter.SetPlantable(P); });
        prefab.GetComponent<Button>().onClick.AddListener(delegate { m_Close.onClick.Invoke(); });
    }

    private void ClearDisplay()
    {
        for (int i = m_PlantableLayout.transform.childCount - 1; i >= 0; i--)
        {
            Destroy(m_PlantableLayout.transform.GetChild(i).gameObject);
        }
    }
}
