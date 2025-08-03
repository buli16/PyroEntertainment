using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using static Pyro.CrossPromoConfigurationManager;
using Random = UnityEngine.Random;

namespace Pyro
{
    [RequireComponent(
        typeof(CrossPromoVideoManager),
        typeof(CrossPromoConfigurationManager),
        typeof(Canvas)
    )]
    public class CrossPromoManager : MonoBehaviour
    {
        public bool IsReady { get { return _videoManager.IsReady; } }

        public Action NoFillCallback { get { return _noFillCallback; } set { _noFillCallback = value; } }
        public Action AdClickCallback { get { return _adClickCallback; } set { _adClickCallback = value; } }
        public Action OnAdsLoadedCallback { get { return _onAdsLoadedCallback; } set { _onAdsLoadedCallback = value; } }
        public Action AdCloseCallback { get { return _adCloseCallback; } set { _adCloseCallback = value; } }
        public Action<string> OnPlayErrorCallback { get { return _onPlayErrorCallback; } set { _onPlayErrorCallback = value; } }

        private Action _noFillCallback;
        private Action<string> _onPlayErrorCallback;
        private Action _onAdsLoadedCallback;
        private Action _adClickCallback;
        private Action _adCloseCallback;

        public static CrossPromoManager Instance { get; private set; }

        private PromosConfigurationInfo _crossPromoConfig;

        private CrossPromoVideoManager _videoManager;
        private CrossPromoConfigurationManager _configurationManager;
        private Canvas _canvas;
        public bool IsCrossPromoReady() => _crossPromoConfig.Videos.Count > 0;
        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public IEnumerator LoadPyro()
        {
            _videoManager = GetComponent<CrossPromoVideoManager>();
            _configurationManager = GetComponent<CrossPromoConfigurationManager>();
            _canvas = GetComponent<Canvas>();

            _canvas.sortingOrder = Int16.MaxValue;

            //_crossPromoConfig = await _configurationManager.FetchRemoteConfigAsync();
            Task<PromosConfigurationInfo> fetchTask = _configurationManager.FetchRemoteConfigAsync();

            while (!fetchTask.IsCompleted)
            {
                yield return null;
            }

            // Проверяем, не было ли ошибки
            if (fetchTask.IsFaulted)
            {
                Debug.LogError("Failed to fetch config: " + fetchTask.Exception);
                yield break;
            }

            _crossPromoConfig = fetchTask.Result;

            Dictionary<string, string> videosUrl = new Dictionary<string, string>();
            _crossPromoConfig.Videos.ForEach(v =>
            {
                string[] nameComponents = v.FileName.Split('.');
                if (nameComponents.Length > 0)
                {
                    string completeFileName = $"{nameComponents[0]}.{v.FileExtension.ToString()}";
                    videosUrl.Add(completeFileName, v.VideoUrl);
                }
            });

            yield return StartCoroutine(_videoManager.Initialize(videosUrl));
        }

        public void Show(UnityAction onClose = null)
        {
            float displayChance = Random.Range(0f, 1f);
            if (!_videoManager.IsReady || displayChance > _crossPromoConfig.Weight)
            {
                _noFillCallback?.Invoke();
                return;
            }
            else
            {
                float videoChance = Random.Range(0f, 1f);
                float comulativeChance = 0;
                foreach (var videoInfo in _crossPromoConfig.Videos)
                {
                    comulativeChance += videoInfo.Weight;
                    if (videoChance <= comulativeChance)
                    {
                        string[] nameComponents = videoInfo.FileName.Split('.');
                        if (nameComponents.Length > 0)
                        {
                            string completeFileName = $"{nameComponents[0]}.{videoInfo.FileExtension.ToString()}";

                            _videoManager.PlayVideo(completeFileName, videoInfo, onClose);
                            return;
                        }
                    }
                }

                _noFillCallback?.Invoke();
            }
        }
    }
}


