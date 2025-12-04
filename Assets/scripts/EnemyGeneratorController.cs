using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGeneratorController : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject enemyPrefabs;
    public float generatorTimer = 1.75f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void CreateEnemy() {
        Instantiate(enemyPrefabs, transform.position, Quaternion.identity);
    }

    public void StartGenerator() {
        InvokeRepeating("CreateEnemy", 0f, generatorTimer);
    }

    public void CancelGenerator() {
        CancelInvoke("CreateEnemy");
    }
}
