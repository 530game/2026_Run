using UnityEngine;


public class BackgroundScroll : MonoBehaviour {
	public GameObject[] backgrounds;	// 배경 레이어
	private Renderer[] renders;

	public float[] speeds;              // 이동속도


	private void Awake() {
		renders = new Renderer[backgrounds.Length];

		for (int i = 0; i < backgrounds.Length; i++) {
			renders[i] = backgrounds[i].GetComponent<Renderer>();
		}
	}


	private void Update() {
		for (int i = 0; i < backgrounds.Length; i++) {
			renders[i].material.mainTextureOffset += new Vector2(Time.deltaTime * speeds[i], 0);		// 배경 스크롤링
		}
	}
}