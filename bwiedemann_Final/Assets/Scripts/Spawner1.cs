using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner1 : MonoBehaviour
{
    public GameObject gasdoughnutPrefab;
    public GameObject oiiacatPrefab;
    public float spawnCycle = .8f;

    GameManager manager;
    float elapsedTime;
    bool spawnGasDoughnut = true;

    void Start()
    {
        manager = GetComponent<GameManager>();
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;
        if (elapsedTime > spawnCycle)
        {
            GameObject temp;
            if (spawnGasDoughnut)
                temp = Instantiate(gasdoughnutPrefab) as GameObject;
            else
                temp = Instantiate(oiiacatPrefab) as GameObject;

            Vector3 position = temp.transform.position;
            position.x = Random.Range(-3f, 3f);
            temp.transform.position = position;

            Collidable col = temp.GetComponent<Collidable>();
            col.manager = manager;

            elapsedTime = 0;
            spawnGasDoughnut = !spawnGasDoughnut;
        }
    }
}
