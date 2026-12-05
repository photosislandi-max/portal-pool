using UnityEngine;
using UnityEngine.InputSystem;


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

        //Now we invert the intersection for controls
        invertedIntersectionPoint = startposition - (intersectionPoint - startposition);
        
        Debug.DrawLine(startposition, invertedIntersectionPoint, Color.red);

        lineRenderer.SetPosition(0, startposition);
        lineRenderer.SetPosition(1, invertedIntersectionPoint);
    
    }

}

void startShot()
    {
        float distance = Vector3.Distance(startposition, invertedIntersectionPoint);

        if (distance > 0.5f)
        {
            Vector3 direction = (invertedIntersectionPoint - startposition).normalized;
            float forceMagnitude = distance * forceMultiplier; 
            float clampedForceMagnitude = Mathf.Clamp(forceMagnitude, 0f, maxForce);
            // Adjust the multiplier for desired force
            Debug.Log($"Applying force: {clampedForceMagnitude} in direction: {direction}");
            Rigidbody rb = GetComponent<Rigidbody>();   
            rb.AddForce(direction * clampedForceMagnitude, ForceMode.Impulse);
            TurnManager.currentTeam = shooterTeam; // remember whose shot this is (portals use it for attack/defend)
            if (audioSource != null)
            {
                audioSource.Play(); // Play the cue ball hit sound
            }
        }
    }
}



