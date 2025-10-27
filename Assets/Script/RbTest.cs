using UnityEngine;
using UnityEngine.InputSystem;

public class RbTest : MonoBehaviour
{
    public Rigidbody rb;
    [Range(0f, 100f)]
    public float Force = 100;
    private void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody>();
    }
    public void OnMouseDown()
    {
        rb.AddForce(Vector3.up * Force, ForceMode.Impulse);

    }
    public void Click()
    {
        print("click check");
        rb.AddForce(new Vector3(0, Force, 0), ForceMode.Impulse);
    }
    void Update()
    {
        //if (Mouse.current.leftButton.wasPressedThisFrame)
        //{
        //    Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        //    if (Physics.Raycast(ray, out RaycastHit hit) && hit.collider.gameObject == gameObject)
        //    {
        //        Debug.Log("Clicked via new InputSystem!");
        //        rb.AddForce(Vector3.up * Force, ForceMode.Impulse);
        //    }

        //}
    }
}
