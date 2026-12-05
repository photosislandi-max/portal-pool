using UnityEngine;
using UnityEngine.InputSystem;

// =============================================================================================
// SUMMARY
// Alright so this is the script for the two cue balls (the white one for Red and the black one
// for Blue), and honestly it's the one I spent the most time on by far. When you play it, it's
// super simple: you click on your cue ball, drag the mouse backwards like you're pulling back a
// pool cue, and when you let go, the ball shoots the opposite way. The further you pull, the
// harder it goes (up to a max, so nobody can launch the ball into space). While you're dragging
// there's a line that shows where the ball is gonna go, which is pretty cool for aiming.
//
// HOW IT ACTUALLY WORKS (the maths, step by step)
//
// 1. Clicking the ball: going from the screen to the 3D world
//    So the mouse only gives us a flat 2D pixel position on the screen, but the ball lives in 3D.
//    Camera.ScreenPointToRay basically runs the rendering pipeline backwards:
//        screen pixel -> viewport -> clip space -> (inverse projection matrix) -> camera/view
//        space -> (inverse view matrix) -> world space
//    and what comes out is a ray: a start point o (at the camera) and a direction d (into the scene).
//    Physics.Raycast then fires that ray and tells us the first collider it hits. If the thing we
//    hit IS this exact GameObject (an identity check, not a tag check, because both cue balls could
//    have the same tag), then yep, this ball was clicked.
//
// 2. Dragging: where on the table is the mouse? (ray vs. plane)
//    While dragging, the mouse could be over the floor, a rail, another ball, whatever, so instead
//    of hitting real colliders I use an invisible maths plane. It's totally flat and faces straight
//    up (normal n = Vector3.up, the WORLD up, not the ball's own up, because the ball rolls around
//    and its own up ends up pointing anywhere), and it goes through the ball's position p0.
//        A point x is on the plane when:   n · (x - p0) = 0
//        A point on the ray is:            x(t) = o + t * d     (t = how far along the ray we are)
//    Put the ray into the plane equation and solve for t:
//        n · (o + t*d - p0) = 0    ->    t = n · (p0 - o) / (n · d)
//    Plane.Raycast does exactly that for us and hands back t as "enter". Then:
//        intersectionPoint = o + enter * d          (the v(t) = v0 + t*d formula in Update)
//    The cool part: this works from any camera angle, which a plain 2D screen drag wouldn't,
//    because "mouse moved right on the screen" means different things when the camera spins.
//
// 3. Pull back to shoot: mirroring the point
//    The mouse point p is BEHIND the ball (we pulled back), but the ball should go forwards. So I
//    mirror p through the ball's start position s:
//        drag vector    = p - s                   (arrow from the ball to the mouse)
//        mirrored point = s - (p - s) = 2s - p    (same length, opposite direction)
//    The LineRenderer draws from s to the mirrored point, so the line points where the shot goes.
//
// 4. The shot itself (startShot)
//        distance  = |mirrored - s|               (how far we pulled back)
//        direction = (mirrored - s).normalized    (same arrow, squished to length 1 = direction only)
//        force     = clamp(distance * forceMultiplier, 0, maxForce)
//    AddForce with ForceMode.Impulse changes the velocity right away: change in velocity = impulse / mass.
//
// It also tells TurnManager which team just shot, because the portals need that to figure out if a
// ball going into them is an attack (point!) or a defence (it gets sent back home).
// =============================================================================================

public class CueBall : MonoBehaviour
{
public Team shooterTeam = Team.Red; // Which team shoots with this cue ball: White = Red, Black = Blue
public float forceMultiplier = 10f; // Multiplier for the force applied to the cue ball
public float maxForce = 20f; // Maximum force that can be applied
public bool isCueBallClicked = false; // Flag to track if the cue ball is clicked
public bool dragging = false; // Flag to track if the cue ball is being dragged
Vector3 mousePosition = Vector3.zero; // Variable to store the mouse position
Vector3 startposition = Vector3.zero; // Variable to store the starting position of the drag

AudioSource audioSource; // Reference to the AudioSource component
LineRenderer lineRenderer; // Reference to the LineRenderer component

Vector3 invertedIntersectionPoint = Vector3.zero; // Variable to store the inverted intersection point

void Start()
{
    audioSource = GetComponent<AudioSource>();
    lineRenderer = GetComponent<LineRenderer>();
    lineRenderer.positionCount = 2; // Set the number of positions for the LineRenderer to 2
}
void Update()
{
    if (Mouse.current.leftButton.wasPressedThisFrame)
    {
       Debug.Log("Left mouse button is being held down.");
       dragging = true;
    }

    if (Mouse.current.leftButton.wasReleasedThisFrame)
       {
           dragging = false;
                if (dragging is false && isCueBallClicked is true)
                {
                    startShot();
                }
           isCueBallClicked = false;
           lineRenderer.SetPosition(0, Vector3.zero);
              lineRenderer.SetPosition(1, Vector3.zero);
           Debug.Log("Left mouse button released.");
       }

    // check if the left mouse button is pressed and the cue ball is clicked
    if (Mouse.current.leftButton.wasPressedThisFrame)
    {
        mousePosition = Mouse.current.position.ReadValue();
        Ray rayCamtoMousePos = Camera.main.ScreenPointToRay(mousePosition); // Create a ray from the camera to the mouse position
        RaycastHit hit;// Perform a raycast to check if the ray hits any collider in the scene
        if (Physics.Raycast(rayCamtoMousePos, out hit)) // If the ray hits a collider
        {
            // Check if the hit object is the cue ball
            if (hit.collider.gameObject == gameObject)
            {
                Debug.Log("Cue ball clicked!");
                isCueBallClicked = true;
                startposition = gameObject.transform.position;
            }
        }
    }

    if (isCueBallClicked && dragging)
    {
        Vector2 vector2MousePosition = Mouse.current.position.ReadValue();

        // Handle dragging logic here
        Debug.Log("Dragging the cue ball.");
        Ray rayCamtoMousePos = Camera.main.ScreenPointToRay(vector2MousePosition);
        // Create a ray from the camera to the mouse position

        Vector3 rayDirection = rayCamtoMousePos.direction;
        Vector3 normalVectorOfCueBall = Vector3.up; 
        // Assuming the cue ball is aligned with the up direction

        Plane dragPlane = new Plane(normalVectorOfCueBall, gameObject.transform.position); 
        // Create a plane using the normal vector and the cue ball's position, 
        // the plane is aligned with the cue ball's surface and position

        dragPlane.Raycast(rayCamtoMousePos, out float enter);
        // Perform a raycast against the drag plane to find the intersection point


        // We now have start of the ray (rayCamMousePos) (v0)
        // we have the float enter (distance/place on ray the ray intersects the plane) (t)
        // we have the direction of the ray (rayCamMousePos.direction) (d)

        // The formula needed is v(t) = V0 + t * d
        Vector3 intersectionPoint = rayCamtoMousePos.origin + enter * rayDirection;

        //Now we invert the intersection for controls (pull back to shoot forwards)
        // (intersectionPoint - startposition) = arrow from the ball to the mouse.
        // Subtracting that arrow from the start instead of adding it = same length, opposite way.
        // Written out: s - (p - s) = 2s - p, so it's the mouse point mirrored through the ball.
        invertedIntersectionPoint = startposition - (intersectionPoint - startposition);
        
        Debug.DrawLine(startposition, invertedIntersectionPoint, Color.red);

        lineRenderer.SetPosition(0, startposition);
        lineRenderer.SetPosition(1, invertedIntersectionPoint);
    
    }

}

// Called once, the moment the mouse button is released after dragging this ball.
void startShot()
    {
        // How far did we pull back? |mirrored point - start| = the length of the aim line.
        float distance = Vector3.Distance(startposition, invertedIntersectionPoint);

        // Anything shorter than 0.5 is basically a click with a tiny wiggle, not a real shot,
        // so we just ignore it instead of tapping the ball by accident.
        if (distance > 0.5f)
        {
            // Direction = the aim arrow normalized (length 1), so it only says WHICH WAY, not how hard.
            Vector3 direction = (invertedIntersectionPoint - startposition).normalized;

            // How hard = how far we pulled, times a multiplier to make it feel right.
            float forceMagnitude = distance * forceMultiplier;

            // Then clamp it so it can't go over maxForce. The important bit: I clamp the LENGTH
            // (one single number) and not x, y and z one by one. Clamping each axis separately
            // would cut a diagonal shot more on one axis than the other and bend its direction.
            float clampedForceMagnitude = Mathf.Clamp(forceMagnitude, 0f, maxForce);
            // Adjust the multiplier for desired force
            Debug.Log($"Applying force: {clampedForceMagnitude} in direction: {direction}");
            Rigidbody rb = GetComponent<Rigidbody>();

            // direction (length 1) * strength = the full force vector.
            // Impulse = one instant kick, like a cue hitting the ball (change in velocity = impulse / mass),
            // instead of a force pushing a little bit every physics step.
            rb.AddForce(direction * clampedForceMagnitude, ForceMode.Impulse);

            // Remember whose shot this is, the portals use it for attack/defend.
            // It's inside the if on purpose, so a cancelled mini-drag doesn't change whose shot it was.
            TurnManager.currentTeam = shooterTeam;
            if (audioSource != null)
            {
                audioSource.Play(); // Play the cue ball hit sound
            }
        }
    }
}



