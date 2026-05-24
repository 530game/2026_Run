using UnityEngine;

public class PlayerStateRun : State {
	protected override int index => (int)PlayerState.Run;

	public override void OnEnter(PlayerController entity) {
		entity.anim.SetInteger("State", index);                     // 애니 변경
		entity.jumpCount = 0;										// 점프 횟수 초기화
	}

	public override void OnUpdate(PlayerController entity) { }
	public override void OnExit(PlayerController entity) { }
}