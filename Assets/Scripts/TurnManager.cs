using UnityEngine;

// SUMMARY
// So right now this one just remembers which team took the last shot. The cue ball sets it the
// second you shoot, and the portals check it to see if a ball going in is an attack or a defence.
// It's the starting point for a proper turn system later, but for now it does the job.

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
