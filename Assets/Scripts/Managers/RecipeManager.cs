using System.Collections.Generic;
using UnityEngine;

public class RecipeManager : MonoBehaviour
{
    public static RecipeManager Instance { get; private set; }

    [Header("Текущий рецепт")]
    public List<string> currentRecipeTags = new List<string>();
    public int recipeComplexity = 2;
    public int currentMistakes = 0;
    public int maxMistakes = 3;

    [System.Serializable]
    public class DishRecipe
    {
        public string dishName;
        public Sprite dishIcon;
        public List<string> requiredTags;
    }

    [Header("База готовых блюд")]
    public List<DishRecipe> dishDatabase;

    private List<string> originalRecipeTags = new List<string>();
    private Sprite lastDishSprite;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void GenerateNewRecipe()
    {
        currentRecipeTags.Clear();
        originalRecipeTags.Clear();
        currentMistakes = 0;

        List<string> allAvailableTags = new List<string>();
        foreach (var item in ItemSpawner.Instance.allItems)
        {
            foreach (var tag in item.tags)
            {
                if (!allAvailableTags.Contains(tag)) allAvailableTags.Add(tag);
            }
        }

        for (int i = 0; i < recipeComplexity; i++)
        {
            string randomTag = allAvailableTags[Random.Range(0, allAvailableTags.Count)];
            while (currentRecipeTags.Contains(randomTag))
            {
                randomTag = allAvailableTags[Random.Range(0, allAvailableTags.Count)];
            }
            currentRecipeTags.Add(randomTag);
        }

        originalRecipeTags.AddRange(currentRecipeTags);
        UpdateRecipeUI();
    }

    public bool ProcessItem(DraggableItem item)
    {
        if (GameManager.Instance.currentState != GameState.Playing) return false;

        if (item.itemData.isTimeBonus)
        {
            GameManager.Instance.AddTime(item.itemData.timeToAdd);
            ShowTextSafe("+ TIME", Color.cyan);
            return false;
        }

        if (item.itemData.isTrash)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.badFoodSound);
            ShowTextSafe("Ew! A shoe.", Color.gray);
            return false;
        }

        if (item.itemData.isJoker)
        {
            if (currentRecipeTags.Count > 0)
            {
                currentRecipeTags.Clear();
                ShowTextSafe("JOKER!", Color.magenta);
                return CompleteRecipe();
            }
            return false;
        }

        if (item.TryGetComponent<SpoiledItem>(out var spoiled) && spoiled.isSpoiled)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.badFoodSound);
            RegisterMistake("Ew! Spoiled!");
            return false;
        }

        bool isMatch = false;
        foreach (string requiredTag in currentRecipeTags)
        {
            if (item.itemData.tags.Contains(requiredTag))
            {
                isMatch = true;
                currentRecipeTags.Remove(requiredTag);
                break;
            }
        }

        if (isMatch)
        {
            if (currentRecipeTags.Count == 0) return CompleteRecipe();
            else
            {
                UpdateRecipeUI();
                ShowTextSafe("Yum!", Color.yellow);
                return false;
            }
        }
        else
        {
            RegisterMistake("Wrong!");
            return false;
        }
    }

    private bool CompleteRecipe()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.scoreSound);
        CheckForDishTransformation();
        int pointsEarned = recipeComplexity * 100;
        GameManager.Instance.AddScore(pointsEarned);
        ShowTextSafe($"+{pointsEarned}", Color.green);

        if (GameManager.Instance.score >= 1000 && recipeComplexity < 3) recipeComplexity = 3;
        if (GameManager.Instance.score >= 3000 && recipeComplexity < 4) recipeComplexity = 4;

        GenerateNewRecipe();
        return true;
    }

    private void CheckForDishTransformation()
    {
        lastDishSprite = null;
        if (dishDatabase == null || dishDatabase.Count == 0) return;

        DishRecipe matchedDish = null;
        List<string> sortedRecipeTags = new List<string>(originalRecipeTags);
        sortedRecipeTags.Sort();

        foreach (var dish in dishDatabase)
        {
            if (dish.requiredTags.Count == sortedRecipeTags.Count)
            {
                List<string> sortedDishTags = new List<string>(dish.requiredTags);
                sortedDishTags.Sort();
                bool allMatch = true;
                for (int i = 0; i < sortedRecipeTags.Count; i++)
                {
                    if (sortedRecipeTags[i] != sortedDishTags[i]) { allMatch = false; break; }
                }
                if (allMatch) { matchedDish = dish; break; }
            }
        }

        if (matchedDish == null)
        {
            matchedDish = dishDatabase[Random.Range(0, dishDatabase.Count)];
        }
        lastDishSprite = matchedDish.dishIcon;
    }

    public Sprite GetLastDishSprite() => lastDishSprite;

    private void RegisterMistake(string message)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.errorSound);
        currentMistakes++;
        GameManager.Instance.totalMistakes++;
        UpdateRecipeUI();
        ShowTextSafe(message, Color.red);
        if (currentMistakes >= maxMistakes) GameManager.Instance.EndGame("Too many mistakes!");
    }

    private void ShowTextSafe(string text, Color color)
    {
        Vector3 pos = new Vector3(Screen.width / 2f, Screen.height / 2f + 100f, 0);
        if (UIManager.Instance != null) UIManager.Instance.ShowFloatingText(text, color, pos);
    }

    private void UpdateRecipeUI()
    {
        string recipeString = string.Join(" + ", currentRecipeTags);
        if (string.IsNullOrEmpty(recipeString)) recipeString = "Cooking...";
        if (UIManager.Instance != null) UIManager.Instance.UpdateRecipeUI(recipeString, currentMistakes);
    }
}