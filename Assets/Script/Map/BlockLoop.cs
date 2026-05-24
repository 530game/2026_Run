using UnityEngine;


public class BlockLoop : MonoBehaviour {

	public Transform grid;          // 그리드

	public GameObject nowBlock;     // 순환하는 블록
	public GameObject nextBlock;

	public GameObject[] block;      // 블록목록

	public float speed = 10f;
	public float blockSize = 22f;


	private void Start()  { SpawnBlock(0); }
	private void Update() { MoveBlock(); }


	// 블록 이동
	private void MoveBlock() {
		nowBlock.transform.Translate(Vector3.left * speed * Time.deltaTime);        // 블록이동
		nextBlock.transform.Translate(Vector3.left * speed * Time.deltaTime);

		if (nextBlock.transform.position.x <= 0) {      // 지나간 블록 처리
			Destroy(nowBlock);
			nowBlock = nextBlock;
			SpawnBlock(Random.Range(1, block.Length));
		}
	}

	// 블록 생성
	private void SpawnBlock(int index) {
		nextBlock = Instantiate(block[index], grid);
		nextBlock.transform.localPosition = new Vector3(nowBlock.transform.position.x + blockSize, 0, 0);
	}


	// 레벨업
	public void LevelUp() { speed += 1.5f; }
}