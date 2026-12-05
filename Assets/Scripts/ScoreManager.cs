using UnityEngine;

// SUMMARY
// So this one is super simple, it just keeps track of the score for Red and Blue. Whenever a ball
// scores, PortalBall calls AddPoint and the right team gets a point. Cue balls can't score, so if one
// somehow ends up here it just gets ignored. The scores are static, which basically means there's
// only ever one of each and any script can just grab them, which is pretty handy for the UI.

// Holds the two scores. Static = they belong to the class, not to an object,
// so there is exactly one redScore/blueScore and any script can reach them.
// Put this on one empty GameObject in the scene (e.g. "GameManager") so Awake resets the scores.
public class ScoreManager : MonoBehaviour
{
    public static int redScore;
    public static int blueScore;

    void Awake()
    {
        // Static values don't belong to the scene, so they don't reset by themselves.
        redScore = 0;
        blueScore = 0;
    }

    public static void AddPoint(Team team)
    {
        if (team == Team.Red)
            redScore++;
        else if (team == Team.Blue)
            blueScore++;
        else
            return; // Cue balls never score

        Debug.Log($"{team} scores! Red {redScore} - {blueScore} Blue");
    }
}
