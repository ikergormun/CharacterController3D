using UnityEngine;
using UnityEngine.InputSystem;

public class RayosControllador : MonoBehaviour
{
    [SerializeField] private Transform pivoteCamara;
    [SerializeField] private float alcanceInteraccion = 1f;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float shootForce = 10f;


    PlayerInput input;

    InputAction disparar;
    InputAction interactuar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        input = GetComponent<PlayerInput>();
        disparar = input.actions["Shoot"];
        interactuar = input.actions["Interact"];
    }

    // Update is called once per frame
    void Update()
    {
        if (disparar.WasPressedThisFrame())
        {
            Disparar();
        }
        if (interactuar.WasPressedThisFrame())
        {
            Interactuar();
        }
    }

    private void Disparar()
    {
        Ray rayo = new Ray(pivoteCamara.position, pivoteCamara.forward);

        Debug.DrawRay(rayo.origin, rayo.direction * alcanceInteraccion, Color.red, 2f);

        GameObject bullet = Instantiate(bulletPrefab, pivoteCamara.position + rayo.direction * 0.8f, Quaternion.identity);
        Destroy(bullet, 5f); // Las balas que fallan desaparecen

        bullet.GetComponent<Rigidbody>().AddForce(rayo.direction * shootForce, ForceMode.Impulse);

        /*
        RaycastHit hit;
        if (Physics.Raycast(rayo, out hit, alcanceInteraccion))
        {
            if (hit.collider.gameObject.tag == "Cubo")
            {
                Destroy(hit.collider.gameObject);
            }
        }*/
    }

    private void Interactuar()
    {
        Ray rayo = new Ray(pivoteCamara.position, pivoteCamara.forward);

        Debug.DrawRay(rayo.origin, rayo.direction * alcanceInteraccion, Color.red, 2f);

        RaycastHit hit;
        if (Physics.Raycast(rayo, out hit, alcanceInteraccion))
        {
            if (hit.collider.TryGetComponent(out PacoScript personaje))
            {
                personaje.Eliminar();
            }
            else if (hit.collider.CompareTag("Cubo"))
            {
                Destroy(hit.collider.gameObject);
            }
        }
    }
}
