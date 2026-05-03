using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Soil_Grow_Plant : MonoBehaviour
{
    [Header("Стадии роста")]
    public GameObject[] growthStages; // Массив моделей: 0-семя, 1-росток, 2-зрелый
    [Header("Время между стадиями")]
    public float timeBetweenStages = 5f; // Время между стадиями
    private int currentStage = 0;
    private GameObject currentModel;

    public Transform _Attach;

    bool _Isplant = false;

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("seed") && _Isplant == false)
        {
            // Создаем первую стадию
            SpawnStage(0);
            StartCoroutine(Grow());
            _Isplant=true;
        }
    }

    IEnumerator Grow()
    {
        for (int i = 0; i < growthStages.Length - 1; i++)
        {
            yield return new WaitForSeconds(timeBetweenStages);

            // Удаляем старую модель и создаем новую
            Destroy(currentModel);
            currentStage++;
            SpawnStage(currentStage);
        }
    }

    private void Update()
    {
        if (currentStage == 2 &&  _Isplant == true)
        {
            _Isplant = false;
            currentModel.transform.parent = null;
            currentStage = 0;

        }
    }

    void SpawnStage(int stage)
    {
        currentModel = Instantiate(growthStages[stage], _Attach.position, transform.rotation);

    }
}
