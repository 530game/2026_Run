using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class UIView : MonoBehaviour {

	public TMP_Text playScore;			// 플레이점수

	public GameObject resultGUI;		// 결과
	public TMP_Text resultScore;
	public TMP_Text resultTime;


	// 점수 UI
	public void ScoreUpdate(int score) {
		playScore.text = score.ToString("N0");
	}

	// 결과 UI
	public void GameReulst(int score, float time) {
		resultScore.text = "★ " + score.ToString("N0");
		resultTime.text = string.Format("{0:00}:{1:00}", time / 60, time % 60);
		resultGUI.SetActive(true);
	}
}
