using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class TowerSpawner : MonoBehaviour
{
    private GameObject player;
    public int level = 1;
    public List<GameObject> towers;
    public int towersToSpawn = 10;
    public List<GameObject> myTowers;

    public EnemyTowerController wallTower1;
    public EnemyTowerController wallTower2;

    public int spawnArea = 50;
    public int distance = 5;
    private GameObject[] spawned;
    private int trys = 500;
    private int  m = 0;
    private bool spawnBool = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        level = PlayerVariables.instance.currLevel;
    }

    //spawns towers if corresponding towers are destroyed and wall falls
    void Update()
    {
        if(!spawnBool)
        {
            if (wallTower1.isdead() && wallTower2.isdead())
            {
                spawnBool = true;
                spawnTower();
            }
        }
    }
    
    //spawns towers based on the current level and ensures they do not overlap, does a certain amount of towers based on level
    void spawnTower()
    {
        level = PlayerVariables.instance.currLevel;
        towersToSpawn = (level) * 3;
        if (towersToSpawn > 15)
        {
            towersToSpawn = 12;
        }

        spawned = new GameObject[towersToSpawn];
        for (int i = 0; i < towersToSpawn; i++)
        {
            //Get random tower from prefabs
            int towType = Random.Range(0, towers.Count);
            float towHeight = 0f;
            GameObject currItem = towers[towType];
            if (towType == 0) towHeight = 5f;
            if (towType == 1) towHeight = 11f;
            if (towType == 2) towHeight = 6f;
            int curr = 0;
            //Make a while loop to check if two towers collide and try placing randomly until they dont
            while (curr < trys)
            {
                Collider collider = currItem.GetComponent<Collider>();
                //Get Random Locations for X and Z
                float locationX = Random.Range(-spawnArea, spawnArea);
                float locationZ = Random.Range(-spawnArea, spawnArea);
                
                Vector3 spawn = new Vector3(transform.position.x + locationX, transform.position.y + towHeight, +locationZ + transform.position.z);
                currItem.transform.position = spawn;
                bool place = true;
                myTowers.Add(currItem);
                //Loop through all the Game Objects Currently Placed
                for (int j = 0; j < m; j++)
                {
                    GameObject currItem2 = spawned[j];
                    //If they collide stop dont place
                    //
                    if(distance > 0)
                    {
                        if ( Vector3.Distance(spawn,currItem2.transform.position) < distance)
                        {
                            place = false;
                            break;
                        }
                    }

                }
                //Place the objects in the world.
                if (place)
                {
                    GameObject tower = Instantiate(currItem, spawn, Quaternion.identity);
                    EnemyTowerController controller = tower.GetComponent<EnemyTowerController>();
                    EnemyTower temp =Instantiate(controller.myself);
                    temp.health *= (level /36f)+1;
                    temp.atkDamage *= (level /12f)+1;
                    temp.atkRange *= (level /20f)+1;
                    controller.myself = temp;
                    tower.GetComponent<EnemyTowerController>().myself = temp;
                    Rigidbody rb = tower.GetComponent<Rigidbody>();
                    rb.useGravity = false;
                    rb.isKinematic = true;
                    spawned[m] = tower;
                    curr = trys;
                    m++;
                }
                curr++;
            }
        }
        
    }
    }
