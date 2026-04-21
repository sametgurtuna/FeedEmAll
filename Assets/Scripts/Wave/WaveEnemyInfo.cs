// WaveEnemyInfo.cs
using System;
using UnityEngine;
using static EnemySpawner;

[Serializable]
public class WaveEnemyInfo
{
    public EnemyType type;
    public GameObject prefab;
    public int count = 1;
}
