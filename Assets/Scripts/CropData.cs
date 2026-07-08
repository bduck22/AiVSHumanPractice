using UnityEngine;

[CreateAssetMenu(fileName = "CropData", menuName = "Game/Crop Data")]
public class CropData : ScriptableObject
{
    [Header("Basic")]
    public string cropName;

    [Header("Eat Settings")]
    public float eatTime = 1f;
    public float fullnessAmount = 10f;

    [Header("Grow Settings")]
    public float regrowTime = 5f;
}