using UnityEngine;
using UnityEngine.UI;

public class UIFade : MonoBehaviour {

	public Image blackPanel;

	public float fadeTime = 1.0f;		// 변경 시간
	private float nowtime;			// 현재 시간


	private void Start() {
		blackPanel = GetComponent<Image>();
	}

	private void Update() {
		nowtime += Time.deltaTime;
		blackPanel.color = Color.Lerp(new Color(0, 0, 0, 1), new Color(0, 0, 0, 0), nowtime / fadeTime);		// 페이드 인

		if (nowtime >= fadeTime) {
			nowtime = 0;
			Destroy(this.gameObject);
		}
	}
}