using UnityEngine;
using System.Collections.Generic;

public class PoolManager : MonoBehaviour
{
    // Singleton: Her yerden ulaşabilmemiz için
    public static PoolManager Instance;

    // Her prefab türü için ayrı bir havuz (kuyruk) tutuyoruz
    private Dictionary<string, Queue<GameObject>> poolDictionary;

    void Awake()
    {
        // Singleton ayarı
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        poolDictionary = new Dictionary<string, Queue<GameObject>>();
    }

    public GameObject SpawnFromPool(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        // Prefabın adını anahtar (Key) olarak kullanıyoruz
        string poolKey = prefab.name;

        // Eğer bu prefab için henüz havuz yoksa, oluştur
        if (!poolDictionary.ContainsKey(poolKey))
        {
            poolDictionary.Add(poolKey, new Queue<GameObject>());
        }

        // Havuzda kullanılabilir (pasif) obje var mı?
        if (poolDictionary[poolKey].Count > 0)
        {
            GameObject objectToSpawn = poolDictionary[poolKey].Dequeue();

            // Obje sahnede silinmiş olabilir (Destroy edilmişse), kontrol et
            if (objectToSpawn != null)
            {
                objectToSpawn.SetActive(true);
                objectToSpawn.transform.position = position;
                objectToSpawn.transform.rotation = rotation;
                return objectToSpawn;
            }
        }

        // Havuz boşsa veya havuz yoksa, yeni bir tane yarat (Instantiate)
        GameObject newObj = Instantiate(prefab, position, rotation);
        newObj.name = prefab.name; // Adını düzelt ki havuz karışmasın (Clone yazısını önlemek için)
        return newObj;
    }

    public void ReturnToPool(GameObject objectToReturn)
    {
        objectToReturn.SetActive(false); // Objeyi kapat
        string poolKey = objectToReturn.name; // Adına göre havuza geri koy

        if (!poolDictionary.ContainsKey(poolKey))
        {
            poolDictionary.Add(poolKey, new Queue<GameObject>());
        }

        poolDictionary[poolKey].Enqueue(objectToReturn);
    }
}