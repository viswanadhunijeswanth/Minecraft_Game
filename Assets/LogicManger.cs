using UnityEngine;
using UnityEngine.UI;

public class LogicManger : MonoBehaviour
{
    public int playerScore;
    public Text scoreText;

    [ContextMenu("Click to More Score")]
    public void addScore()
    {
        
        playerScore = playerScore + 1;
        scoreText.text = playerScore.ToString();
    
    }
    

}
