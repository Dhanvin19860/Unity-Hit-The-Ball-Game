using UnityEngine;

public class ClickHandler : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private LineRenderer line;
    [SerializeField] private float shootDistance = 100f;
    [SerializeField] private float rayTime = 0.05f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0)
        );

        Vector3 endPoint = ray.origin + ray.direction * shootDistance;

        if (Physics.Raycast(ray, out RaycastHit hit, shootDistance))
        {
            endPoint = hit.point;

            SphereTarget sphere = hit.collider.GetComponent<SphereTarget>();

            if (sphere != null)
            {
                SpawnerManager.Instance.SphereDestroyed(
                    sphere.GetColor()
                );

                Destroy(sphere.gameObject);
            }
        }

        line.SetPosition(0, transform.position);
        line.SetPosition(1, endPoint);

        line.enabled = true;

        Invoke("HideRay", rayTime);
    }

    void HideRay()
    {
        line.enabled = false;
    }
}