using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class MetricsChange
{
    public float moneyChange;
    public float socialRatingChange;
    public float mentalHealthChange;
    public float investorTrustChange;
    public float insiderAccessChange;
    
}

public class MetricsManager : MonoBehaviour
{
    public GameObject card;
    [Header("UI индикаторы метрик")]
    public Image moneyFill;
    public Image socialRatingFill;
    public Image mentalHealthFill;
    public Image investorTrustFill;
    public Image insiderAccessFill;

    [Header("Game Over Панель")]
    public GameObject gameOverPanel;
    public TMP_Text gameOverText;

    [SerializeField]
    private float money;
    [SerializeField]
    private float socialRating;
    [SerializeField]
    private float mentalHealth;
    [SerializeField]
    private float investorTrust;
    [SerializeField]
    private float insiderAccess;
    

    private bool gameEnded = false;

    private void Start()
    {
        money = 50f;
        socialRating = 50f;
        mentalHealth = 50f;
        investorTrust = 50f;
        insiderAccess = 50f;

        UpdateMetricsUI();

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    public void ApplyMetricsChange(MetricsChange change)
    {
        if (gameEnded) return;

        money = Mathf.Clamp(money + change.moneyChange, 0f, 100f);
        socialRating = Mathf.Clamp(socialRating + change.socialRatingChange, 0f, 100f);
        mentalHealth = Mathf.Clamp(mentalHealth + change.mentalHealthChange, 0f, 100f);
        investorTrust = Mathf.Clamp(investorTrust + change.investorTrustChange, 0f, 100f);
        insiderAccess = Mathf.Clamp(insiderAccess + change.insiderAccessChange, 0f, 100f);

        UpdateMetricsUI();
        CheckGameOverConditions();
    }

    private void CheckGameOverConditions()
    {
        if (socialRating >= 100f)
        {
            ShowGameOver("Твой коин стал мемом на всех платформах. Слишком хайпово, чтобы быть серьёзным.");
        }
        else if (socialRating <= 0f)
        {
            ShowGameOver("Тебя отменили в TikTok, X и даже в Telegram. Остался только ICQ. Конец игры.");
        }
        else if (money <= 0f)
        {
            ShowGameOver("Все деньги ушли в мемы. На завтрак — NFT хлопья. Игра окончена.");
        }
        else if (money >= 100f)
        {
            ShowGameOver("Переизбыток денег привёл к обвалу рынка: все продали токен, даже бабушка. Курс — в ноль.");
        }
        else if (mentalHealth <= 0f)
        {
            ShowGameOver("Нервы не выдержали. Последний NFT ты сжёг от отчаяния.");
        }
        else if (mentalHealth >= 100f)
        {
            ShowGameOver("Ты стал настолько осознанным, что отказался от крипты и ушёл в лес медитировать. GG.");
        }
        else if (investorTrust >= 100f)
        {
            ShowGameOver("Инвесторы полностью захватили проект. Добро пожаловать в централизованную утопию.");
        }
        else if (insiderAccess >= 100f)
        {
            ShowGameOver("SEC начала расследование. ФБР уже у двери. Твой коин — теперь улика.");
        }
    }

    private void ShowGameOver(string message)
    {
        gameEnded = true;
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        if (gameOverText != null)
        {
            gameOverText.text = message;
        }
        if (card != null) card.SetActive(false);
        Debug.Log("Игра окончена: " + message);
    }

    private void UpdateMetricsUI()
    {
        moneyFill.fillAmount = money / 100f;
        moneyFill.color = GetMetricColor(money);

        socialRatingFill.fillAmount = socialRating / 100f;
        socialRatingFill.color = GetMetricColor(socialRating);

        mentalHealthFill.fillAmount = mentalHealth / 100f;
        mentalHealthFill.color = GetMetricColor(mentalHealth);

        investorTrustFill.fillAmount = investorTrust / 100f;
        investorTrustFill.color = GetMetricColor(investorTrust);

        insiderAccessFill.fillAmount = insiderAccess / 100f;
        insiderAccessFill.color = GetMetricColor(insiderAccess);
    }

    private Color GetMetricColor(float value)
    {
        if (value < 30f)
            return Color.red;
        else if (value >= 80f && value <= 100f)
            return Color.green;
        else
            return Color.white;
    }
}
