using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Play, GameOver }       // 게임 State

public class GameManager : MonoBehaviour {
	private GameState state = GameState.Play;

	public UIView uIView;
	public BlockLoop blockLoop;

	public int score = 0;						// 플레이 점수

	private float playTime = 0.0f;              // 플레이 시간
	private float levelTime = 0.0f;				// 레벨 시간
	private float levelUpTime = 10.0f;			// 레벨업 시간


	private void OnEnable() {
		EventManager.OnScoreUpdate += ScoreUpdate;
		EventManager.OnGameResult += GameReulst;
	}
	private void OnDisable() { 
		EventManager.OnScoreUpdate -= ScoreUpdate;
		EventManager.OnGameResult -= GameReulst;
	}


	// 시간 갱신
	private void Update() {
		if (state == GameState.GameOver) { return; }
		playTime += Time.deltaTime;
		levelTime += Time.deltaTime;
		if (levelTime >= levelUpTime) {
			levelTime = 0.0f;
			blockLoop.LevelUp();
		}
	}


	// 점수 갱신
	public void ScoreUpdate(int value) {
		score += value;							// 점수 갱신
		uIView.ScoreUpdate(score);				// 점수 UI
	}


	// 게임 결과
	public void GameReulst() {
		state = GameState.GameOver;				// 게임오버 상태

		uIView.GameReulst(score, playTime);     // 결과 UI
		EventManager.SendBgmPlay(Bgm.Result);   // 결과 Bgm
	}
}
