using UnityEngine;

public class PlayerStateSlide : State {
	protected override int index => (int)PlayerState.Slide;

	public override void OnEnter(PlayerController entity) {
		entity.anim.SetInteger("State", index);					// 애니 변경
		entity.ChangeColliderSize(0.5f);						// 콜라이더 축소
	}

	public override void OnUpdate(PlayerController entity) { }

	public override void OnExit(PlayerController entity) {
		entity.ChangeColliderSize(1.0f);						// 콜라이더 복구
	}
}