using UnityEngine;
using UnityEngine.UI;

public class WeatherTile : MonoBehaviour
{
    struct WeatherValues
    {
        float Value;
        float Offset;
        int OffsetDuration; 
    }
    WeatherValues Heat;
    WeatherValues Percipitation;

    public float m_HeatValue;
    public float m_HeatOffset;
    public int m_HeatOffsetDuration;

    public float m_PercipValue;
    public float m_PercipOffset;
    public int m_PercipOffsetDuration;


    public Image m_Image;


    private void Start()
    {
        m_HeatValue = Random.Range(0f, 100f);
        m_PercipValue = Random.Range(0f, 100f);
        SetValueVisual();
    }
    public void SetValueVisual()
    {
        m_Image.color = new Color(m_HeatValue / 100f, m_PercipValue / 100f, 0.5f);
    }public void SetValueVisual(Color C)
    {
        m_Image.color = C;
    }

}
