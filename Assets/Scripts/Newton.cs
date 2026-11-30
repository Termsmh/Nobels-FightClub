using UnityEngine;
using UnityEngine.InputSystem;

public class Newton : PlayerMovement
{

    public string name = "Newton";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform throwPoint;
    public GameObject apple;

    public void OnAttackSec(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("Secondary Attack, newton");
            if (apple != null && throwPoint != null)
            {
                Instantiate(apple, throwPoint.position, throwPoint.rotation);
            }
        }

    }

}
