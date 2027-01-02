using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

[System.Serializable]
public struct P_UI_Button
{
    public Button button;
    public TextMeshProUGUI textMesh;
}
public class P1_UI : MonoBehaviour
{
    [SerializeField] private Color unselected_color = Color.white;
    [SerializeField] private Color selected_color = Color.green;
    [SerializeField] private List<P_UI_Button> button_list = new List<P_UI_Button>();

    private static char add_char = ' ';
    private int current_index = -1;

    private InputSystem_Actions input;
    private bool can_move = true;
    private void Start()
    {
        input = GameController.Instance.input;
    }
    private void Update()
    {
        Vector2 move = input.Player.Move.ReadValue<Vector2>();

        if (can_move && move.y != 0)
        {
            MoveP1(move);
        }
        else if (move.y == 0)
        {
            can_move = true;
        }

        if (input.Player.Jump.WasPressedThisFrame() && CheckButtonAvalible(current_index))
        {
            button_list[current_index].button.onClick.Invoke();
        }
    }
    private void MoveP1(Vector2 move)
    {
        if (current_index == -1) { SelectButton(0); }
        else if (move.y > 0)
        {
            int next_index = current_index - 1;
            bool avalible_button = CheckButtonAvalible(next_index);
            while (!avalible_button)
            {
                if (next_index > 0) { next_index--; }
                else { next_index = button_list.Count - 1; }

                avalible_button = CheckButtonAvalible(next_index);
            }

            SelectButton(next_index);
        }
        else if (move.y < 0)
        {
            int next_index = current_index + 1;
            bool avalible_button = CheckButtonAvalible(next_index);
            while (!avalible_button)
            {
                if (next_index < button_list.Count - 1) { next_index++; }
                else { next_index = 0; }

                avalible_button = CheckButtonAvalible(next_index);
            }

            SelectButton(next_index);
        }
        can_move = false;
    }
    private bool CheckButtonAvalible(int i)
    {
        if (i >= 0 && i < button_list.Count)
        {
            return button_list[i].button.gameObject.activeSelf;
        }
        return false;
    }

    public void SelectButton(int index)
    {
        if (current_index == index) { return; }

        if (current_index != -1) { UnselectButton(current_index); }
        current_index = index;

        button_list[index].textMesh.color = selected_color;
        button_list[index].textMesh.text = add_char + button_list[index].textMesh.text;
    }
    public void UnselectButton(int index)
    {
        button_list[index].textMesh.color = unselected_color;
        button_list[index].textMesh.text = button_list[index].textMesh.text.Substring(1);
    }
    public void Test(string show_text)
    {
        Debug.Log(show_text);
    }
}
