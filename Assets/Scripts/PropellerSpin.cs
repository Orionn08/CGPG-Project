using UnityEngine;

public class PropellerSpin : MonoBehaviour
{
    public float rotationSpeed = 1000.0f; //variable to adjust how fast the propeller spins

    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime, 0f, 0f, Space.Self); //rotates the propellers around the center
    }
}
