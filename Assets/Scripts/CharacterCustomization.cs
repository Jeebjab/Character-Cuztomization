using System.Collections.Generic;
using UnityEngine;

public class CharacterCustomizer : MonoBehaviour
{
    [Header("Target Character")]
    public Transform characterTransform;
    public MeshRenderer characterSkinMesh; //Place Holder if I'll Add Character Model

    [Header("Anchors")]
    public Transform hairAnchor;
    public Transform faceAnchor;
    public Transform feetAnchor;

    [Header("Options")]
    public List<Color> skinColors;
    public List<GameObject> hairPrefabs;
    public List<GameObject> facePrefabs;
    public List<GameObject> feetPrefabs;

    // Tracks current selections
    private int currentSkinIndex = 0;
    private int currentHairIndex = 0;
    private int currentFaceIndex = 0;
    private int currentFeetIndex = 0;

    // Tracks All Spawned objects
    private GameObject currentHairObject;
    private GameObject currentFaceObject;
    private GameObject currentFeetObject;

    void Start()
    {
        // Sets up Default options
        UpdateSkin();
        UpdateHair();
        UpdateFace();
        UpdateFeet();
    }

    //Skin Color Changer
    public void NextSkin()
    {
        currentSkinIndex++;
        if (currentSkinIndex >= skinColors.Count) currentSkinIndex = 0;
        UpdateSkin();
    }

    void UpdateSkin()
    {
        characterSkinMesh.material.color = skinColors[currentSkinIndex];
    }

   //Hair Changer
    public void NextHair()
    {
        currentHairIndex++;
        if (currentHairIndex >= hairPrefabs.Count) currentHairIndex = 0;
        UpdateHair();
    }

    void UpdateHair()
    {
        if (currentHairObject != null) Destroy(currentHairObject);
   
        if (hairPrefabs.Count == 0) return;

        currentHairObject = Instantiate(hairPrefabs[currentHairIndex], hairAnchor);
        currentHairObject.transform.localPosition = Vector3.zero;
        currentHairObject.transform.localRotation = Quaternion.identity;
    }

    //Face Changer
    public void NextFace()
    {
        currentFaceIndex++;
        if (currentFaceIndex >= facePrefabs.Count) currentFaceIndex = 0;
        UpdateFace();
    }

    void UpdateFace()
    {
        if (currentFaceObject != null) Destroy(currentFaceObject);
        if (facePrefabs.Count == 0) return;

        currentFaceObject = Instantiate(facePrefabs[currentFaceIndex], faceAnchor);
        currentFaceObject.transform.localPosition = Vector3.zero;
        currentFaceObject.transform.localRotation = Quaternion.identity;
    }

    // Feet Changer
    public void NextFeet()
    {
        currentFeetIndex++;
        if (currentFeetIndex >= feetPrefabs.Count) currentFeetIndex = 0;
        UpdateFeet();
    }

    void UpdateFeet()
    {
        if (currentFeetObject != null) Destroy(currentFeetObject);
        if (feetPrefabs.Count == 0) return;

        currentFeetObject = Instantiate(feetPrefabs[currentFeetIndex], feetAnchor);
        currentFeetObject.transform.localPosition = Vector3.zero;
        currentFeetObject.transform.localRotation = Quaternion.identity;
    }
}