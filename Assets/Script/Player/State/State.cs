using UnityEngine;

public abstract class State {
	protected abstract int index { get; }           // enum 번호

	public abstract void OnEnter(PlayerController entity);         // 시작 시 1회 실행
	public abstract void OnUpdate(PlayerController entity);        // 매 프레임 호출
	public abstract void OnExit(PlayerController entity);          // 종료 시 1회 실행
}