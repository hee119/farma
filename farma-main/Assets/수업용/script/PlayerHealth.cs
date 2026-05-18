using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Hp 설정")]
    public int maxHp = 100;

    private bool isDead = false;
    public int currentHp;

    public bool IsDead => isDead;

    private void Start()
    {
        currentHp = maxHp;
    }
    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHp -= damage;
        currentHp = Mathf.Max(currentHp, 0);

        Debug.Log($"플레이어 피격! 남은 체력: {currentHp}");

        if (UIManager.Instance != null)
            UIManager.Instance.UpdatePlayerHP(currentHp, maxHp);

        if (currentHp <= 0)
            Die();
    }

    private void Die()
    {
        isDead = true;
        Debug.Log("플레이어 사망!");

        if (UIManager.Instance != null)
            UIManager.Instance.ShowGameOver();
    }
}
