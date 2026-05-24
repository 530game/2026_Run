using UnityEngine;

public class PlayerStateDie : State {
	protected override int index => (int)PlayerState.Die;

	public override void OnEnter(PlayerController entity) {

		entity.anim.SetInteger("State", index);     // 애니 변경
		EventManager.SendSfxPlay(Sfx.Die);			// 소리 재생

		entity.col2D.enabled = false;				// 콜라이더 비활성화

		EventManager.SendGameResult();				// 결과
	}

	public override void OnUpdate(PlayerController entity) { }
	public override void OnExit(PlayerController entity) { }
}