using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
[RequireComponent(typeof(Image))]
public class SetImage : MonoBehaviour
{
    public bool isWidth = true;
<<<<<<< HEAD
=======
    public float targetWidth;
>>>>>>> cb0234142980505834e8d186fb161607fad195e4

    private Image img;
    private RectTransform rt;

<<<<<<< HEAD
    void Awake()
    {
        Cache();
    }

    void Start()
    {
        ApplySize();
    }

#if UNITY_EDITOR
    void Update()
    {
        if (!Application.isPlaying)
        {
            ApplySize();
=======
    private void Awake()
    {
        Cache();
        UpdateSize();
    }

    private void OnEnable()
    {
        Cache();
        UpdateSize();
    }

    private void Start()
    {
        Cache();
        UpdateSize();
    }

    private void OnValidate()
    {
        Cache();
        UpdateSize();
    }

    private void OnRectTransformDimensionsChange()
    {
        Cache();
        UpdateSize();
    }

#if UNITY_EDITOR
    private void Update()
    {
        if (!Application.isPlaying)
        {
            Cache();
            UpdateSize();
>>>>>>> cb0234142980505834e8d186fb161607fad195e4
        }
    }
#endif

<<<<<<< HEAD
    void OnValidate()
    {
        Cache();
        ApplySize();
    }

    void Cache()
=======
    private void Cache()
>>>>>>> cb0234142980505834e8d186fb161607fad195e4
    {
        if (img == null) img = GetComponent<Image>();
        if (rt == null) rt = GetComponent<RectTransform>();
    }

<<<<<<< HEAD
    public void ApplySize()
    {
        Cache();

        if (img == null || rt == null || img.sprite == null)
            return;
=======
    public void UpdateSize()
    {
        if (img == null || rt == null || img.sprite == null) return;
>>>>>>> cb0234142980505834e8d186fb161607fad195e4

        float originalWidth = img.sprite.rect.width;
        float originalHeight = img.sprite.rect.height;

<<<<<<< HEAD
        if (originalWidth <= 0 || originalHeight <= 0)
            return;

        if (isWidth)
        {
            float targetWidth = rt.rect.width;
            float newHeight = targetWidth * (originalHeight / originalWidth);

            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, targetWidth);
=======
        if (originalWidth <= 0 || originalHeight <= 0) return;

        if (isWidth)
        {
            float width = targetWidth > 0 ? targetWidth : rt.rect.width;
            float newHeight = width * originalHeight / originalWidth;

            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
>>>>>>> cb0234142980505834e8d186fb161607fad195e4
            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, newHeight);
        }
        else
        {
<<<<<<< HEAD
            float targetHeight = rt.rect.height;
            float newWidth = targetHeight * (originalWidth / originalHeight);

            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, targetHeight);
=======
            float height = rt.rect.height;
            float newWidth = height * originalWidth / originalHeight;

            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
>>>>>>> cb0234142980505834e8d186fb161607fad195e4
            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, newWidth);
        }
    }
}