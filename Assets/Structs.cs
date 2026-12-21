using System;
using UnityEngine;

public class Structs
{
    [Serializable]
    public struct ScavParty
    {
        public Dweller[] dwellers;
        public int remainingFood;
        public int remainingWater;
    }

    [Serializable]
    public struct ItemStack
    {
        public Item item;
        public int stackSize;
    }

    [Serializable]
    public struct DwellerStats
    {
        [Range(0, 100)] public int stat_Health;
        [Range(0, 100)] public float stat_DangerCounter;
        [Range(0, 100)] public int stat_Perception;
        [Range(0, 100)] public int stat_CarryCapacity;
        [Range(0, 100)] public int m_Stat5;
        [Range(0, 100)] public int m_Stat6;

        public static DwellerStats operator +(DwellerStats A, DwellerStats B)
        {
            DwellerStats C = new DwellerStats();
            C.stat_Health = A.stat_Health + B.stat_Health;
            C.stat_DangerCounter = A.stat_DangerCounter + B.stat_DangerCounter;
            C.stat_Perception = A.stat_Perception + B.stat_Perception;            
            C.stat_CarryCapacity = A.stat_CarryCapacity + B.stat_CarryCapacity;
            C.m_Stat5 = A.m_Stat5 + B.m_Stat5;
            C.m_Stat6 = A.m_Stat6 + B.m_Stat6;

            return C;
        }
    }
}
