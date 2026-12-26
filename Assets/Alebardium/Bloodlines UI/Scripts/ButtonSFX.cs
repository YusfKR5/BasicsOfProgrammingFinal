using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace BloodlinesUI
{
    /// <summary>
    /// Component for playing button sound effects
    /// </summary>
    public class ButtonSFX : MonoBehaviour, IPointerEnterHandler, IPointerDownHandler, ISelectHandler, ISubmitHandler
    {
        [Header("Sound Effects")]
        [SerializeField] private AudioClip hoverSound;
        [SerializeField] private AudioClip clickSound;
        
        [Header("Settings")]
        [SerializeField] private bool playHoverSound = true;
        [SerializeField] private bool playClickSound = true;
        
        private Button button;
        
        private void Awake()
        {
            button = GetComponent<Button>();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            // mouse da seçsin, ses OnSelect'ten gelsin
            if (button != null && button.interactable)
                EventSystem.current.SetSelectedGameObject(gameObject);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (button != null && button.interactable) PlayClickSound();
        }

        /// <summary>
        /// Set hover sound
        /// </summary>
        /// <param name="clip">Audio clip</param>
        public void SetHoverSound(AudioClip clip)
        {
            hoverSound = clip;
        }
        
        /// <summary>
        /// Set click sound
        /// </summary>
        /// <param name="clip">Audio clip</param>
        public void SetClickSound(AudioClip clip)
        {
            clickSound = clip;
        }
        
        /// <summary>
        /// Enable/disable hover sound
        /// </summary>
        /// <param name="enabled">Enable sound</param>
        public void SetHoverSoundEnabled(bool enabled)
        {
            playHoverSound = enabled;
        }
        
        /// <summary>
        /// Enable/disable click sound
        /// </summary>
        /// <param name="enabled">Enable sound</param>
        public void SetClickSoundEnabled(bool enabled)
        {
            playClickSound = enabled;
        }
        
        /// <summary>
        /// Force play hover sound
        /// </summary>
        public void PlayHoverSound()
        {
            if (playHoverSound && hoverSound != null)
            {
                if (SoundManager.Instance != null && SoundManager.Instance.IsSoundEnabled())
                {
                    SoundManager.Instance.PlayHoverSound(hoverSound);
                }
            }
        }
        
        /// <summary>
        /// Force play click sound
        /// </summary>
        public void PlayClickSound()
        {
            if (playClickSound && clickSound != null)
            {
                if (SoundManager.Instance != null && SoundManager.Instance.IsSoundEnabled())
                {
                    SoundManager.Instance.PlayClickSound(clickSound);
                }
            }
        }

        public void OnSelect(BaseEventData eventData)
        {
            if (button != null && button.interactable) PlayHoverSound();
        }

        public void OnSubmit(BaseEventData eventData)
        {
            if (button != null && button.interactable) PlayClickSound();
        }
    }
}
