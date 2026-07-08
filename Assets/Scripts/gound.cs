using UnityEngine;

public class gound : MonoBehaviour
{
    public Crop[] crops;

    public Transform hh;

    public void OnTrap()
    {
        hh.gameObject.SetActive(true);

        foreach (Crop c in crops)
        {
            c.slow = true;
        }
    }
}
