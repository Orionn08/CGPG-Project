using System.ComponentModel;
using UnityEngine;

public class KeepingLandingGear : MonoBehaviour
{
    private GameObject _plane;
    private GameObject _front;
    private GameObject _left;
    private GameObject _right;
    public float rotationSpeed = 5.0f;
    public float keepSpeed = 0.2f;
    //values given to how fast the landing gear will be kept; can be adjusted by the player to increase or decrease the speed

    void Start()
    {
        _plane = GameObject.Find("Plane");
        _front = GameObject.Find("Front Wheels Pivot");
        _left = GameObject.Find("Left Back Wheels Pivot");
        _right = GameObject.Find("Right Back Wheels Pivot");
        //assigns varibles to the plane and each set of wheels for checking and keeping the landing gear
    }

    void Update()
    {
        if (_plane.transform.position.y > 100f) //ensures lamnding gear is only kept when the plane has already taken off
        {
            float angleZ = 270f;
            float rotationZ = Mathf.MoveTowardsAngle(_front.transform.eulerAngles.z, angleZ, rotationSpeed * Time.deltaTime);
            _front.transform.eulerAngles = new Vector3(0, 0, rotationZ);
            //rotates the front wheels back 90 degrees on the Z axis

            float targetY = -1.0f;
            float positionFrontY = Mathf.MoveTowards(_front.transform.localPosition.y, targetY, keepSpeed * Time.deltaTime);
            _front.transform.localPosition = new Vector3(_front.transform.localPosition.x, positionFrontY, _front.transform.localPosition.z);
            //moves the front wheels upwards 1.45 meters on the Y axis

            float angleLeftX = 90f;
            float rotationLeftX = Mathf.MoveTowardsAngle(_left.transform.eulerAngles.x, angleLeftX, rotationSpeed * Time.deltaTime);
            _left.transform.eulerAngles = new Vector3(rotationLeftX, 0, 0);
            //rotates the left back wheels right 90 degrees on the X axis

            float targetBackY = -1.12f;
            float positionLeftY = Mathf.MoveTowards(_left.transform.localPosition.y, targetBackY, keepSpeed * Time.deltaTime);
            _left.transform.localPosition = new Vector3(_left.transform.localPosition.x, positionLeftY, _left.transform.localPosition.z);
            //moves the back left wheels upwards 0.53 meteres on the Y axis 

            float targetLeftX = -4;
            float positionLeftX = Mathf.MoveTowards(_left.transform.localPosition.x, targetLeftX, keepSpeed * Time.deltaTime);
            _left.transform.localPosition = new Vector3(positionLeftX, _left.transform.localPosition.y, _left.transform.localPosition.z);
            //moves the back left wheels right on 2 meters the X axis 

            float angleRightX = 270f;
            float rotationRightX = Mathf.MoveTowardsAngle(_right.transform.eulerAngles.x, angleRightX, rotationSpeed * Time.deltaTime);
            _right.transform.eulerAngles = new Vector3(rotationRightX, 0, 0);
            //rotates the right back wheels left 90 degrees on the X axis

            float positionRightY = Mathf.MoveTowards(_right.transform.localPosition.y, targetBackY, keepSpeed * Time.deltaTime);
            _right.transform.localPosition = new Vector3(_right.transform.localPosition.x, positionRightY, _right.transform.localPosition.z);
            //moves the back right wheels upwards 0.53 meteres on the Y axis 

            float targetRightX = 4;
            float positionRightX = Mathf.MoveTowards(_right.transform.localPosition.x, targetRightX, keepSpeed * Time.deltaTime);
            _right.transform.localPosition = new Vector3(positionRightX, _right.transform.localPosition.y, _right.transform.localPosition.z);
            //moves the back right wheels left on 2 meters the X axis 
        }
        //simulates landing gear being kept inside the plane
    }
}
