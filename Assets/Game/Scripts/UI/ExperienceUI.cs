using UnityEngine;
using TMPro;

public class ExperienceUI : MonoBehaviour
{
    [SerializeField] private TMP_Text experience;
    [SerializeField] private LevelSystem levelSystem;

    private void Update()
    {
        experience.text = $"EXP: {levelSystem.CurrentExp} / {levelSystem.ExpToNextLevel}";
    }
}
