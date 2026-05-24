using UnityEngine;

public class PlayerStateJump : State {
	protected override int index => (int)PlayerState.Jump;

	public override void OnEnter(PlayerController entity) {
		if(entity.jumpCountMax <= entity.jumpCount) { return; }			// 점프횟수X → 리턴

		entity.anim.SetInteger("State", index);                         // 애니 변경
		EventManager.SendSfxPlay(Sfx.Jump);								// 소리 재생

		entity.jumpCount++;												// 점프횟수 + 1
		entity.rd2D.AddForce(new Vector3(0, entity.jumpPower, 0));		// 점프 초기화
	}

	public override void OnUpdate(PlayerController entity) { }
	public override void OnExit(PlayerController entity) { }
}