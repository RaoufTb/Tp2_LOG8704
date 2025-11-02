using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;


public class MultipleImageTracker : MonoBehaviour
{
    // Liste des prefab (les 3 pokemons specifiques)
    [SerializeField] List<GameObject> prefabs = new List<GameObject>();
    // ARTrackedImageManager du AR RIG
    private ARTrackedImageManager trackedImageManager;
    // Dic nomPokemon et prefab
    private Dictionary<string, GameObject> dicPokemon;

    void Start()
    {
        // get ARTrackedImageManager du AR RIG
        trackedImageManager = GetComponent<ARTrackedImageManager>();

        // gestion du null
        if (trackedImageManager == null) return;

        // listener pour les changements d'images
        trackedImageManager.trackablesChanged.AddListener(OnImagesTrackedChanged);

        dicPokemon = new Dictionary<string, GameObject>();
        SetUp();
    }

 
    private void OnDestroy()
    {
        trackedImageManager.trackablesChanged.RemoveListener(OnImagesTrackedChanged);

    }

    private void SetUp()
    {
        foreach (var prefab in prefabs)
        {
            var prefabObject =Instantiate(prefab, Vector3.zero, Quaternion.identity);
            prefabObject.name  = prefab.name;
            prefabObject.gameObject.SetActive(false);
            dicPokemon.Add(prefabObject.name, prefabObject);
        }
    }   
    
    private void OnImagesTrackedChanged(ARTrackablesChangedEventArgs<ARTrackedImage> trackedPokemonCards)
    {

        foreach(var pokemonCardImage in trackedPokemonCards.added)
        {
            UpdateTrackedImage(pokemonCardImage);
        }

        foreach (var pokemonCardImage in trackedPokemonCards.updated)
        {
            UpdateTrackedImage(pokemonCardImage);
        }

        foreach (var pokemonCardImage in trackedPokemonCards.removed)
        {
            UpdateTrackedImage(pokemonCardImage.Value);
        }
    }

    private void UpdateTrackedImage(ARTrackedImage pokemonCardImage)
    {
        if(pokemonCardImage == null) return;
        if (pokemonCardImage.trackingState is TrackingState.None)
        {
            dicPokemon[pokemonCardImage.referenceImage.name].gameObject.SetActive(false);
            return;
        }

        dicPokemon[pokemonCardImage.referenceImage.name].gameObject.SetActive(true);
        dicPokemon[pokemonCardImage.referenceImage.name].transform.position = pokemonCardImage.transform.position;
        dicPokemon[pokemonCardImage.referenceImage.name].transform.rotation = pokemonCardImage.transform.rotation;
    }
}
