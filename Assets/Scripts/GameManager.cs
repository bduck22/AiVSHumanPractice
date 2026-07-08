using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Transform Gauges;

    public GameObject Gauge;

    public static GameManager instance;

    public float DoorHp=1000;
    public Slider DoorHpSlider;

    private void Update()
    {
        DoorHpSlider.value = DoorHp / 1000f;
    }

    private void Awake()
    {
        instance = this;
    }

    public Text SpawnGauge()
    {
        return Instantiate(Gauge, Gauges).GetComponent<Text>();
    }
}
