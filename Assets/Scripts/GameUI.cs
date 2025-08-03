using TMPro;
using UnityEngine;

public class GUI : MonoBehaviour
{
    public GameObject scoreText;
    public int score;

    public Enemy enemy;

    void Start()
    {

    }

    void Update()
    {
        scoreText.GetComponent<TMP_Text>().text = "Score: " + score;
    }
}
