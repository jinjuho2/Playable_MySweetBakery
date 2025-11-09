using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private UI_Joystick joystick; 
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 10f;

    Player Player;

    public void Init(Player player)
    {
        Player = player;

        joystick = Managers.UI.ShowUI<UI_Joystick>();

    }

    

    public void HandleMovement()
    {
        Vector3 moveDir = new Vector3(joystick.Horizontal, 0, joystick.Vertical);
        Player.transform.Translate(-moveDir * moveSpeed * Time.deltaTime, Space.World);

        if (moveDir != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(-moveDir, Vector3.up);
            Player.transform.rotation = Quaternion.Slerp(Player.transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
        }

        Player.Animator.SetAnimation(moveDir == Vector3.zero ? 0 : 1);

        if (Player.hasBreads.Count > 0)
        {
            Player.Animator.SetAnimation(moveDir == Vector3.zero ? 2 : 3);
        }

    }
}