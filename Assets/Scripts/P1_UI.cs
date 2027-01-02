using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class P1_UI : MonoBehaviour
{
    [SerializeField] private Color unselected_color = Color.white;
    [SerializeField] private Color selected_color = Color.green;
    [SerializeField] private List<TextMeshProUGUI> button_texts = new List<TextMeshProUGUI>();

    private static char add_char = ' ';
    public void SelectButton(int index)
    {
        button_texts[index].color = selected_color;

        button_texts[index].text = add_char + button_texts[index].text;
    }
    public void UnselectButton(int index)
    {
        button_texts[index].color = unselected_color;

        button_texts[index].text = button_texts[index].text.Substring(1);
    }
}
