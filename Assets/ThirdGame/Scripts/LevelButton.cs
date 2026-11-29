using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelButton : MonoBehaviour
{
    public Button button;
    public TMP_Text titleText;
    public TMP_Text infoText;
    public TMP_Text difficultyText;
    public TMP_Text bestText;
    public Image bestFill;      // Image tipo Filled (opcional)
    public Image thumbnail;     // opcional

    public void Setup(LevelData level, Action<LevelData> onClick)
    {
        float best = ProgressSave.GetBest(level);

        titleText.text = level.levelName;
        infoText.text = $"{level.bpm:0} BPM";
        difficultyText.text = $"Dificultad {level.difficulty}/5";
        bestText.text = best >= 1f ? "¡Completado!" : $"Mejor: {Mathf.RoundToInt(best * 100f)}%";

        if (bestFill != null) bestFill.fillAmount = best;
        if (thumbnail != null)
        {
            thumbnail.sprite = level.thumbnail;
            thumbnail.enabled = level.thumbnail != null;
        }

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick(level));
    }
}
