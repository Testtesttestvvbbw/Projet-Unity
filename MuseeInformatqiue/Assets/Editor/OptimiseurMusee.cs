using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using TMPro;

public class OptimiseurMusee : EditorWindow
{
    [MenuItem("Outils Musee/1. Tout optimiser sans casser les murs")]
    public static void OptimiserTout()
    {
        GameObject toutLeMusee = GameObject.Find("ToutLeMusee");
        if (toutLeMusee == null)
        {
            toutLeMusee = new GameObject("ToutLeMusee");
            Undo.RegisterCreatedObjectUndo(toutLeMusee, "Creer ToutLeMusee");
            toutLeMusee.transform.position = Vector3.zero;
            toutLeMusee.transform.rotation = Quaternion.identity;
            toutLeMusee.transform.localScale = Vector3.one;
        }

        // 1. Regrouper tout le decor (sans toucher au joueur VR ni a la lumiere)
        GameObject[] objetsRacine = SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (GameObject obj in objetsRacine)
        {
            if (obj == toutLeMusee) continue;

            string nom = obj.name.ToLower();
            bool estJoueurOuSysteme =
                nom.Contains("xr") ||
                nom.Contains("camera") ||
                nom.Contains("directional light") ||
                nom.Contains("global volume") ||
                nom.Contains("eventsystem") ||
                obj.GetComponentInChildren<Camera>() != null;

            if (!estJoueurOuSysteme)
            {
                Undo.SetTransformParent(obj.transform, toutLeMusee.transform, "Grouper le musee");
            }
        }

        // 2. Reduire la taille globale du musee a l'echelle humaine (0.65)
        if (toutLeMusee.transform.localScale.x > 0.95f)
        {
            Undo.RecordObject(toutLeMusee.transform, "Redimensionner le musee");
            toutLeMusee.transform.localScale = new Vector3(0.65f, 0.65f, 0.65f);
        }

        int nbCollidersAjoutes = 0;
        int nbObjetsStatic = 0;

        // 3. Ajouter les collisions (bancs, murs, meubles) et activer Static pour Meta Quest 2
        Transform[] tousLesEnfants = toutLeMusee.GetComponentsInChildren<Transform>(true);
        foreach (Transform enfant in tousLesEnfants)
        {
            if (enfant == toutLeMusee.transform) continue;

            GameObject go = enfant.gameObject;
            bool estAnimeOuInteractif =
                go.GetComponentInParent<Animator>() != null ||
                go.GetComponentInChildren<Animator>() != null ||
                go.GetComponentInParent<SkinnedMeshRenderer>() != null ||
                go.GetComponentInChildren<SkinnedMeshRenderer>() != null ||
                go.GetComponentInParent<VideoPlayer>() != null ||
                go.GetComponent<TMP_Text>() != null ||
                ContientScriptPersonnage(go);

            if (!estAnimeOuInteractif && go.GetComponent<MeshRenderer>() != null && go.GetComponent<Collider>() == null)
            {
                Undo.AddComponent<BoxCollider>(go);
                nbCollidersAjoutes++;
            }

            if (!estAnimeOuInteractif && !go.isStatic)
            {
                Undo.RecordObject(go, "Passer en Static");
                go.isStatic = true;
                nbObjetsStatic++;
            }
        }

        // 4. Ajouter un fond sombre derriere les textes 3D
        int nbTextesAmeliores = 0;
        TMP_Text[] textes = toutLeMusee.GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text txt in textes)
        {
            if (!string.IsNullOrWhiteSpace(txt.text) && !txt.text.Contains("<mark="))
            {
                Undo.RecordObject(txt, "Fond sombre texte");
                txt.text = "<mark=#000000B0>" + txt.text + "</mark>";
                nbTextesAmeliores++;
            }
        }

        EditorUtility.DisplayDialog(
            "Optimisation terminee !",
            "Vos murs sont restes intacts et le musee est optimise :\n\n" +
            "- Taille du musee reduite a 0.65 (echelle humaine)\n" +
            "- " + nbCollidersAjoutes + " collisions ajoutees (bancs, murs, meubles)\n" +
            "- " + nbTextesAmeliores + " textes 3D sur fond sombre\n" +
            "- " + nbObjetsStatic + " objets passes en Static pour Quest 2\n\n" +
            "Appuyez sur Ctrl + S pour sauvegarder.",
            "OK"
        );
    }

    [MenuItem("Outils Musee/2. Ajuster la taille du musee (curseur)")]
    public static void OuvrirReglageTaille()
    {
        GetWindow<OptimiseurMusee>("Taille du Musee");
    }

    [MenuItem("Outils Musee/3. Coller 2 groupes de murs selectionnes")]
    public static void CollerDeuxMurs()
    {
        if (Selection.gameObjects.Length != 2)
        {
            EditorUtility.DisplayDialog(
                "Selectionnez 2 murs",
                "Dans la Hierarchy, cliquez sur le 1er mur (ex: Mur4), maintenez Ctrl et cliquez sur le 2e mur (ex: Mur4 (2)), puis relancez ce bouton.",
                "OK"
            );
            return;
        }

        GameObject murFixe = Selection.gameObjects[0];
        GameObject murADeplacer = Selection.gameObjects[1];

        if (!CalculerLimitesGlobales(murFixe, out Bounds b1) || !CalculerLimitesGlobales(murADeplacer, out Bounds b2))
            return;

        float distDroite = Mathf.Abs(b1.max.x - b2.min.x);
        float distGauche = Mathf.Abs(b1.min.x - b2.max.x);
        float distAvant = Mathf.Abs(b1.max.z - b2.min.z);
        float distArriere = Mathf.Abs(b1.min.z - b2.max.z);

        float minDist = Mathf.Min(Mathf.Min(distDroite, distGauche), Mathf.Min(distAvant, distArriere));
        Vector3 decalage = Vector3.zero;

        if (Mathf.Approximately(minDist, distDroite)) decalage.x = b1.max.x - b2.min.x;
        else if (Mathf.Approximately(minDist, distGauche)) decalage.x = b1.min.x - b2.max.x;
        else if (Mathf.Approximately(minDist, distAvant)) decalage.z = b1.max.z - b2.min.z;
        else decalage.z = b1.min.z - b2.max.z;

        Undo.RecordObject(murADeplacer.transform, "Coller groupe mur");
        murADeplacer.transform.position += decalage;
    }

    private static bool CalculerLimitesGlobales(GameObject racine, out Bounds limites)
    {
        Renderer[] renderers = racine.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
        {
            limites = new Bounds();
            return false;
        }

        limites = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
        {
            limites.Encapsulate(renderers[i].bounds);
        }
        return true;
    }

    private void OnGUI()
    {
        GameObject toutLeMusee = GameObject.Find("ToutLeMusee");
        if (toutLeMusee == null)
        {
            GUILayout.Label("Cliquez d'abord sur '1. Tout optimiser sans casser les murs'.", EditorStyles.wordWrappedLabel);
            return;
        }

        GUILayout.Space(10);
        GUILayout.Label("Taille actuelle du musee : " + toutLeMusee.transform.localScale.x.ToString("F2"), EditorStyles.boldLabel);
        GUILayout.Space(10);

        float nouvelleTaille = EditorGUILayout.Slider("Echelle", toutLeMusee.transform.localScale.x, 0.3f, 1.2f);
        if (!Mathf.Approximately(nouvelleTaille, toutLeMusee.transform.localScale.x))
        {
            Undo.RecordObject(toutLeMusee.transform, "Changer taille musee");
            toutLeMusee.transform.localScale = new Vector3(nouvelleTaille, nouvelleTaille, nouvelleTaille);
        }
    }

    private static bool ContientScriptPersonnage(GameObject go)
    {
        MonoBehaviour[] scripts = go.GetComponentsInParent<MonoBehaviour>(true);
        foreach (MonoBehaviour s in scripts)
        {
            if (s != null && s.GetType().Name.ToLower().Contains("taper"))
                return true;
        }
        return false;
    }
}
