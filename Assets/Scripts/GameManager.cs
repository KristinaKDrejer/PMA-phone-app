using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject enemyPrefab;

    [SerializeField] float spawnRate;

    bool gameStarted = false;

    int score = 0;

    public TextMeshProUGUI startGameText;

    Vector2 screenPos;

    [SerializeField] TextMeshProUGUI scoreText;

    void SpawnEnemy()
    {
        float randomX = Random.Range(0f, 1f);

        Vector2 viewPortPos = new Vector2(randomX, 1f);

        Vector2 worldPos = Camera.main.ViewportToWorldPoint(viewPortPos);

        Instantiate(enemyPrefab, worldPos,Quaternion.identity);

        score++;

        UpdateText(score);
    }

    void startSpawning()
    {
        InvokeRepeating("SpawnEnemy", 0.5f, spawnRate);
    }

    private void Update()
    {
        if (transform.GetComponent<inputSys>().IsPressing(out screenPos) && !gameStarted)
        {
            startSpawning();
            gameStarted = true;
            startGameText.gameObject.SetActive(false);

        }


        Debug.Log("Current Score:" + score);
    }


    void UpdateText(int score)
    {
        scoreText.text = score.ToString();
    }
}
