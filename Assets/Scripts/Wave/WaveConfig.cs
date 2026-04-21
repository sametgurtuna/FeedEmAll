using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class WaveConfig
{
    public List<EnemyInfo> enemies;
}

[System.Serializable]
public class EnemyInfo
{
    public GameObject prefab;
    public int count;
}