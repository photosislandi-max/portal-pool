using UnityEngine;

// Put this on every ball that can go through portals.
// The BALL decides what happens when it falls into a portal:
//   I'm a cue ball                      -> always teleport (cue balls can't score)
//   my team == portal's table           -> teleport to the partner portal on the other table
//   my team != portal's table, and...
//      my team shot (attack)            -> point for my team, ball leaves play
//      the other team shot (defend)     -> teleport back to my own table
[RequireComponent(typeof(Rigidbody))]
public class PortalBall : MonoBehaviour
{
    public Team team;
    public float minExitSpeed = 2f;   // "portal magic": never come out slower than this

    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnTriggerEnter(Collider other)
    {
        // Did we touch a portal? (null if it was a rail, another ball, ...)
        Portal portal = other.GetComponent<Portal>();
        if (portal == null) return;

        // We just came OUT of this portal - ignore it.
        if (!portal.IsReady) return;

        if (team == Team.Cue || portal.table == team)
            TeleportTo(portal.partner);          // cue ball, or my own table: off to the other table
        else if (TurnManager.currentTeam == team)
            Score();                             // attack: my team knocked me into their portal
        else
            TeleportTo(portal.partner);          // defend: they knocked me in, so I go back home
    }

    void TeleportTo(Portal exit)
    {
        if (exit == null)
        {
            Debug.LogWarning($"{name}: portal has no partner set.");
            return;
        }

        // 1. Remember how we were moving, but only along the table.
        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0f;

        // 2. Flip the direction (partners are the same corner, both tables face the same way).
        Vector3 exitDirection = -velocity.normalized;
        float exitSpeed = Mathf.Max(velocity.magnitude, minExitSpeed);

        // 3. Tell the exit portal to ignore us for a moment, so we don't instantly score.
        exit.StartCooldown();

        // 4. Move to the exit hole, keeping our own height so we sit on the cloth.
        Vector3 exitPosition = exit.transform.position;
        exitPosition.y = transform.position.y;
        rb.position = exitPosition;
        transform.position = exitPosition;

        // 5. Come out with the flipped direction and at least the minimum speed.
        rb.linearVelocity = exitDirection * exitSpeed;
        rb.angularVelocity = Vector3.zero;
    }

    void Score()
    {
        ScoreManager.AddPoint(team);
        gameObject.SetActive(false);
    }
}
