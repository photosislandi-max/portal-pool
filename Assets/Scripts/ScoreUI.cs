using TMPro;
using UnityEngine;

// SUMMARY
// This is the little score text you see in the game. Every frame it just asks the ScoreManager
// "hey, what's the score?" and writes it into the text. It's not the most efficient way to do it
// (it updates even when nothing changed), but for one tiny text it's totally fine and super easy.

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
