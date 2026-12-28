using UnityEngine;

public class BoutonInfo : MonoBehaviour
{
    [Header("Panneau à afficher / masquer")]
    [Tooltip("Glisse ici le Canvas (ex: Panneau_PremiersOrdis)")]
    public GameObject panneauInfo;

    // Garde en mémoire le dernier panneau ouvert pour n'en avoir qu'un seul à l'écran
    private static GameObject panneauActuelOuvert;

    // À appeler sur l'événement Select Entered du bouton rouge
    public void BasculerPanneau()
    {
        if (panneauInfo == null) return;

        // Si ce panneau est déjà ouvert, on le ferme
        if (panneauInfo.activeSelf)
        {
            panneauInfo.SetActive(false);
            panneauActuelOuvert = null;
        }
        else
        {
            // Sinon, on ferme l'éventuel autre panneau ouvert ailleurs dans la salle
            if (panneauActuelOuvert != null && panneauActuelOuvert != panneauInfo)
            {
                panneauActuelOuvert.SetActive(false);
            }

            // Et on affiche celui-ci
            panneauInfo.SetActive(true);
            panneauActuelOuvert = panneauInfo;
        }
    }
}