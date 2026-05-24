using UnityEngine;

public enum PlayerState { Run, Jump, Slide, Die }		// 플레이어 State


public class PlayerController : MonoBehaviour {
	public Animator anim;
	public Rigidbody2D rd2D;
	public CapsuleCollider2D col2D;

	private State curState;				// 현재상태
	private State[] states;             // 상태 배열

	public float jumpPower = 10f;		// 점프
	public int jumpCountMax = 2;
	public int jumpCount	= 0;

	private Vector2 colSize;             // 슬라이드
	private Vector2 colOffset;


	private void Awake() {
		anim = GetComponent<Animator>();

		rd2D = GetComponent<Rigidbody2D>();
		col2D = GetComponent<CapsuleCollider2D>();
		colSize = col2D.size;
		colOffset = col2D.offset;

		// FSM 설정
		states = new State[4];
		states[(int)PlayerState.Run]	= new PlayerStateRun();
		states[(int)PlayerState.Jump]	= new PlayerStateJump();
		states[(int)PlayerState.Slide]	= new PlayerStateSlide();
		states[(int)PlayerState.Die]	= new PlayerStateDie();

		ChangeState((int)PlayerState.Run);
	}


	// FSM
	private void Update() {
		curState?.OnUpdate(this);                      // 현재상태 실행
	}

	public void ChangeState(int newState) {
		if (curState is PlayerStateJump && newState == (int)PlayerState.Slide) { return; }	// 점프 중 슬라이드 불가

		curState?.OnExit(this);							// 이전상태 종료
		curState = states[newState];					// 현재상태 변경
		curState.OnEnter(this);
	}


	// 충돌 처리
	private void OnCollisionEnter2D(Collision2D collision) {
		if (curState is PlayerStateJump) {
			ChangeState((int)PlayerState.Run);						// 바닥 → 달리기
		}
	}

	private void OnTriggerEnter2D(Collider2D collision) {
		if (collision.gameObject.CompareTag("Coin")) {              // 코인 → 점수 증가
			Destroy(collision.gameObject);
			EventManager.SendSfxPlay(Sfx.Coin);
			EventManager.SendScoreUpdate(100);
		}
		else if (collision.gameObject.CompareTag("DeathZone") ||
				 collision.gameObject.CompareTag("Obstacle")) {		// 구멍, 장애물 → 죽음
			ChangeState((int)PlayerState.Die);
		}
	}


	// 콜라이더 크기 변경
	public void ChangeColliderSize(float mult) {
		col2D.size = new Vector2(colSize.x, colSize.y * mult);
		col2D.offset = new Vector2(colOffset.x, colOffset.y - (colOffset.y * mult));
	}
}