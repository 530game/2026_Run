using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour {

	private PlayerController player;
	private void Awake() { player = GetComponent<PlayerController>(); }


	private void OnJump(InputValue value) {
		player.ChangeState((int)PlayerState.Jump);
	}


	private void OnSlide(InputValue value) {
		bool isPressed = value.isPressed;

		if (isPressed)	{ player.ChangeState((int)PlayerState.Slide); }
		else			{ player.ChangeState((int)PlayerState.Run); }
	}
}
