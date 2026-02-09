using UnityEngine;

public class GameLogic : MonoBehaviour
{
    public GameObject leftSwipeText;
    public GameObject rightSwipeText;

    public GameObject card;
    public CardLogic cl;
    SpriteRenderer sr;
    float fMovingSpeed = 1f;
    float returnSpeed = 5f;
    float rotationSpeed = 200f;
    private float fixedY;
    private Vector2 initialMousePosition;
    private float rotationAngle = 0f;
    private bool isDragging = false;
    private Vector2 initialCardPosition;
    private MetricsManager metricsManager;
    private bool actionApplied = false; 

    void Start()
    {
        sr = card.GetComponent<SpriteRenderer>();
        fixedY = card.transform.position.y;
        initialCardPosition = card.transform.position;
        metricsManager = FindObjectOfType<MetricsManager>();
        
        leftSwipeText.SetActive(false);
        rightSwipeText.SetActive(false);
    }

    void Update()
    {
        if (Input.GetMouseButton(0) && cl.isMouseOver)
        {
            Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            if (!isDragging)
            {
                initialMousePosition = pos;
                isDragging = true;
                actionApplied = false;
            }

            float deltaX = pos.x - initialMousePosition.x;
            rotationAngle -= deltaX * rotationSpeed * Time.deltaTime;
            card.transform.position = new Vector2(pos.x, fixedY);
            initialMousePosition = pos;
        }
        else
        {
            card.transform.position = Vector2.MoveTowards(card.transform.position, initialCardPosition, returnSpeed * Time.deltaTime);
            rotationAngle = Mathf.MoveTowards(rotationAngle, 0, rotationSpeed * Time.deltaTime);
            isDragging = false;
        }

        card.transform.rotation = Quaternion.Euler(0, 0, rotationAngle);

        if (card.transform.position.x > 1)
        {
            //sr.color = Color.green;
            if (!Input.GetMouseButton(0) && !actionApplied)
            {
                ApplyRandomMetricChange(false); // Вправо — уменьшаем
                CardCounter.Instance.AddSwipe();
                actionApplied = true;
            }
        }
        else if (card.transform.position.x < -1)
        {
            //sr.color = Color.red;
            if (!Input.GetMouseButton(0) && !actionApplied)
            {
                ApplyRandomMetricChange(true); // Влево — увеличиваем
                CardCounter.Instance.AddSwipe();
                actionApplied = true;
            }
        }
        else
        {
            sr.color = Color.white;
        }
        // Показываем текст выбора при частичном свайпе
        if (card.transform.position.x < -1f && card.transform.position.x > -3f)
        {
            leftSwipeText.SetActive(true);
            rightSwipeText.SetActive(false);
        }
        else if (card.transform.position.x > 1f && card.transform.position.x < 3f)
        {
            rightSwipeText.SetActive(true);
            leftSwipeText.SetActive(false);
        }
        else
        {
            leftSwipeText.SetActive(false);
            rightSwipeText.SetActive(false);
        }
    }

    void ApplyRandomMetricChange(bool isIncrease)
    {
        MetricsChange change = new MetricsChange();

        int randomIndex = Random.Range(0, 5); // 5 метрик

        float delta = 10f; 

        if (!isIncrease) delta = -delta;

        switch (randomIndex)
        {
            case 0: change.moneyChange = delta; break;
            case 1: change.socialRatingChange = delta; break;
            case 2: change.mentalHealthChange = delta; break;
            case 3: change.investorTrustChange = delta; break;
            case 4: change.insiderAccessChange = delta; break;
        }

        metricsManager.ApplyMetricsChange(change);
    }
}
