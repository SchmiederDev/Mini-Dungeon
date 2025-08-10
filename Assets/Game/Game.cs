using UnityEngine;

public class Game : MonoBehaviour
{
    public static Game Instance;

    public SpellDataBase SpellDB;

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
            Inventory.Instance.Initialize();
            // If Game instance is created because no game object was found this get component call makes no sense
            // because will spell DB will be empty
            if (SpellDB == null)
            {
                SpellDB = GetComponentInChildren<SpellDataBase>();
            }
        }
    }
}