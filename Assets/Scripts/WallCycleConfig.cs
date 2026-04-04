using System.IO;
using UnityEngine;

[CreateAssetMenu(fileName = "WallCycleConfig", menuName = "Wall Cycle Config")]
public class WallCycleConfig : ScriptableObject
{
    [System.Serializable]
    public struct WallState
    {
        public string name;
        public int layer;       
        public Color color;      
    }

    public WallState[] states;        

    public int GetNextIndex(int currentIndex)
    {
        return (currentIndex + 1) % states.Length;
    }

    public Color GetColorByLayer(int layer, Color defaultColor)
    {
        foreach (var state in states)
        {
            if (state.layer == layer) return state.color;
        }
        return defaultColor;
    }
    public bool HitPhasableOrMaterialWall(int layerNumber)
    {
        for (int i = 0; i < states.Length; i++)
        {
            if (states[i].layer == layerNumber)
            {
                return true;
            }
        }
        return false;
    }

    
}