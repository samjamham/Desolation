using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class StencilComputation : MonoBehaviour
{
    enum WeatherType
    {
        Clear,
        Clouds,
        Fog,
        Wind,
        Gales,
        Rain,
        Showers,
        Thunder,
        ThuderStorms,
        DustStorm,
        HeatWave,
        Snow,
        Blizzard
    }
    public WeatherTile[] m_WeatherTiles;
    [SerializeField, Range(1,50)] private int width, height;
    public float m_HeatTrend, m_PercipitationTrend;


    public void OnCycleChange()
    {
        for (int j = 0; j < height; j++)
        {
            for (int i = 0; i < width; i++)
            {
                ref WeatherTile WT = ref m_WeatherTiles[(j * 12) + i];


                List<float> neighboursHeat = new List<float>();
                List<float> neighboursPercip = new List<float>();
                neighboursHeat.Add(WT.m_HeatValue);
                neighboursPercip.Add(WT.m_PercipValue);

                neighboursHeat.Add(m_HeatTrend);
                neighboursPercip.Add(m_PercipitationTrend);
                // hate all of this VVVV
                ref WeatherTile neighbourWT = ref WT; //C# does not like blank refs >:(
                if (i != 0)
                {
                    neighbourWT = ref m_WeatherTiles[(j * 12) + (i - 1)];
                    AddNeighbour(neighboursHeat, neighboursPercip, ref neighbourWT);
                } 
                if (i != width - 1)
                {
                    neighbourWT = ref m_WeatherTiles[(j * 12) + (i + 1)];
                    AddNeighbour(neighboursHeat, neighboursPercip, ref neighbourWT);
                }
                if (j !=0)
                {
                    neighbourWT = ref m_WeatherTiles[((j - 1) * 12) + i];
                    AddNeighbour(neighboursHeat, neighboursPercip, ref neighbourWT);
                }
                if (j != height - 1)
                {
                    neighbourWT = ref m_WeatherTiles[((j + 1) * 12) + i];
                    AddNeighbour(neighboursHeat, neighboursPercip, ref neighbourWT);
                }
                // hate stop

                WT.m_HeatValue = neighboursHeat.Average();
                WT.m_HeatValue += WT.m_HeatOffset * WT.m_HeatOffsetDuration;
                WT.m_HeatOffsetDuration = Mathf.Max(0, WT.m_HeatOffsetDuration - 1);
                WT.m_HeatValue = Mathf.Clamp(WT.m_HeatValue, 0, 100);

                WT.m_PercipValue = neighboursPercip.Average();
                WT.m_PercipValue += WT.m_PercipOffset * WT.m_PercipOffsetDuration;
                WT.m_PercipOffsetDuration = Mathf.Max(0, WT.m_PercipOffsetDuration - 1);
                WT.m_PercipValue = Mathf.Clamp(WT.m_PercipValue, 0, 100);
                WT.SetValueVisual();


                //Random offsets
                int RandomOffset = Random.Range(1, 100);
                if (RandomOffset % 33 == 0)
                {
                    WT.m_HeatOffset = Random.Range(-15f,15f);
                    WT.m_HeatOffsetDuration = Random.Range(1, 5);
                }

                RandomOffset = Random.Range(1, 100);
                if (RandomOffset % 33 == 0)
                {
                    WT.m_PercipOffset = Random.Range(-15f,15f);
                    WT.m_PercipOffsetDuration = Random.Range(1, 5);
                }
            }
        }
    }

    private void AddNeighbour(in List<float> Heat, in List<float> Percip, ref WeatherTile neighbourWT)
    {
        Heat.Add(neighbourWT.m_HeatValue + ((neighbourWT.m_HeatOffset * 0.5f) * Mathf.Max(0, neighbourWT.m_HeatOffsetDuration)));
        Percip.Add(neighbourWT.m_PercipValue + ((neighbourWT.m_PercipOffset * 0.5f) * Mathf.Max(0, neighbourWT.m_PercipOffsetDuration)));
    }
}
