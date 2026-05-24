using System;


public static class EventManager {

	// 게임 결과
	public static event Action OnGameResult;
	public static void SendGameResult() => OnGameResult?.Invoke();

	// 점수 업데이트
	public static event Action<int> OnScoreUpdate;
	public static void SendScoreUpdate(int value) => OnScoreUpdate?.Invoke(value);


	// 배경음 재생
	public static event Action<Bgm> OnBgmPlay;
	public static void SendBgmPlay(Bgm bgm) => OnBgmPlay?.Invoke(bgm);

	// 효과음 재생
	public static event Action<Sfx> OnSfxPlay;
	public static void SendSfxPlay(Sfx sfx) => OnSfxPlay?.Invoke(sfx);
}