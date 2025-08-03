using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Video;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine.UI;
using TMPro;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;
using UnityEngine.EventSystems;
using System;
using System.Threading.Tasks;
using static Pyro.CrossPromoConfigurationManager;
using UnityEngine.Events;

namespace Pyro
{
    [RequireComponent(typeof(VideoPlayer))]
    public class CrossPromoVideoManager : MonoBehaviour
    {
        [SerializeField] Button _openButton;
        [SerializeField] Button _closeButton;
        [SerializeField] Button _muteButton;

        [SerializeField] Sprite _unmuteSprite;
        [SerializeField] Sprite _muteSprite;

        [SerializeField] RawImage _imageRenderer;

        [SerializeField] TMP_Text _secondsLabel;
        [SerializeField] TMP_Text _titleLabel;
        [SerializeField] TMP_Text _openButtonLabel;

        [SerializeField] Transform _crossAdPanel;
        [SerializeField] Transform _overlay;

        public bool IsReady { get { return _isReady; } }

        private Dictionary<string, string> _localPaths = new Dictionary<string, string>();

        private VideoPlayer _videoPlayer;

        private Coroutine _closeButtonCoroutine;
        private Coroutine _overlayButtonCoroutine;

        private bool _isReady;
        private bool _isMute;
        private float _gameTimeScale;

        private void Awake()
        {
            _closeButtonCoroutine = null;
            _overlayButtonCoroutine = null;
            _videoPlayer = GetComponent<VideoPlayer>();

            _gameTimeScale = Time.timeScale;
            _isReady = false;
            _isMute = false;
        }

        private void Start()
        {
            _videoPlayer.errorReceived += OnVideoError;
            _videoPlayer.prepareCompleted += OnPrepareCompleted;

            ResizeRenderTexture(Screen.width, Screen.height);

            _overlay.GetComponent<Animator>().updateMode = AnimatorUpdateMode.UnscaledTime;

            _muteButton.onClick.AddListener(() =>
            {
                if (_isMute)
                {
                    _muteButton.image.sprite = _muteSprite;
                    _videoPlayer.SetDirectAudioMute(0, false);
                    _isMute = false;
                }
                else
                {
                    _muteButton.image.sprite = _unmuteSprite;
                    _videoPlayer.SetDirectAudioMute(0, true);
                    _isMute = true;
                }
            });
        }

        public IEnumerator Initialize(Dictionary<string, string> VideosUrls)
        {
            yield return StartCoroutine(DownloadVideos(VideosUrls));
        }

        public void PlayVideo(string id, PromoConfiguration videoInfo, UnityAction onClose)
        {
            _gameTimeScale = Time.timeScale;
            Time.timeScale = 0;

            InitializeAdUI(videoInfo.Title, videoInfo.ButtonText, videoInfo.RedirectUrl, videoInfo.TrackingUrl, onClose);

            _videoPlayer.url = _localPaths[id]; // Set the local file path to the VideoPlayer
            ClearRenderTexture(_videoPlayer.targetTexture);
            _videoPlayer.Prepare();

            _overlayButtonCoroutine = StartCoroutine(ShowOverlay(videoInfo.OverlayShowDelayInSeconds));
            _closeButtonCoroutine = StartCoroutine(ShowCloseButton(videoInfo.CloseShowDelayInSeconds));
        }

        private void ResizeRenderTexture(int width, int height)
        {
            RenderTexture currentTexture = _videoPlayer.targetTexture;

            if (currentTexture != null)
                currentTexture.Release();

            RenderTexture newTexture = new RenderTexture(width, height, 16); 
            newTexture.Create();

            _videoPlayer.targetTexture = newTexture;
            _imageRenderer.texture = newTexture;
        }

        private void InitializeAdUI(string title, string buttonText, string redirectUrl, string TrackingUrl, UnityAction onClose)
        {
            _openButton.onClick.RemoveAllListeners();
            _closeButton.onClick.RemoveAllListeners();

            AddOpenButtonEvents(redirectUrl, TrackingUrl);

            _closeButton.onClick.AddListener(() =>
            {
                _videoPlayer.Stop();

                Time.timeScale = _gameTimeScale;

                onClose?.Invoke();
                CrossPromoManager.Instance.AdCloseCallback?.Invoke();

                _overlay.gameObject.SetActive(false);
                _crossAdPanel.gameObject.SetActive(false);

                ClearCoroutines();
            });

            _openButtonLabel.color = _openButton.colors.normalColor;

            _titleLabel.SetText(title);
            _openButtonLabel.SetText(buttonText);

            _secondsLabel.gameObject.SetActive(true);
            _closeButton.gameObject.SetActive(false);
            _overlay.gameObject.SetActive(false);
            _crossAdPanel.gameObject.SetActive(true);
        }

        private void OnPrepareCompleted(VideoPlayer source)
        {
            Debug.Log("Video is prepared and ready to play.");
            _videoPlayer.Play();
        }

        private void OnVideoError(VideoPlayer source, string message)
        {
            Debug.LogError($"VideoPlayer error: {message}");

            _overlay.gameObject.SetActive(false);
            _crossAdPanel.gameObject.SetActive(false);

            CrossPromoManager.Instance.OnPlayErrorCallback?.Invoke(message);
        }

        private void ClearRenderTexture(RenderTexture renderTexture)
        {
            if (renderTexture == null) return;

            // Set the RenderTexture as active
            RenderTexture activeRT = RenderTexture.active;
            RenderTexture.active = renderTexture;

            // Clear the texture with a solid color
            GL.Clear(true, true, Color.black);

            // Restore the previously active RenderTexture
            RenderTexture.active = activeRT;
        }

        private void ClearCoroutines()
        {
            if (_closeButtonCoroutine != null)
                StopCoroutine(_closeButtonCoroutine);

            if (_overlayButtonCoroutine != null)
                StopCoroutine(_overlayButtonCoroutine);

            _closeButtonCoroutine = null;
            _overlayButtonCoroutine = null;
        }

        private void AddOpenButtonEvents(string redirectUrl, string TrackingUrl)
        {
            // Add the EventTrigger component if not already present
            EventTrigger eventTrigger = _openButton.gameObject.GetComponent<EventTrigger>();
            if (eventTrigger == null)
            {
                eventTrigger = _openButton.gameObject.AddComponent<EventTrigger>();
            }

            // Create PointerUp event entry
            EventTrigger.Entry pointerEnter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            EventTrigger.Entry pointerExit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };

            // Add a callback to the PointerUp event
            pointerEnter.callback.AddListener((data) => { _openButtonLabel.color = _openButton.colors.highlightedColor; });
            pointerExit.callback.AddListener((data) => { _openButtonLabel.color = _openButton.colors.normalColor; });

            // Add the entry to the EventTrigger
            eventTrigger.triggers.Add(pointerEnter);
            eventTrigger.triggers.Add(pointerExit);

            _openButton.onClick.AddListener(() =>
            {
                Application.OpenURL(redirectUrl);
                StartCoroutine(SendRequest(TrackingUrl));
                CrossPromoManager.Instance.AdClickCallback?.Invoke();
            });
        }
        IEnumerator SendRequest(string trackingUrl)
        {
            using (UnityWebRequest www = UnityWebRequest.Get(trackingUrl))
            {
                www.redirectLimit = 0;

                // Можно поставить метод HEAD, если GET возвращает слишком большой ответ
                // UnityWebRequest.Head(trackingUrl);

                //www.SetRequestHeader("User-Agent", "UnityPlayer"); // можно кастомный user-agent

                yield return www.SendWebRequest();

                if (www.result == UnityWebRequest.Result.Success)
                {
                    Debug.Log("Tracking request sent successfully.");
                }
                else
                {
                    Debug.LogWarning("Tracking request failed: " + www.error);
                }
            }
        }
        IEnumerator ShowOverlay(int seconds)
        {
            float elapsedTime = 0f;

            while (elapsedTime < (float)seconds)
            {
                elapsedTime += Time.unscaledDeltaTime;
                yield return null; // Wait for the next frame
            }

            _overlay.gameObject.SetActive(true);
        }

        IEnumerator ShowCloseButton(int seconds)
        {
            _secondsLabel.SetText(seconds.ToString());

            float elapsedTime = 0f;
            while (elapsedTime < (float)seconds)
            {
                elapsedTime += Time.unscaledDeltaTime;
                int elapsedSeconds = Convert.ToInt32(Mathf.Round(elapsedTime));
                int displayTime = seconds - elapsedSeconds;
                _secondsLabel.SetText(displayTime.ToString());
                yield return null; // Wait for the next frame
            }

            _secondsLabel.gameObject.SetActive(false);
            _closeButton.gameObject.SetActive(true);

            ClearCoroutines();
        }

        IEnumerator DownloadVideos(Dictionary<string, string> VideosUrls)
        {
            foreach (var video in VideosUrls)
            {
                yield return StartCoroutine(DownloadVideo(video.Key, video.Value));
            }

            _isReady = true;
            CrossPromoManager.Instance.OnAdsLoadedCallback?.Invoke();
        }

        IEnumerator DownloadVideo(string id, string url)
        {
            string localPath = Path.Combine(Application.persistentDataPath, id);

            if (!File.Exists(localPath))
            {
                UnityWebRequest request = UnityWebRequest.Get(url);
                Debug.Log($"Downloading {id}...");
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    File.WriteAllBytes(localPath, request.downloadHandler.data);
                    Debug.Log($"Downloaded and saved {id} to {localPath}");
                }
                else
                {
                    Debug.LogError($"Failed to download {id}: {request.error}");
                }
            }
            else
            {
                Debug.Log($"{id} already exists locally.");
            }

            _localPaths.Add(id, localPath); // Add to local paths list
        }
    }
}
