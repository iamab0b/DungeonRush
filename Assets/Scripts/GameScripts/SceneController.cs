using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    //get prefabs for various prefabs and ui elements
    public GameObject playerPrefab;
    public GameObject playerUIPrefab;
    public GameObject deathScreenPrefab;
    public GameObject winScreenPrefab;
    public GameObject cheatScreenPrefab;

    private Scene currScene;
    private Component[] components;

    GameObject playerInstance;
    GameObject playerUIInstance;
    GameObject deathScreenInstance;
    GameObject winScreenInstance;
    GameObject cheatScreenInstance;
    bool hasStartedRun = false;
    private int currentLevel = 1;
    private PlayerVariables pv;
    private string currentScene;

    void Start()
    {
        currScene = SceneManager.GetActiveScene();
        checkScene(currScene.name);
    }

    void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
    }
    //instantiates all of the things that shouldnt be destroyed on scene load.
    // also the player so it saves the playervariables and movement and such
    public void StartGame()
    {
        if (!hasStartedRun)
        {
            hasStartedRun = true;

            playerInstance = Instantiate(playerPrefab);
            DontDestroyOnLoad(playerInstance);

            playerUIInstance = Instantiate(playerUIPrefab);
            DontDestroyOnLoad(playerUIInstance);
            playerUIInstance.SetActive(true);

            deathScreenInstance = Instantiate(deathScreenPrefab);
            DontDestroyOnLoad(deathScreenInstance);
            deathScreenInstance.SetActive(false);

            winScreenInstance = Instantiate(winScreenPrefab);
            DontDestroyOnLoad(winScreenInstance);
            winScreenInstance.SetActive(false);

            cheatScreenInstance = Instantiate(cheatScreenPrefab);
            DontDestroyOnLoad(cheatScreenInstance);

            pv = PlayerVariables.instance;
        }
        currentScene = "DungeonCrawler";
        LoadScene("DungeonCrawler");
    }

    //loads the desired scene from the strings and uses checkscene add anything that is required in the new scene
    public void LoadScene(string name)
    {
        components = GetComponents<Component>();
        foreach (Component c in components)
        {
            if (c is Transform || c is SceneController)
            {
                continue;
            }
            Destroy(c);
        }
        currentScene = name;
        SceneManager.LoadScene(name);
        currScene = SceneManager.GetActiveScene();
        checkScene(name);
    }
    //read above
    void checkScene(string name)
    {
        if (name == "DungeonCrawler")
        {
            this.gameObject.AddComponent<DungeonMasterScript>();
            this.gameObject.AddComponent<CheckCheat>();
            pv.setHealth(pv.getmaxhealth());
        }
        else if (name == "TowerRush")
        {
            this.gameObject.AddComponent<TowerMasterScript>();
            this.gameObject.AddComponent<CheckCheat>();
            pv.setHealth(pv.getmaxhealth());
        } else if (name == "ShopScene") {
            this.gameObject.AddComponent<CheckCheat>();
            pv.setHealth(pv.getmaxhealth());
        }
    }
    //destroys all of the things that are carried over between scenes, and gives a fresh start at the main menu
    public void ReturnToMainMenu()
    {
        Destroy(playerInstance);
        playerInstance = null;

        Destroy(playerUIInstance);
        playerUIInstance = null;

        Destroy(deathScreenInstance);
        deathScreenInstance = null;

        Destroy(winScreenInstance);
        winScreenInstance = null;

        Destroy(cheatScreenInstance);
        cheatScreenInstance = null;

        Destroy(this.gameObject);

        hasStartedRun = false;

        LoadScene("StartMenu");
    }

    //changes the current level and reloads the current scene
    public void changeLevel(int level)
    {
        pv.currLevel = level;
        currentLevel = level;

        LoadScene(currentScene);
    }

}
