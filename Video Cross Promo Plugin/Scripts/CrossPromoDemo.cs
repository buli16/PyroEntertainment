using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Pyro
{
    public class CrossPromoDemo : MonoBehaviour
    {
        [SerializeField] Button _playButton;

        [SerializeField] TMP_Text _isReadyLabel;
        [SerializeField] TMP_Text _counterTextBox;

        // Start is called before the first frame update
        void Start()
        {
            _playButton.gameObject.SetActive(false);

            Pyro.CrossPromoManager.Instance.NoFillCallback = NoFill;
            Pyro.CrossPromoManager.Instance.OnAdsLoadedCallback = Loaded;
            Pyro.CrossPromoManager.Instance.OnPlayErrorCallback = Error;
            Pyro.CrossPromoManager.Instance.AdClickCallback = Click;
            Pyro.CrossPromoManager.Instance.AdCloseCallback = Close;

            _playButton.onClick.AddListener(() => {
                if (Pyro.CrossPromoManager.Instance.IsReady)
                {
                    _playButton.gameObject.SetActive(false);
                    Pyro.CrossPromoManager.Instance.Show();
                }
            });
        }

        private void Update()
        {
            _counterTextBox.SetText($"Play started {Time.time.ToString("0")} seconds ago.");
        }

        private void NoFill()
        {
            Debug.Log("No Fill");
            _playButton.gameObject.SetActive(true);
        }

        private void Click()
        {
            Debug.Log("Fill - Click");
            _playButton.gameObject.SetActive(true);
        }

        private void Close()
        {
            Debug.Log("Fill - Close");
            _playButton.gameObject.SetActive(true);
        }

        private void Error(string Error)
        {
            Debug.Log("Play - Error");
            _playButton.gameObject.SetActive(true);
        }

        private void Loaded()
        {
            _isReadyLabel.SetText("Plugin is ready!");
            Debug.Log("Video - Loaded");
            _playButton.gameObject.SetActive(true);
        }
    }
}

