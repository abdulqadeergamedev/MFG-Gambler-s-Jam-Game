using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RecipeBookUI : MonoBehaviour
{
    [Header("Overlay & Book Visual")]
    [SerializeField] private GameObject recipeBookOverlay;
    [SerializeField] private Image bookImage;
    [SerializeField] private float bookHeight = 850f; // Adjust this to control the height of ALL pages!

    [Header("Book Pages (Front Cover -> Open Pages -> Back Cover)")]
    [SerializeField] private List<Sprite> bookPages = new List<Sprite>();

    [Header("Navigation Arrows")]
    [SerializeField] private GameObject leftArrowButton;
    [SerializeField] private GameObject rightArrowButton;

    [Header("Options")]
    [SerializeField] private bool pauseGameWhileOpen = true;

    private int _currentPage = 0;

    private void Start()
    {
        if (recipeBookOverlay != null)
            recipeBookOverlay.SetActive(false);
    }

    public void OpenBook()
    {
        if (recipeBookOverlay == null || bookPages.Count == 0) return;

        _currentPage = 0;
        recipeBookOverlay.SetActive(true);
        UpdateBookView();

        if (pauseGameWhileOpen)
            Time.timeScale = 0f;
    }

    public void CloseBook()
    {
        if (recipeBookOverlay == null) return;

        recipeBookOverlay.SetActive(false);

        if (pauseGameWhileOpen)
            Time.timeScale = 1f;
    }

    public void NextPage()
    {
        if (_currentPage < bookPages.Count - 1)
        {
            _currentPage++;
            UpdateBookView();
        }
    }

    public void PreviousPage()
    {
        if (_currentPage > 0)
        {
            _currentPage--;
            UpdateBookView();
        }
    }

    private void UpdateBookView()
    {
        if (bookImage != null && _currentPage >= 0 && _currentPage < bookPages.Count)
        {
            Sprite currentSprite = bookPages[_currentPage];
            bookImage.sprite = currentSprite;

            if (currentSprite != null && currentSprite.rect.height > 0)
            {
                float aspectRatio = currentSprite.rect.width / currentSprite.rect.height;
                bookImage.rectTransform.sizeDelta = new Vector2(bookHeight * aspectRatio, bookHeight);
            }
        }

        if (leftArrowButton != null)
            leftArrowButton.SetActive(_currentPage > 0);

        if (rightArrowButton != null)
            rightArrowButton.SetActive(_currentPage < bookPages.Count - 1);
    }
}