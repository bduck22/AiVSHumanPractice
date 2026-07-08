using UnityEngine;
using UnityEngine.UI;

public class PlayerFullness : MonoBehaviour
{
    [Header("Fullness Settings")]
    [SerializeField] private float maxFullness = 100f;
    [SerializeField] private float currentFullness = 50f;

    public float CurrentFullness => currentFullness;
    public float MaxFullness => maxFullness;

    public Image slider;
    public Text text;

    private void Update()
    {
        text.text = "포만감\n"+((CurrentFullness / MaxFullness)).ToString("##0%");
        slider.fillAmount = (CurrentFullness / MaxFullness);
    }

    public void AddFullness(float amount)
    {
        currentFullness += amount;
        currentFullness = Mathf.Clamp(currentFullness, 0f, maxFullness);

        //Debug.Log($"포만감 회복: {amount}, 현재 포만감: {currentFullness}");
    }
}