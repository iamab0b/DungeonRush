using UnityEngine;

public class TowerWallDestroy : MonoBehaviour
{
    public GameObject tower1;
    public GameObject tower2;
    public GameObject KingTower;
    public GameObject[] walls;
    
    private TowerSpawner ts;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ts = GetComponentInChildren<TowerSpawner>();
    }

    //this is just checking if the two towers are destroyed, and if so destroy the designated wall pieces that are fed in the list
    void Update()
    {
        if(tower1==null && tower2 == null)
        {
            for (int i = 0; i < walls.Length; i++)
            {
                if(walls[i]!= null)
                {
                    Destroy(walls[i]);
                    for (int j = 0; j < ts.myTowers.Count; j++)
                    {
                        ts.myTowers[j].GetComponent<EnemyTowerController>().towerActive = true;
                    }
                    if(KingTower != null) {
                        KingTower.GetComponent<EnemyTowerController>().towerActive = true;
                    }
                }
            }
        }
    }
}
