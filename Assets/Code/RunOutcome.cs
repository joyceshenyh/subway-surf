using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(RunnerController))]
public class RunOutcome : MonoBehaviour
{
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    private RunnerController runner;
    private Animator characterAnimator;
    private bool runEnded;

    private void Start()
    {
        runner = GetComponent<RunnerController>();
        characterAnimator = GetComponentInChildren<Animator>();

        winPanel.SetActive(false);
        losePanel.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            RestartLevel();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Finish"))
            EndRun(true);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.collider.CompareTag("Obstacle"))
            EndRun(false);
    }

    private void EndRun(bool won)
    {
        if (runEnded)
            return;

        runEnded = true;
        runner.enabled = false;

        if (characterAnimator != null)
            characterAnimator.enabled = false;

        winPanel.SetActive(won);
        losePanel.SetActive(!won);
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}