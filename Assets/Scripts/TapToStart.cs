using UnityEngine;
using UnityEngine.EventSystems;

public class TapToStart : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Animator scoreTextAnimator;
    [SerializeField] private string scoreTextStateName = "score";

    private void Awake()
    {
        scoreTextAnimator.enabled = true;
        scoreTextAnimator.Play(scoreTextStateName, 0, 0f);
        scoreTextAnimator.Update(0f);
        scoreTextAnimator.enabled = false;
    }

    private void Start()
    {
        if (GameManager.SkipMainMenu)
        {
            GameManager.SkipMainMenu = false;
            Begin();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Begin();
    }

    private void Begin()
    {
        GameManager.Instance.StartGame();

        scoreTextAnimator.enabled = true;
        scoreTextAnimator.Play(scoreTextStateName, 0, 0f);

        gameObject.SetActive(false);
    }
}
