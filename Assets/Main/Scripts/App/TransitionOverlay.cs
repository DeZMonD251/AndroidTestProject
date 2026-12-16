using DG.Tweening;
using UnityEngine;

namespace Main.App
{
    public sealed class TransitionOverlay : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private GameObject _progress;
        [SerializeField] private RectTransform _progressFill;
        [SerializeField] private float _fadeTime = 0.3f;

        private void Awake()
        {
            _group.alpha = 0f;
            _group.blocksRaycasts = false;
            _progress.SetActive(false);
        }

        private void OnDestroy() => _group.DOKill();

        public Tween Show()
        {
            _group.DOKill();
            _group.blocksRaycasts = true;
            return _group.DOFade(1f, _fadeTime).SetUpdate(true);
        }

        public Tween Hide()
        {
            _group.DOKill();
            return _group.DOFade(0f, _fadeTime)
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    _group.blocksRaycasts = false;
                    _progress.SetActive(false);
                });
        }

        public void SetProgress(float value)
        {
            _progress.SetActive(true);
            Vector2 max = _progressFill.anchorMax;
            max.x = Mathf.Clamp01(value);
            _progressFill.anchorMax = max;
        }
    }
}
