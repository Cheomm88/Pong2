using TMPro;
using UnityEngine;

public class ScoreManger : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI scoreText;

    int playerOneGoals = 0;
    int playerTwoGoals = 0;


    void Start()
    {
        UpdateScoreLabel();
    }

    void UpdateScoreLabel()
    {
        scoreText.text = playerOneGoals + " : " + playerTwoGoals;
    }

    public void PlayerOneScores()
    { 
        playerOneGoals++;
        UpdateScoreLabel();
    }

    public void PlayerTwoScores()
    {
        playerTwoGoals++;
        UpdateScoreLabel();
    }
}
