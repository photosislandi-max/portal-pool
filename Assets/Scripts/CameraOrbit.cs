using UnityEngine;
using UnityEngine.InputSystem; // the project uses the new Input System only

// ---------------------------------------------------------------------------------------------
// SUMMARY
// So this is basically the camera. You hold down the scroll wheel, move the mouse, and the camera
// kind of swings around the pool table in a circle, which is super handy because you can actually
// line up shots from any side. Scrolling zooms in and out, and holding the right mouse button lets
// you slide the camera around over the floor so you can go look at the other table. The cool trick
// is that the camera never really gets moved directly, it just remembers two angles and a distance,
// and then every single frame it works out where it should be standing from those. Pretty rad.
//
// The maths (rotation around a point):
//   position = pivot + R(pitch, yaw) * (0, 0, -distance)
//   (0, 0, -distance) is "distance units straight behind". The quaternion R rotates that offset
//   arrow around the pivot, so changing yaw walks the camera in a circle, and pitch tilts it up/down.
//   The camera then gets the same rotation R, so it always ends up looking right at the pivot.
// ---------------------------------------------------------------------------------------------

// Orbit camera: hold the scroll wheel (middle mouse) and move the mouse to circle
// around the target. Scroll to zoom in and out. Hold the right mouse button to pan
// (slide the camera and its pivot along the floor).
//
// Idea: we never move the camera directly. We store three numbers,
//   yaw      = angle around the table (left/right)
//   pitch    = angle up/down
//   distance = how far from the table
// and every frame rebuild the camera position from them. This is
// "rotation around a point": point + rotated offset.
public class CameraOrbit : MonoBehaviour
{
    [Header("What to orbit around")]
    public Transform target;            // drag the Pool Table (or an empty at its centre) here

    [Header("Rotation")]
    public float rotateSpeed = 0.2f;    // degrees per pixel the mouse moves
    public float minPitch = 10f;        // don't go below the table surface
    public float maxPitch = 85f;        // don't flip over the top

    [Header("Zoom")]
    public float zoomStep = 0.5f;       // distance changed per scroll notch
    public float minDistance = 2f;
    public float maxDistance = 20f;

    [Header("Pan")]
    public float panSpeed = 0.002f;     // how far the camera slides per pixel (scaled by distance)

    float yaw;
    float pitch;
    float distance;
    Vector3 pivot;                      // the point we orbit around. Starts at the target, panning moves it.

    void Start()
    {
        pivot = target.position;

        // Start from wherever the camera was placed in the scene so it doesn't jump.
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = Mathf.Clamp(angles.x, minPitch, maxPitch);
        distance = Mathf.Clamp(Vector3.Distance(transform.position, target.position), minDistance, maxDistance);
    }

    // LateUpdate runs after all Update calls, so the camera moves after everything else has moved.
    void LateUpdate()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        // 1. Rotate while the scroll wheel is held down.
        if (mouse.middleButton.isPressed)
        {
            Vector2 delta = mouse.delta.ReadValue();   // how many pixels the mouse moved this frame
            yaw += delta.x * rotateSpeed;              // mouse right -> circle right
            pitch -= delta.y * rotateSpeed;            // mouse up    -> look more from below
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        // 2. Zoom with the scroll wheel. Mathf.Sign makes every notch the same size,
        //    no matter how big the raw scroll value is on this mouse/OS.
        float scroll = mouse.scroll.ReadValue().y;
        if (scroll != 0f)
        {
            distance -= Mathf.Sign(scroll) * zoomStep; // scroll up -> closer
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
        }

        // 3. Pan on the X/Z plane while the right mouse button is held.
        if (mouse.rightButton.isPressed)
        {
            Vector2 delta = mouse.delta.ReadValue();

            // The camera's own right/forward directions, flattened onto the floor (y = 0).
            // Without flattening, "forward" points down into the table and panning would sink the camera.
            Vector3 right = transform.right;
            right.y = 0f;
            right.Normalize();
            Vector3 forward = transform.forward;
            forward.y = 0f;
            forward.Normalize();

            // Minus = drag the table with the mouse (like grabbing it). Times distance so panning
            // feels the same speed whether you are zoomed in or out.
            pivot -= (right * delta.x + forward * delta.y) * panSpeed * distance;
        }

        // 4. Build the camera position from pivot, yaw, pitch and distance.
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f); // one rotation that holds both angles
        Vector3 offset = rotation * new Vector3(0f, 0f, -distance); // "distance units behind", rotated
        transform.position = pivot + offset;                       // point + rotated offset
        transform.rotation = rotation;                            // same rotation -> looks straight at the target
    }
}
