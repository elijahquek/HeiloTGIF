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
    [SerializeField] private Sprite thinkerNPCSprite;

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
    private Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }

    private void Update()
    {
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
        DisplayDialogue(tip, thinkerNPCSprite);
        
        // Play thinking animation
        if (animator != null)
            animator.SetTrigger("Think");
    }

    public void ShowRecipeCompletion(Recipe recipe)
    {
        string message = $"Great! You completed {recipe.name}!\n{recipe.recipeBenefit}";
        DisplayDialogue(message, happyNPCSprite);
        
        // Play celebration animation
        if (animator != null)
            animator.SetTrigger("Celebrate");
    }

    public void ShowIngredientTrivia()
    {
        string trivia = trivias[Random.Range(0, trivias.Count)];
        DisplayDialogue(trivia, defaultNPCSprite);
    }

    public void ShowGameOver(string reason = "Game Over! Great effort!")
    {
        string message = reason;
        DisplayDialogue(message, defaultNPCSprite);
        
        if (animator != null)
            animator.SetTrigger("Wave");
    }

    private void DisplayDialogue(string message, Sprite sprite = null)
    {
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(true);
            
            if (dialogueText != null)
                dialogueText.text = message;

            if (npcImage != null && sprite != null)
                npcImage.sprite = sprite;

            displayTimer = displayDuration;
        }
    }

    private void HideDialogue()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }
}
