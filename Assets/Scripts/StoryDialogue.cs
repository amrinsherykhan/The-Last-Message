using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.IO;

public class StoryDialogue : MonoBehaviour
{
    [System.Serializable]
    public class StoryLine
    {
        [TextArea] public string dialogue;
        public Sprite background;
        public Sprite character;
        public string speaker;
    }

    [System.Serializable]
    private class SaveData
    {
        public int lineIndex;
        public int pendingBranch;
        public List<int> history = new List<int>();
        public List<string> decisionKeys = new List<string>();
        public List<string> decisionValues = new List<string>();
    }

    [Header("UI References")]
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image characterImage;
    [SerializeField] private TMP_Text speakerNameText;
    [SerializeField] private GameObject namePanel;

    [Header("Decision UI")]
    [SerializeField] private Button nextButton;
    [SerializeField] private GameObject choicePanel;
    [SerializeField] private TMP_Text choiceTitle;
    [SerializeField] private Button choiceButton1;
    [SerializeField] private Button choiceButton2;
    [SerializeField] private Button choiceButton3;

    [Header("Story Lines")]
    [SerializeField] private StoryLine[] lines;

    private int lineIndex;
    private int pendingBranch = -1;

    private Stack<int> storyHistory = new Stack<int>();

    private Dictionary<string, string> decisions =
        new Dictionary<string, string>();

    private string SavePath =>
        Path.Combine(Application.persistentDataPath, "storysave.json");

    public int CurrentLineIndex => lineIndex;

    private void Start()
    {
        lineIndex = 0;
        storyHistory.Clear();

        choicePanel.SetActive(false);
        ShowLine();
    }

    // NEXT BUTTON
    public void ContinueStory()
    {
        if (choicePanel.activeSelf)
            return;

        int nextLine = GetNextLine();

        if (nextLine < 0 || nextLine >= lines.Length)
            return;

        storyHistory.Push(lineIndex);
        lineIndex = nextLine;

        ShowLine();
    }

    // GET NEXT STORY LINE
    private int GetNextLine()
    {
        if (pendingBranch >= 0)
        {
            int branch = pendingBranch;
            pendingBranch = -1;
            return branch;
        }

        if (lineIndex == 87 || lineIndex == 88)
            return 31;

        if (lineIndex == 89 || lineIndex == 90)
            return 61;

        if (lineIndex == 91)
            return -1;

        return lineIndex + 1;
    }

    // BACK BUTTON
    public void GoBack()
    {
        if (pendingBranch >= 0)
        {
            pendingBranch = -1;
            ShowLine();
            return;
        }

        if (storyHistory.Count == 0)
            return;

        lineIndex = storyHistory.Pop();
        ShowLine();
    }

    // SAVE GAME
    public void SaveGame()
    {
        try
        {
            SaveData data = new SaveData
            {
                lineIndex = lineIndex,
                pendingBranch = pendingBranch,
                history = new List<int>(storyHistory.ToArray())
            };

            foreach (var decision in decisions)
            {
                data.decisionKeys.Add(decision.Key);
                data.decisionValues.Add(decision.Value);
            }

            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(SavePath, json);

            Debug.Log("Game saved successfully!");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Save failed: " + e.Message);
        }
    }

    // DISPLAY DIALOGUE
    private void ShowLine()
    {
        if (lines == null || lines.Length == 0)
            return;

        lineIndex = Mathf.Clamp(lineIndex, 0, lines.Length - 1);

        StoryLine line = lines[lineIndex];

        dialogueText.text = line.dialogue;
        backgroundImage.sprite = line.background;

        characterImage.sprite = line.character;
        characterImage.enabled = line.character != null;

        speakerNameText.text = line.speaker;

        namePanel.SetActive(!string.IsNullOrWhiteSpace(line.speaker));

        nextButton.gameObject.SetActive(true);
        choicePanel.SetActive(false);

        if (lineIndex == 29)
        {
            ShowDecision(
                "first",
                "What should Alex do?",
                "OPEN THE DOOR",
                "IGNORE THE KNOCKING",
                "CALL MAYA"
            );
        }
        else if (lineIndex == 57)
        {
            ShowDecision(
                "second",
                "What should Alex believe?",
                "TRUST MAYA",
                "INVESTIGATE THE PHOTOGRAPH",
                "DELETE THE MESSAGES"
            );
        }
        else if (lineIndex == 71)
        {
            ShowDecision(
                "final",
                "What should Alex do?",
                "REMEMBER THE TRUTH",
                "FORGET EVERYTHING",
                ""
            );
        }
    }

    // SHOW DECISION PANEL
    private void ShowDecision(
        string id,
        string title,
        string option1,
        string option2,
        string option3)
    {
        choiceTitle.text = title;

        SetChoiceButton(choiceButton1, option1, id, 1);
        SetChoiceButton(choiceButton2, option2, id, 2);
        SetChoiceButton(choiceButton3, option3, id, 3);

        nextButton.gameObject.SetActive(false);
        choicePanel.SetActive(true);
    }

    // SET UP CHOICE BUTTON
    private void SetChoiceButton(
        Button button,
        string option,
        string decisionID,
        int optionNumber)
    {
        button.gameObject.SetActive(!string.IsNullOrEmpty(option));

        TMP_Text text = button.GetComponentInChildren<TMP_Text>();

        if (text != null)
            text.text = option;

        button.onClick.RemoveAllListeners();

        button.onClick.AddListener(
            () => SelectDecision(decisionID, optionNumber)
        );
    }

    // RECORD PLAYER DECISION
    private void SelectDecision(string id, int option)
    {
        string[] options;
        int[] branches;

        if (id == "first")
        {
            options = new string[]
            {
                "OPEN THE DOOR",
                "IGNORE THE KNOCKING",
                "CALL MAYA"
            };

            branches = new int[] { 87, 30, 88 };
        }
        else if (id == "second")
        {
            options = new string[]
            {
                "TRUST MAYA",
                "INVESTIGATE THE PHOTOGRAPH",
                "DELETE THE MESSAGES"
            };

            branches = new int[] { 89, 58, 90 };
        }
        else
        {
            options = new string[]
            {
                "REMEMBER THE TRUTH",
                "FORGET EVERYTHING"
            };

            branches = new int[] { 72, 91 };
        }

        int index = option - 1;

        if (index < 0 || index >= options.Length)
            return;

        decisions[id] = options[index];
        pendingBranch = branches[index];

        Debug.Log("Decision recorded: " + id);

        choicePanel.SetActive(false);
        nextButton.gameObject.SetActive(true);
    }

    // GET PLAYER DECISION
    public string GetDecision(string id)
    {
        return decisions.TryGetValue(id, out string result)
            ? result
            : "";
    }
}