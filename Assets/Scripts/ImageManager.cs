using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class ImagePair
{
    public string name;          // shows as the element label in the Inspector
    public Sprite humanImage;
    public Sprite aiImage;
}

public class ImageManager : MonoBehaviour
{
    [Header("Image Pairs")]
    public List<ImagePair> imagePairs = new List<ImagePair>();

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
        if (usedIndexes.Count >= imagePairs.Count)
        {
            return false;
        }

        int index = Random.Range(0, imagePairs.Count);

        while (usedIndexes.Contains(index))
        {
            index = Random.Range(0, imagePairs.Count);
        }

        CurrentIndex = index;
        usedIndexes.Add(index);

        ImagePair pair = imagePairs[index];

        if (pair.humanImage == null || pair.aiImage == null)
        {
            Debug.LogError("Image pair '" + pair.name + "' is missing a sprite!");
            return false;
        }

        IsLeftImageAI = Random.value < 0.5f;

        LeftImage = IsLeftImageAI ? pair.aiImage : pair.humanImage;
        RightImage = IsLeftImageAI ? pair.humanImage : pair.aiImage;

        return true;
    }

    public int GetPairCount()
    {
        return imagePairs.Count;
    }
}