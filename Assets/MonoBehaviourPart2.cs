using UnityEngine;

public class MonoBehaviourPart2 : MonoBehaviour
{
    // Using the SerializeField and Range attributes so we can adjust the spin speed
    // with a clean slider in the Unity Inspector without making the variable public
    [SerializeField]
    [Range(10f, 300f)]
    private float spinSpeed = 90f;

    
    // Using a static variable so all copies of this script share one total rotation count
    // instead of each object keeping its own separate counter
    private static int totalSpinsCompleted = 0;

    private float currentAngle = 0f;
    private MeshRenderer objectRenderer;

    void Start()
    {
   
        // Using the generic GetComponent method to grab the MeshRenderer attached to this object
        // Generics let Unity return the exact component type we ask for without extra type casting
        objectRenderer = GetComponent<MeshRenderer>();
    }

    // Unity runs Update every single frame so the rotation happens smoothly in real time
    void Update()
    {
        // Calculate how much to rotate this frame using Time.deltaTime so speed stays consistent
        float rotationStep = spinSpeed * Time.deltaTime;

        // Rotate the object around its Y axis so we can clearly see it spinning in the Game View
        transform.Rotate(0f, rotationStep, 0f);

        // Track how far we have rotated to count full 360 degree spins
        currentAngle += rotationStep;

        if (currentAngle >= 360f)
        {
            currentAngle -= 360f;
            totalSpinsCompleted++;

            // Change the object color to a random bright color every time it completes a full spin
            Color color = Random.ColorHSV();
            objectRenderer.material.color = color;
            Debug.Log("Total full spins across all objects " + totalSpinsCompleted);
        }
    }
}