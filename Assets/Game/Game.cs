using UnityEngine;

public class Game : MonoBehaviour
{
    public static Game Instance;

    public SpellDataBase SpellDB;

    public LevelManager LevelManager;

    public Player Player;

    private void Awake()
    {
        if (Instance != null) 
        {
            Destroy(gameObject);
        }

        else
        {
            Instance = this;
            DontDestroyOnLoad(Instance);
            AssureGameComponents(); 
        }
    }

    private void AssureGameComponents()
    {
        Inventory.Instance.Initialize();
        // If Game instance is created because no game object was found this get component call makes no sense
        // because will spell DB will be empty
        if (SpellDB == null)
        {
            SpellDB = GetComponentInChildren<SpellDataBase>();
        }

        if (LevelManager == null)
        {
            LevelManager = GetComponentInChildren<LevelManager>();
        }

        if (Player == null)
        {  
            Player = GetComponentInChildren<Player>(); 
        }
    }
}