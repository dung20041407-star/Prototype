using TMPro;
using UnityEngine;

public class PotentialPointUI : MonoBehaviour
{
    [SerializeField] private LevelSystem levelSystem;
    [SerializeField] private TMP_Text potentialPointAmount;
    private void Update()
    {
        potentialPointAmount.text = levelSystem.AvailablePotentialPoint.ToString();
    }
}
