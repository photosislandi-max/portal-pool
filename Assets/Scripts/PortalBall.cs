using UnityEngine;

// =============================================================================================
// SUMMARY
// Okay so this is kind of the brain of the whole portal thing. It sits on every ball (the red and
// blue ones and also both cue balls), and the cool idea here is that the BALL decides what happens
// when it drops into a portal, not the portal. That way there's only ever one script making the
// decision, so a ball can't accidentally get teleported twice or score and teleport at the same time.
//
// So basically, when a ball falls into a portal one of three things happens:
//   - it's a cue ball, or it fell into a portal on its own table -> it gets beamed over to the
//     partner portal on the other table
//   - it fell into the OTHER team's portal and its own team shot -> that's an attack, point scored,
//     and the ball leaves the game
//   - it fell into the other team's portal but the other team shot -> that's a defence, and the
//     ball gets sent straight back home
//
// The teleport itself (TeleportTo) is where the vector maths happens, it's explained step by step
// right above that function.
// =============================================================================================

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

    // ---------------------------------------------------------------------------------------------
    // THE TELEPORT, STEP BY STEP (the vector maths)
    //
    // So a velocity is just a vector, an arrow v = (x, y, z). The direction of the arrow is where the
    // ball is going and the length of the arrow is how fast. The whole trick of the teleport is
    // pulling that arrow apart into "which way" and "how fast", changing them, and putting it back
    // together on the other table.
    //
    //   1. Flatten it:      v.y = 0
    //      We only care about rolling along the table, not the little bit of falling into the hole,
    //      otherwise the ball would come out shooting down into the cloth.
    //
    //   2. Split it up:     speed     = |v| = sqrt(x² + z²)      (the length of the arrow)
    //                       direction = v / |v|                  (normalized = same arrow, length 1)
    //
    //   3. Flip it:         exitDirection = -direction
    //      Minus a vector = the same arrow pointing exactly the opposite way. The ball went INTO the
    //      corner, so it should come OUT of the partner corner heading back into the table.
    //
    //   4. Portal magic:    exitSpeed = max(speed, minExitSpeed)
    //      If a ball just barely trickled in, it'd come out super slow and plop right back in again,
    //      so it always comes out at least minExitSpeed fast.
    //
    //   5. Move it:         position = (exit.x, ownHeight, exit.z)
    //      Take the exit hole's world position but keep the ball's own height, so it sits on the
    //      cloth instead of spawning inside the hole.
    //
    //   6. Put it back together:   new velocity = exitDirection * exitSpeed
    //      A direction (length 1) times a number = an arrow with that exact length. Spin gets reset
    //      to zero so the ball doesn't come out doing weird curves.
    //
    // Honest limitation (coordinate systems): this all happens in WORLD space. It only works because
    // both tables face the same way and partners sit in the same corner, so "flip the arrow" is
    // correct on both tables. If a portal was rotated (like a portal you could buy and place anywhere),
    // you'd have to convert the arrow into the entry portal's LOCAL space and back out of the exit
    // portal's local space instead:
    //     localV = entry.InverseTransformDirection(v)     (world -> entry portal's own axes)
    //     exitV  = exit.TransformDirection(-localV)       (exit portal's own axes -> world)
    // ---------------------------------------------------------------------------------------------
    void TeleportTo(Portal exit)
    {
        if (exit == null)
        {
            Debug.LogWarning($"{name}: portal has no partner set.");
            return;
        }

        // 1. Remember how we were moving, but only along the table (throw away the falling part).
        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0f;

        // 2 + 3. Split into direction and speed, and flip the direction
        // (partners are the same corner and both tables face the same way, so flipping is enough).
        // Side note: if the ball was totally still, normalized gives (0,0,0) and it just pops out without moving.
        Vector3 exitDirection = -velocity.normalized;

        // 4. Portal magic: never come out slower than minExitSpeed.
        float exitSpeed = Mathf.Max(velocity.magnitude, minExitSpeed);

        // Tell the exit portal to ignore us for a moment, so we don't instantly fall back in or score.
        exit.StartCooldown();

        // 5. Move to the exit hole, keeping our own height so we sit on the cloth.
        // Both rb.position and transform.position get set so physics and the visuals agree straight away.
        Vector3 exitPosition = exit.transform.position;
        exitPosition.y = transform.position.y;
        rb.position = exitPosition;
        transform.position = exitPosition;

        // 6. Come out with the flipped direction and at least the minimum speed. No leftover spin.
        rb.linearVelocity = exitDirection * exitSpeed;
        rb.angularVelocity = Vector3.zero;
    }

    void Score()
    {
        ScoreManager.AddPoint(team);
        gameObject.SetActive(false);
    }
}
