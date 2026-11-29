using UnityEngine;

public class TakingOff : MonoBehaviour
{
    private GameObject _plane;
    [HideInInspector] public float speed = 0.0f;
    public float maxSpeed = 100.0f;
    public float acceleration = 10.0f; //variables for movement on the X axis

    private float _upwardsSpeed = 0.0f;
    public float maxUpwardsSpeed = 10.0f;
    public float upwardsAcceleration = 1.0f; //variables for movement on the Y axis

    public float takeOffDistance = 1000f;
    public float cruisingAltitude = 400.0f; //variables to determine when the plane takes off and levels off after take off

    public float elevation = 1.2f;
    public float angleOfElevation = 12.0f; //variables to determine the angle the plane will climb in altitude and how fast it will be
    
    void Update() 
    {
        if (speed <= maxSpeed) //ensures plane doesnt accelerate past its max speed
        {
            speed += acceleration * Time.deltaTime; //allows the plane to accelerate when the simulation first starts
        }

        transform.Translate(Vector3.forward * Time.deltaTime * speed); //moves the plane forward based on its current speed

        if (transform.position.x > takeOffDistance && transform.position.y < cruisingAltitude) //ensures the plane only starts taking off after reaching the take off distance 
        {
            if (_upwardsSpeed <= maxUpwardsSpeed) //ensures the plane only climbs after reaching take off distance
            {
                _upwardsSpeed += upwardsAcceleration * Time.deltaTime; 
            }
            transform.Translate(Vector3.up * Time.deltaTime * _upwardsSpeed); //plane moves upwards based on the current value of upwards speed

            if (transform.position.y > cruisingAltitude && _upwardsSpeed > 0) //ensures the plane only stops climbing after reaching the crusing altitude
            {
                _upwardsSpeed -= upwardsAcceleration * Time.deltaTime;
                transform.Translate(Vector3.up * Time.deltaTime * _upwardsSpeed);
                //stops the plane from climbing by slowly decreasing upwards speed
            }

            float angleX = 360.0f - angleOfElevation; 
            float rotationX = Mathf.MoveTowardsAngle(transform.eulerAngles.x, angleX, elevation * Time.deltaTime);
            transform.eulerAngles = new Vector3(rotationX, 90, 0); 
            // calculates new angle of rotation and rotates plane slightly upwards on the X axis based on the new angle
        }

        if (transform.position.y > cruisingAltitude && angleOfElevation > 0) //ensures the plane only starts leveling off after reaching the crusing altitude
        {
            float angleX = 0.0f;
            float rotationX = Mathf.MoveTowardsAngle(transform.eulerAngles.x, angleX, elevation * Time.deltaTime);
            transform.eulerAngles = new Vector3(rotationX, 90, 0);
            // calculates new angle of rotation and slowly rotates plane back to being level
        }
    }
}

