using UnityEngine;

public class IsSparks : MonoBehaviour
{
    [SerializeField] private Material _sparksMaterial;
    public float alphaValue = 1.0f;
    private float _planeSpeed;
    [SerializeField] private TakingOff _plane;
    
    void Update()
    {   
        if (transform.position.y <= 6.8f)
        {
            alphaValue = Mathf.Clamp01(_plane.speed / _plane.maxSpeed);
            _sparksMaterial.SetFloat("_Alpha", alphaValue);
        }

        if (transform.position.y >= 6.7)
        {
            alphaValue = Mathf.Max(alphaValue - 1.5f * Time.deltaTime, 0f);
            _sparksMaterial.SetFloat("_Alpha", alphaValue);
        }
    }
}