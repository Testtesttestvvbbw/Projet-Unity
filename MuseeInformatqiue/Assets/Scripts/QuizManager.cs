using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuizManager : MonoBehaviour
{
    // Structure pour pouvoir modifier facilement les questions dans l'Inspector
    [System.Serializable]
    public class Question
    {
        [TextArea(2, 4)]
        public string enonce;
        public string[] reponses = new string[3];
        [Tooltip("0 = Bouton A, 1 = Bouton B, 2 = Bouton C")]
        public int indexBonneReponse;
    }

    [Header("Question du quiz")]
    public Question[] questions;

    [Header("Eléments de l'interface (UI)")]
    public TextMeshProUGUI texteQuestion;
    public TextMeshProUGUI texteFeedback;
    public Button[] boutonReponses;     // Glisse Bouton_A, Bouton_B, Bouton_C
    public TextMeshProUGUI[] textesBoutons; // Glisse le texte (TMP) de chaque bouton
    public GameObject boutonRejouer;

    private int indexQuestionActuelle = 0;
    private int score = 0;
    private bool enAttente = false;

    void Start()
    {
        // Si aucune question n'a été remplie dans l'Inspector, on charge des questions par défaut
        if (questions == null || questions.Length == 0)
        {
            ChargerQuestionsParDefaut();
        }

        RecommencerQuiz();
    }

    public void RecommencerQuiz()
    {
        indexQuestionActuelle = 0;
        score = 0;
        enAttente = false;

        if (boutonRejouer != null) boutonRejouer.SetActive(false);
        if (texteFeedback != null) texteFeedback.text = "";

        // Réafficher les boutons de réponse
        foreach (Button b in boutonReponses)
        {
            b.gameObject.SetActive(true);
            b.interactable = true;
        }

        AfficherQuestion();
    }

    private void AfficherQuestion()
    {
        Question q = questions[indexQuestionActuelle];
        texteQuestion.text = $"Question {indexQuestionActuelle + 1}/{questions.Length}\n\n{q.enonce}";

        for (int i = 0; i < textesBoutons.Length; i++)
        {
            if (i < q.reponses.Length)
                textesBoutons[i].text = q.reponses[i];
        }
    }

    // A brancher sur le OnClick de chaque bouton (0 pour 1, 1 pour B, 2 pour C)
    public void Repondre(int indexChoisi)
    {
        if (enAttente) return;
        enAttente = true;

        Question q = questions[indexQuestionActuelle];

        // Bloquer les clics pendant 1,5 seconde pour lire le résultat
        foreach (Button b in boutonReponses) b.interactable = false;

        if (indexChoisi == q.indexBonneReponse)
        {
            score++;
            texteFeedback.text = "<color=#4CFF4C>Bonne réponse !</color>";
        }
        else
        {
            string bonne = q.reponses[q.indexBonneReponse];
            texteFeedback.text = $"<color=#FF5555>Mauvaise réponse.</color>\nC'était : {bonne}";
        }

        StartCoroutine(PasserALaSuite());
    }

    private IEnumerator PasserALaSuite()
    {
        yield return new WaitForSeconds(1.8f);

        texteFeedback.text = "";
        indexQuestionActuelle++;

        if (indexQuestionActuelle < questions.Length)
        {
            foreach (Button b in boutonReponses) b.interactable = true;
            AfficherQuestion();
        }
        else
        {
            AfficherScoreFinal();
        }

        enAttente = false;
    }

    private void AfficherScoreFinal()
    {
        foreach (Button b in boutonReponses) b.gameObject.SetActive(false);

        texteQuestion.text = $"Quiz terminé !\n\nTon score : {score} / {questions.Length}";
        if (boutonRejouer != null) boutonRejouer.SetActive(true);
    }

    private void ChargerQuestionsParDefaut()
    {
        questions = new Question[]
        {
            new Question
            {
                enonce = "Qu'est-ce qui a permis de réduire la taille des ordinateurs dans les années 1970 ?",
                reponses = new string[] { "Le microprocesseur", "La disquette", "La fibre optique" },
                indexBonneReponse = 0
            },
            new Question
            {
                enonce = "Quelle innovation des années 1980-90 a rendu les PC plus faciles à utiliser ? ",
                reponses = new string[] { "Les écrans tactiles", "La souris et les fenêtres", "La réalité virtuelle" },
                indexBonneReponse = 1
            },
            new Question
            {
                enonce = "Quel type d'écran a remplacé les lourds écrans cathodique (CRT) dans les années 2000 ?",
                reponses = new string[] { "Les écrans plats LCD", "Les écrans à tube vert", "Les hologrammes" },
                indexBonneReponse = 0
            },
            new Question
            {
                enonce = "Quel composant est essentiel dans un PC gamer moderne pour afficher des jeux 3D ou la VR ?",
                reponses = new string[] { "Le lecteur CD", "La carte graphique dédiée", "Le modem 56k" },
                indexBonneReponse = 1
            }
        };
    }
}
