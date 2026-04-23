using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class FanController : MonoBehaviour
{
    [Header("Components")]
    [Tooltip("모든 애니메이터(부모/자식)를 여기에 넣으세요. 비워두면 자동으로 찾습니다.")]
    [SerializeField] private Animator[] animators;
    [SerializeField] private Button fanButton;
    [SerializeField] private AudioSource audioSource;

    [Header("Audio")]
    [SerializeField] private AudioClip toggleSound; // 버튼 조작 소리

    [Header("Settings")]
    [SerializeField] private bool isOn = true;
    [SerializeField] private float responseDelay = 0.4f;

    private bool isOperating = false;

    private void Awake()
    {
        // 할당되지 않았다면 자신과 자식에 있는 모든 애니메이터를 가져옵니다.
        if (animators == null || animators.Length == 0)
        {
            animators = GetComponentsInChildren<Animator>();
        }
        
        if (fanButton == null) fanButton = GetComponent<Button>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        if (fanButton != null)
        {
            fanButton.onClick.AddListener(() => {
                // 효과음은 클릭 즉시 재생하여 피드백을 줍니다.
                if (audioSource != null && toggleSound != null)
                {
                    audioSource.PlayOneShot(toggleSound);
                }
                
                StartCoroutine(DelayedToggle());
                DeselectButton();
            });
        }

        // 초기 상태 적용
        ApplyFanState();
    }

    private IEnumerator DelayedToggle()
    {
        if (isOperating) yield break;

        isOperating = true;
        yield return new WaitForSeconds(responseDelay);
        
        isOn = !isOn;
        ApplyFanState();

        //Debug.Log($"Fan: {(isOn ? "On" : "Off")}");
        isOperating = false;
    }

    private void ApplyFanState()
    {
        if (animators == null) return;

        foreach (var anim in animators)
        {
            if (anim != null)
            {
                anim.speed = isOn ? 1f : 0f;
            }
        }
    }

    private void DeselectButton()
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }
}


