using UnityEngine;
using System.Collections.Generic;

public class ImageManager : MonoBehaviour
{
    [Header("Image Collections")]
    public List<Sprite> humanImages = new List<Sprite>();
    public List<Sprite> aiImages = new List<Sprite>();

    private HashSet<int> usedIndexes = new HashSet<int>();

    public Sprite LeftImage { get; private set; }
    public Sprite RightImage { get; private set; }

    public bool IsLeftImageAI { get; private set; }
    public int CurrentIndex { get; private set; } = -1;

    public void ResetImages()
    {
        usedIndexes.Clear();

        CurrentIndex = -1;
        LeftImage = null;
        RightImage = null;
    }

    public bool SelectImagePair()
    {
        if (humanImages.Count != aiImages.Count)
        {
            Debug.LogError("Image lists must be the same size!");
            return false;
        }

        if (usedIndexes.Count >= humanImages.Count)
        {
            return false;
        }

        int index = Random.Range(0, humanImages.Count);

        while (usedIndexes.Contains(index))
        {
            index = Random.Range(0, humanImages.Count);
        }
        
        CurrentIndex = index;

        usedIndexes.Add(index);

        IsLeftImageAI = Random.value < 0.5f;

        if (IsLeftImageAI)
        {
            LeftImage = aiImages[index];
            RightImage = humanImages[index];
        }
        else
        {
            LeftImage = humanImages[index];
            RightImage = aiImages[index];
        }

        return true;
    }

    public int GetPairCount()
    {
        return Mathf.Min(humanImages.Count, aiImages.Count);
    }
}