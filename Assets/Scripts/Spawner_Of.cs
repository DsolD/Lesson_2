using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner_Of : MonoBehaviour
{
    [Header("Настройки спавна")]
    public GameObject[] objectToSpawn; // Префаб объекта
    public int count = 10;           // Количество объектов
    public Vector3 areaSize = new Vector3(20f, 0f, 20f); // Размер области (x, y, z)
    public int _i;

    void Start()
    {
        SpawnObjects();
    }

    void SpawnObjects()
    {
        for (int _i = 0; _i < count; _i++)
        {
            // Расчет случайной позиции в пределах области
            Vector3 randomPos = new Vector3(
                Random.Range(-areaSize.x / 2, areaSize.x / 2),
                0, // Высота (можно изменить, если спавн не на плоскости)
                Random.Range(-areaSize.z / 2, areaSize.z / 2)
            );
            GameObject prefab = objectToSpawn[Random.Range(0, objectToSpawn.Length)];
            // Спавн объекта с учетом позиции спавнера
            Instantiate(prefab, randomPos, Quaternion.identity);
        }
        Invoke("Restart_Spawn", 360);

    }

    // Визуализация области спавна в редакторе
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, areaSize);
    }


    void Restart_Spawn()
    {
        _i = 0;
        SpawnObjects();
    }

}
