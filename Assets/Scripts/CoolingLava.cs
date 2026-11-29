using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CoolingLava : MonoBehaviour
{
    [SerializeField] private Material lavaMaterial; //allows the script to alter values in the shader graph
    [SerializeField] private float _coolingSpeed; //determines the speed of cooling
    private float _cooling = 0f;

    void Update()
    {
        if (Mouse.current.leftButton.isPressed || Mouse.current.rightButton.isPressed) 
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (Physics.Raycast(ray, out RaycastHit hit)) //only runs if the player hits the collider on the lava
            {
                lavaMaterial.SetVector("_Water_Position", hit.point); //mouse current position

                if (Mouse.current.leftButton.isPressed) _cooling += Time.deltaTime * _coolingSpeed; 
                //when the left mouse button is held, the lava will cool
                else if (Mouse.current.rightButton.isPressed) _cooling -= Time.deltaTime * _coolingSpeed;
                //when the right mouse button is held, the lava will heat back up
                //change in cooling is calculated based on cooling speed
            }
        }

        _cooling = Mathf.Clamp01(_cooling); //ensure that if the value goes over 1 or under 0 that it'll go back to within 0-1
        lavaMaterial.SetFloat("_Cooling_Strength", _cooling); //sets the value of cooling strength to the shader
    }
}
