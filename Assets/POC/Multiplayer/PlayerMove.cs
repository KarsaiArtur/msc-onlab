using UnityEngine;
using Mirror;
using UnityEngine.InputSystem;

public class PlayerMove : NetworkBehaviour
{
  private void Update()
  {
    if (isLocalPlayer)
    {
        
      float h = 0f;

      if (Keyboard.current.aKey.isPressed)
          h = -1f;

      if (Keyboard.current.dKey.isPressed)
          h = 1f;

      Vector3 movement = new Vector3(h * 0.1f, 0f, 0f);
      transform.position += movement;
    }
  }
}
