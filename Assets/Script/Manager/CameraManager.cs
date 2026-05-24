using UnityEngine;


public class CameraManager : MonoBehaviour {

	private GameObject player;
	private Camera cam;

	public float speed = 15f;			// 속도
	public float maxSize = 4.0f;		// 최대
	public float minSize = -3.5f;		// 최소	(게임오버 → 화면 뒤집힘)

	private void Start() {
		player = GameObject.FindWithTag("Player");
		cam = Camera.main;
	}


	private void Update() {
		float camSize = 3.5f + (player.transform.position.y);		// 플레이어 위치 → 카메라 크기조정
		camSize = Mathf.Clamp(camSize, minSize, maxSize);

		cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, camSize, Time.deltaTime * speed);
	}
}
