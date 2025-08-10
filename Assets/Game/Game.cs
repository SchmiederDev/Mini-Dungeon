using UnityEngine;

public class Game : MonoBehaviour
{
    private static Game instance;
    public static Game Instance
    {
        get 
        { 
            if (instance == null)
            {
                instance = new GameObject("Game").AddComponent<Game>();
                DontDestroyOnLoad(instance);
            }
            return instance; 
        }
    }

    [SerializeField]
    private SpellDataBase spellDB;
    public SpellDataBase SpellDB => spellDB;

    private void Awake()
    {
        Inventory.Instance.Initialize();

        // If Game instance is created because no game object was found this get component call makes no sense
        // because will spell DB will be empty
        if (spellDB == null)
        {
            spellDB = GetComponentInChildren<SpellDataBase>();
        }
    }
}