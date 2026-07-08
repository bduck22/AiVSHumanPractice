using UnityEngine;
using UnityEngine.UI;

public class PlayerCropInteractor : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private PlayerFullness playerFullness;

    public Crop currentCrop;

    public bool stop;

    public Text info;

    private void Awake()
    {
        if (playerFullness == null)
        {
            playerFullness = GetComponent<PlayerFullness>();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryEatCrop();
        }

        if (stop)
        {
            info.transform.parent.gameObject.SetActive(true);
            if (currentCrop == null)
            {
                info.text = "문 갉아 먹는 중.. (포만감 소모)";
            }
            else
            {
                info.text = $"작물 먹는 중...  {(currentCrop.cropData.eatTime - currentCrop.time2).ToString("#,##0")}s";
            }
        }
    }

    private void TryEatCrop()
    {
        if (currentCrop == null) return;

        stop = true;
        currentCrop.TryEat(this, playerFullness);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.transform.GetComponentInParent<Crop>())
        {
            currentCrop = other.transform.GetComponentInParent<Crop>();
        }
    }

    private void OnCollisionExit(Collision other)
    {
        if (other.transform.GetComponentInParent<Crop>())
        {
            if (currentCrop == other.transform.GetComponentInParent<Crop>())
            {
                currentCrop = null;
            }
        }
    }
}