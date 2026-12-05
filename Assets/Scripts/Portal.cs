using System.Collections;
using UnityEngine;

// ---------------------------------------------------------------------------------------------
// SUMMARY
// Okay so this one sits on every pocket (hole) on both tables, and it's basically the portal
// itself. The funny thing is that the portal is actually kind of dumb on purpose, it doesn't
// decide anything about teleporting or scoring at all, the ball does that (see PortalBall.cs).
// The portal just knows a few facts about itself, like which table it's on and which portal on
// the other table is its partner, and then it does the cool looking stuff: it glows up when a
// ball goes through and sprays some particles. It also has a tiny cooldown so a ball that just
// popped out of it doesn't instantly fall straight back in, which honestly happened a lot at first.
//
// The glow maths: the shader has an "Emission" number. Mathf.Lerp(a, b, t) = a + (b - a) * t
// slides smoothly from a to b while t goes from 0 to 1, so the glow fades up from the normal
// value to normal + boostAmount, and then back down again, over boostDuration seconds each way.
// ---------------------------------------------------------------------------------------------

// Put this on every Hole object (the collider must have Is Trigger ticked).
// The portal does NOT decide anything about teleporting or scoring - the ball does that.
// The portal only knows facts about itself, handles its cooldown, and does its own glow + particles.
public class Portal : MonoBehaviour
{
    [Header("Facts about this portal")]
    public Team table;              // which table this hole belongs to
    public Portal partner;          // the hole on the other table balls come out of (drag it in)

    [Header("Cooldown after a ball arrives")]
    public float cooldownTime = 1f;

    [Header("Emission boost")]
    public string emissionProperty = "_Emission"; // the Reference name of the Emission float in the shader graph
    public float boostAmount = 3f;                 // how much extra emission at the peak
    public float boostDuration = 0.5f;             // time to fade up (and the same time to fade down)

    [Header("Particle spray")]
    public ParticleSystem particleSystem; // the particle system to spray when a ball goes in or out
    float sprayduration = 1f; // how long to spray particles (the particle system itself can have its own lifetime)

    float cooldownEndTime;          // the moment (in game time) the cooldown is over
    Material material;
    float baseEmission;
    Coroutine boostRoutine;


    void Awake()
    {
        // .material (not .sharedMaterial) gives this hole its OWN copy of the material,
        // so only this hole glows, not every hole using Blue Portal / Red Portal.
        material = GetComponent<Renderer>().material;

        if (material.HasProperty(emissionProperty))
            baseEmission = material.GetFloat(emissionProperty);
        else
            Debug.LogWarning($"{name}: material has no '{emissionProperty}' property, check the Reference name in the shader graph.");

            particleSystem = GetComponentInChildren<ParticleSystem>();
            if (particleSystem == null)
                Debug.LogWarning($"{name}: no ParticleSystem found in children, check the prefab.");
    }

    // ---------- Cooldown ----------

    // True when the portal is allowed to react to balls again.
    public bool IsReady => Time.time >= cooldownEndTime;

    // Called by a ball that is about to come out of this portal.
    public void StartCooldown()
    {
        cooldownEndTime = Time.time + cooldownTime;
    }

    // ---------- Glow ----------

    void OnTriggerEnter(Collider other)
    {
        // Any ball touching the portal makes it glow AND spray particles (going in or coming out).
        // The curly braces actually matter here: without them only Boost() belongs to the if,
        // and SprayParticles() would fire for literally anything that touches the trigger.
        if (other.GetComponent<PortalBall>() != null)
        {
            Boost();
            SprayParticles();
        }
    }

    public void Boost()
    {
        if (!material.HasProperty(emissionProperty)) return;

        // If it's already glowing, restart the fade instead of running two at once.
        if (boostRoutine != null) StopCoroutine(boostRoutine);
        boostRoutine = StartCoroutine(BoostRoutine());
    }

    IEnumerator BoostRoutine()
    {
        float peak = baseEmission + boostAmount;

        // Fade up
        for (float t = 0f; t < boostDuration; t += Time.deltaTime)
        {
            material.SetFloat(emissionProperty, Mathf.Lerp(baseEmission, peak, t / boostDuration));
            yield return null; // wait one frame
        }

        // Fade back down
        for (float t = 0f; t < boostDuration; t += Time.deltaTime)
        {
            material.SetFloat(emissionProperty, Mathf.Lerp(peak, baseEmission, t / boostDuration));
            yield return null;
        }

        material.SetFloat(emissionProperty, baseEmission); // land exactly on the original value
        boostRoutine = null;
    }

    // ---------- Particle Spray ----------

    public void SprayParticles()
    {
        if (particleSystem != null)
            StartCoroutine(SprayRoutine());
    }

    IEnumerator SprayRoutine()
    {
        particleSystem.Play();
        yield return new WaitForSeconds(sprayduration);
        particleSystem.Stop();
    }
}
