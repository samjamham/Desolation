using System;
using UnityEngine;
using UnityEngine.UI;

public class WeatherTile : MonoBehaviour
{
    [Serializable] public struct WeatherValues
    {
        public float Value;
        public float Offset;
        public int OffsetDuration; 
    }
    public WeatherValues m_Heat;
    public WeatherValues m_Percipitation;

    /*
    public float m_HeatValue;
    public float m_HeatOffset;
    public int m_HeatOffsetDuration;

    public float m_PercipValue;
    public float m_PercipOffset;
    public int m_PercipOffsetDuration;
    */

    public Image m_Image;


    private void Start()
    {
        m_Heat.Value = UnityEngine.Random.Range(0f, 100f);
        m_Percipitation.Value = UnityEngine.Random.Range(0f, 100f);
        SetValueVisual();
    }
    public void SetValueVisual()
    {
        m_Image.color = new Color(m_Heat.Value / 100f, m_Percipitation.Value / 100f, 0.5f);
    }public void SetValueVisual(Color C)
    {
        m_Image.color = C;
    }

}
