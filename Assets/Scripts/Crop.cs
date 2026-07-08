using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Crop : MonoBehaviour
{
    [Header("Data")]
    public CropData cropData;

    [Header("Visual")]
    [SerializeField] private GameObject cropVisual;

    private bool isAvailable = true;
    private bool isEating = false;

    public CropData Data => cropData;
    public bool IsAvailable => isAvailable;

    public bool slow;

    Text gauge;

    public float time;
    public float time2;

    private void Start()
    {
        gauge = GameManager.instance.SpawnGauge();
    }

    private void Update()
    {
        if (isEating&& !isAvailable)
        {
            time2 += Time.deltaTime;
        }

        if (!isAvailable)
        {
            time += Time.deltaTime;
            gauge.transform.position = transform.position + new Vector3(0, 0.5f, 0);

            gauge.text = (cropData.regrowTime - time).ToString("#,##0.0") + "s";
        }
        else
        {
            time = 0;
            time = 0;
        }
        gauge.gameObject.SetActive(!isAvailable);
    }

    public void TryEat(PlayerCropInteractor pc, PlayerFullness playerFullness)
    {
        if (!isAvailable) return;
        if (isEating) return;

        StartCoroutine(EatRoutine(pc, playerFullness));
    }

    private IEnumerator EatRoutine(PlayerCropInteractor pc, PlayerFullness playerFullness)
    {
        isEating = true;

        yield return new WaitForSeconds(cropData.eatTime + (slow? 5:0));

        playerFullness.AddFullness(cropData.fullnessAmount);

        SetAvailable(false);

        pc.stop = false;
        pc.currentCrop = null;

        yield return new WaitForSeconds(cropData.regrowTime);

        SetAvailable(true);

        isEating = false;
    }

    private void SetAvailable(bool value)
    {
        isAvailable = value;

        if (cropVisual != null)
        {
            cropVisual.SetActive(value);
        }
        else
        {
            gameObject.SetActive(value);
        }
    }
}