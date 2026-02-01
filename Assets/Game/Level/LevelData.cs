using UnityEngine;

public class LevelData : MonoBehaviour
{
    [SerializeField]
    private Transform characterSpawnPoint;
    public Transform CharacterSpawnPoint => characterSpawnPoint;

    private GameObject[] enemiesOnScene;
    private OrderPuzzle[] levelPuzzles;

    private void Awake()
    {
        enemiesOnScene = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject[] levelPuzzleObjects = GameObject.FindGameObjectsWithTag("Puzzle");
        levelPuzzles = new OrderPuzzle[levelPuzzleObjects.Length];
        for (int i = 0; i < levelPuzzleObjects.Length; i++) 
        {
            levelPuzzles[i] = levelPuzzleObjects[i].GetComponent<OrderPuzzle>();
        }
    }
}
