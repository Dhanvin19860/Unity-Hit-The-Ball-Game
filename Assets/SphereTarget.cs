using UnityEngine;

public class SphereTarget : MonoBehaviour
{
    [SerializeField] private string sphereColor;

    public string GetColor()
    {
        return sphereColor;
    }
}