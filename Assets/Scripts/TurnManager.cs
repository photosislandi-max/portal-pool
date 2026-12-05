using UnityEngine;

// Whose shot is it? For now this is just "the team that shot last",
// set by the cue ball the moment it shoots. The real turn system will build on this later.
// Put this on the same "GameManager" object as ScoreManager so Awake resets it.
public class TurnManager : MonoBehaviour
{
    public static Team currentTeam;

    void Awake()
    {
        // White (Red team) always starts. Static values don't reset by themselves.
        currentTeam = Team.Red;
    }
}
