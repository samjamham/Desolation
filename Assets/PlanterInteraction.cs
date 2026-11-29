using UnityEngine;

public class PlanterInteraction : FirstPersonInteraction_UI
{

    [SerializeField] private Planter m_Planter;
    public override void Interact()
    {
        Debug.Log("Hi I'm a Planter");
        if (m_Planter.AttemptToHarvest())
        {
            return;
        }
        PlanterUI PUI = m_UserInterface as PlanterUI; //Gross this is bad. not very :3 of me
        PUI.m_Planter = m_Planter;
        DisplayUI();
    }
    protected override void DisplayUI()
    {
        if (m_Planter.m_HasPlant)
        {
            return;
        }
        base.DisplayUI();
    }
}
