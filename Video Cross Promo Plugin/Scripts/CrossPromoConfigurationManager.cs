using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using static Pyro.CrossPromoManager;

namespace Pyro
{
    public class CrossPromoConfigurationManager : MonoBehaviour
    {
        [Serializable]
        public enum VideoExtension
        {
            mp4,
            mov,
            webm,
            m4v,
            avi
        }

        [Serializable]
        public class PromosConfigurationInfo
        {
            [Tooltip("Chance value should be a float between 0 and 1.")]
            [Range(0f, 1f)]
            public float Weight;
            public List<PromoConfiguration> Videos;
        }

        [Serializable]
        public class PromoConfiguration
        {
            public string Title;
            public string ButtonText;
            public string FileName;
            public string VideoUrl;
            public string TrackingUrl;
            public string RedirectUrl;
            public int OverlayShowDelayInSeconds;
            public int CloseShowDelayInSeconds;
            public VideoExtension FileExtension;
            [Tooltip("Chance value should be a float between 0 and 1. The sum of all video chances should allways be 1.")]
            [Range(0f, 1f)]
            public float Weight;
            public List<string> AppPackageName;
        }

        [SerializeField]
        private PromosConfigurationInfo _configuration;

        public async Task<PromosConfigurationInfo> FetchRemoteConfigAsync()
        {
            int maxRetries = 5;
            float retryDelay = 1f;

            string configUrl = "https://pub-19355dda022e435390ced5e54c6fd9ef.r2.dev/ww2.json";

            if (configUrl == string.Empty)
                return _configuration;

            int attempt = 0;
            
            while (attempt < maxRetries)
            {
                attempt++;
                try
                {
                    using (UnityWebRequest request = UnityWebRequest.Get(configUrl))
                    {
                        // Send the request and await its completion
                        var operation = request.SendWebRequest();

                        while (!operation.isDone)
                            await Task.Yield();

                        if (request.result == UnityWebRequest.Result.ConnectionError ||
                            request.result == UnityWebRequest.Result.ProtocolError)
                        {
                            Debug.LogWarning($"Attempt {attempt} failed: {request.error}");

                            // Если это последняя попытка - возвращаем текущую конфигурацию
                            if (attempt >= maxRetries)
                            {
                                Debug.LogError($"All attempts failed. Last error: {request.error}");
                                return _configuration;
                            }

                            // Ждем перед следующей попыткой
                            await Task.Delay((int)(retryDelay * 1000));
                            continue;
                        }

                        string jsonResponse = request.downloadHandler.text;
                        Debug.Log($"Remote config fetched: {jsonResponse}");

                        // Deserialize the JSON response into the RemoteConfig object
                        _configuration = JsonUtility.FromJson<PromosConfigurationInfo>(jsonResponse);

                        List<PromoConfiguration> videosToRemove = new List<PromoConfiguration>();
                        foreach (var video in _configuration.Videos)
                        {
                            foreach (var packageName in video.AppPackageName)
                            {
                                if (AppChecker.CheckIfAppInstalled(packageName))
                                {
                                    videosToRemove.Add(video);
                                    break;
                                }
                            }
                        }

#if !UNITY_EDITOR && UNITY_ANDROID
                foreach (var video in videosToRemove) _configuration.Videos.Remove(video);
#endif
                        foreach (var video in _configuration.Videos) video.Weight = 1f / _configuration.Videos.Count;

                        return _configuration;
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"Attempt {attempt} failed with exception: {ex.Message}");
                    if (attempt >= maxRetries)
                    {
                        Debug.LogError($"All attempts failed. Last exception: {ex}");
                        return _configuration;
                    }

                    await Task.Delay((int)(retryDelay * 1000));
                }
            }

            using (UnityWebRequest request = UnityWebRequest.Get(configUrl))
            {
                // Send the request and await its completion
                var operation = request.SendWebRequest();

                while (!operation.isDone)
                    await Task.Yield();

                if (request.result == UnityWebRequest.Result.ConnectionError ||
                    request.result == UnityWebRequest.Result.ProtocolError)
                {
                    Debug.LogError($"Error fetching remote config: {request.error}");
                    return _configuration;
                }

                string jsonResponse = request.downloadHandler.text;
                Debug.Log($"Remote config fetched: {jsonResponse}");

                // Deserialize the JSON response into the RemoteConfig object
                _configuration = JsonUtility.FromJson<PromosConfigurationInfo>(jsonResponse);

                List<PromoConfiguration> videosToRemove = new List<PromoConfiguration>();
                foreach (var video in _configuration.Videos)
                {
                    foreach (var packageName in video.AppPackageName)
                    {
                        if (AppChecker.CheckIfAppInstalled(packageName))
                        {
                            videosToRemove.Add(video);
                            break;
                        }
                    }
                }

#if !UNITY_EDITOR && UNITY_ANDROID
                foreach (var video in videosToRemove) _configuration.Videos.Remove(video);
#endif
                foreach (var video in _configuration.Videos) video.Weight = 1f / _configuration.Videos.Count;

                return _configuration;
            }
        }
    }
}
