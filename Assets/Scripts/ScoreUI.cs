using TMPro;
using UnityEngine;

// Put this on a TextMeshPro text (on a world-space canvas).
// Polling: every frame it reads the scores and writes them into the text.
public class ScoreUI : MonoBehaviour
{
    public TMP_Text scoreText;

    void Update()
    {
        scoreText.text = $"Red {ScoreManager.redScore}  - Blue {ScoreManager.blueScore}";
    }
}
