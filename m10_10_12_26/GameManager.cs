using UnityEngine;
using TMPro;
public class GameManager : MonoBehaviour
{
public static GameManager instance;
public TextMeshProUGUI scoreText;
public int targetScore = 100;
private int score = 0;
void Awake()
{
instance = this;
}
public void AddScore(int points)
{
score += points;
scoreText.text = "Score: " + score;
if (score >= targetScore)
{
Time.timeScale = 0f;
scoreText.text = "Score: " + score + " - ΤΕΛΟΣ!";
}
}
}
