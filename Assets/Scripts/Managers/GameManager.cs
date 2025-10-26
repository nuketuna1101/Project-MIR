using UnityEngine;

/// <summary>
/// 게임 매니저 예시
/// </summary>
public class GameManager : ASingleton<GameManager>
{
    public int score = 0;

    protected override void Awake()
    {
        base.Awake(); // 반드시 호출
        // 추가 초기화 코드
    }

    public void AddScore(int points)
    {
        score += points;
        Debug.Log($"Current Score: {score}");
    }
}
