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
        //Clear,        Clouds,        Fog,        Wind,        Gales,        Rain,        Showers,        Thunder,        ThuderStorms,        DustStorm,        HeatWave,        Snow,        Blizzard
        Snow,
        Rain,
        Thunder,
        Frost,
        Clouds,
        HeatWave,
        Fog,
        Clear,
        Drought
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
                neighboursHeat.Add(WT.m_Heat.Value);
                neighboursPercip.Add(WT.m_Percipitation.Value);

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

                WT.m_Heat.Value = neighboursHeat.Average();
                WT.m_Heat.Value += WT.m_Heat.Offset * WT.m_Heat.OffsetDuration;
                WT.m_Heat.OffsetDuration = Mathf.Max(0, WT.m_Heat.OffsetDuration - 1);
                WT.m_Heat.Value = Mathf.Clamp(WT.m_Heat.Value, 0, 100);

                WT.m_Percipitation.Value = neighboursPercip.Average();
                WT.m_Percipitation.Value += WT.m_Percipitation.Offset * WT.m_Percipitation.OffsetDuration;
                WT.m_Percipitation.OffsetDuration = Mathf.Max(0, WT.m_Percipitation.OffsetDuration - 1);
                WT.m_Percipitation.Value = Mathf.Clamp(WT.m_Percipitation.Value, 0, 100);
                WT.SetValueVisual();


                //Random offsets
                int RandomOffset = Random.Range(1, 100);
                if (RandomOffset % 33 == 0)
                {
                    WT.m_Heat.Offset = Random.Range(-15f,15f);
                    WT.m_Heat.OffsetDuration = Random.Range(1, 5);
                }

                RandomOffset = Random.Range(1, 100);
                if (RandomOffset % 33 == 0)
                {
                    WT.m_Percipitation.Offset = Random.Range(-15f,15f);
                    WT.m_Percipitation.OffsetDuration = Random.Range(1, 5);
                }
            }
        }
    }

    private void AddNeighbour(in List<float> Heat, in List<float> Percip, ref WeatherTile neighbourWT)
    {
        Heat.Add(neighbourWT.m_Heat.Value + ((neighbourWT.m_Heat.Offset * 0.5f) * Mathf.Max(0, neighbourWT.m_Heat.OffsetDuration)));
        Percip.Add(neighbourWT.m_Percipitation.Value + ((neighbourWT.m_Percipitation.Offset * 0.5f) * Mathf.Max(0, neighbourWT.m_Percipitation.OffsetDuration)));
    }
}
