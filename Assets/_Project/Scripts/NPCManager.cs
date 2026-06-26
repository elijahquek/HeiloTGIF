using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class NPCManager : MonoBehaviour
{
    [SerializeField] private Image npcImage;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private float displayDuration = 3f;
    [SerializeField] private Sprite defaultNPCSprite;
    [SerializeField] private Sprite happyNPCSprite;
    [SerializeField] private Sprite[] tipSprites = new Sprite[3];
    [SerializeField] private Sprite[] triviaSprites = new Sprite[3];

    private int currentTipSpriteIndex = 0;
    private int currentTriviaSpriteIndex = 0;

    private List<string> tips = new List<string>()
    {
        "Look for ingredients that match the recipe colors!",
        "Grab ingredients quickly - they move fast on the belt!",
        "You can grab multiple ingredients before completing a recipe!",
        "Try to spot patterns in the ingredient sequence!",
        "Some recipes need more ingredients than others - prioritize!",
        "Keep an eye on the timer at the top!",
        "Don't waste time on ingredients you don't need!",
        "Moving ingredients faster means more points!",
    };

    private List<string> trivias = new List<string>()
    {
        "Tomato contains lycopene, a powerful antioxidant!",
        "Seaweed is packed with minerals like iodine and potassium!",
        "Rice is a staple food for over half the world's population!",
        "Chicken breast has more protein than most other meats!",
        "Garlic has been used for thousands of years for its health benefits!",
        "Cheese contains calcium that strengthens your bones!",
        "Onions contain compounds that may help fight inflammation!",
    };

    private float displayTimer = 0f;

    private void Start()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsCompletionSequenceActive)
        {
            HideDialogue();
            displayTimer = 0f;
            return;
        }

        if (displayTimer > 0)
        {
            displayTimer -= Time.deltaTime;
            if (displayTimer <= 0)
            {
                HideDialogue();
            }
        }
    }

    public void ShowTip()
    {
        string tip = tips[Random.Range(0, tips.Count)];
        
        // Rotate through tip sprites
        Sprite currentTipSprite = tipSprites[currentTipSpriteIndex];
        currentTipSpriteIndex = (currentTipSpriteIndex + 1) % tipSprites.Length;
        
        DisplayDialogue(tip, currentTipSprite);
    }

    public void ShowRecipeCompletion(Recipe recipe)
    {
        string message = $"Great! You completed {recipe.name}!\n{recipe.recipeBenefit}";
        DisplayDialogue(message, happyNPCSprite);
    }

    public void ShowIngredientTrivia()
    {
        string trivia = trivias[Random.Range(0, trivias.Count)];
        
        // Rotate through trivia sprites
        Sprite currentTriviaSprite = triviaSprites[currentTriviaSpriteIndex];
        currentTriviaSpriteIndex = (currentTriviaSpriteIndex + 1) % triviaSprites.Length;
        
        DisplayDialogue(trivia, currentTriviaSprite);
    }

    public void ShowGameOver(string reason = "Game Over! Great effort!")
    {
        string message = reason;
        DisplayDialogue(message, defaultNPCSprite);
    }

    private void DisplayDialogue(string message, Sprite sprite = null)
    {
        if (GameManager.Instance != null && GameManager.Instance.IsCompletionSequenceActive)
            return;

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(true);
            
            if (dialogueText != null)
                dialogueText.text = message;

            if (npcImage != null && sprite != null)
            {
                npcImage.sprite = sprite;
                npcImage.preserveAspect = true;
            }

            displayTimer = displayDuration;
        }
    }

    private void HideDialogue()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }
}
