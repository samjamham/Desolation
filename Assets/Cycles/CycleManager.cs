using System;
using UnityEngine;
using UnityEngine.Events;

public class CycleManager : MonoBehaviour
{
    public static CycleManager s_Instance { get; private set; }
    [SerializeField] private int m_AdditionalCycs = 0;


    public int m_CyclePhase { get; private set; }
    public int m_CycleDay { get; private set; }

    public UnityEvent<bool> m_CycleProgess;
    public UnityEvent m_DayProgess;

    [Header("Skybox")]
    [SerializeField] private Material m_SkyDay;
    [SerializeField] private Material m_SkyNight;
    [SerializeField] private Light m_DirectonalLight;
    [SerializeField] private float m_DayIntensity, m_nightIntensity;
    [SerializeField] private Color m_DayColour, m_nightColour;
    public enum CycleType
    {
        CycleDay,
        CycleNight
    }
    private void Awake()
    {
        s_Instance = this;
    }

    private void Start()
    {
        SetCycle(0,0); //DEBUG ONLY
        if (m_CycleProgess == null)
            m_CycleProgess = new UnityEvent<bool>();
        if (m_DayProgess == null)
            m_DayProgess = new UnityEvent();
        RenderSettings.skybox = m_SkyDay;
    }
    public void SetCycle(int Phase, int Day)
    {
        m_CyclePhase = Phase;
        m_CycleDay = Day;
        Debug.Log($"Cycle:{m_CyclePhase}, Day:{m_CycleDay}");
    }

    public void ProgressToNextCycle()   {
        bool IsNight = false;
        SetSkyboxNight();
        m_CyclePhase++;
        if (m_CyclePhase > 1 + m_AdditionalCycs)
        {
            m_CycleDay++;
            m_CyclePhase = 0;
            IsNight = true;
            SetSkyboxDay();
            ProgressToNextDay();
        }
        Debug.Log($"Cycle:{m_CyclePhase}, Day:{ m_CycleDay}");
        m_CycleProgess.Invoke(IsNight);
    }
    public void ProgressToNextDay()
    {
        m_DayProgess.Invoke();
    }



    void SetSkyboxDay()
    {
        RenderSettings.skybox = m_SkyDay;
        RenderSettings.ambientIntensity = 1f;
        m_DirectonalLight.intensity = 1f;
        m_DirectonalLight.color = m_DayColour;
        m_DirectonalLight.transform.rotation = Quaternion.Euler(UnityEngine.Random.Range(50, 130), 0, 0);
    }
    void SetSkyboxNight()
    {
        RenderSettings.skybox = m_SkyNight;
        RenderSettings.ambientIntensity = 0.25f;
        m_DirectonalLight.intensity = 0.3f;
        m_DirectonalLight.color = m_nightColour;
        m_DirectonalLight.transform.rotation = Quaternion.Euler(UnityEngine.Random.Range(50, 130), 0, 0);
    }
}
