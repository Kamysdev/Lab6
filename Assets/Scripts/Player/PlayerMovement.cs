using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField][Range(1, 100)] public float playerSpeed;
    private CharacterController characterController;

    private void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        Vector3 velocity = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
        velocity = velocity.normalized * playerSpeed * Time.deltaTime;

        characterController.Move(velocity);
    }
}
