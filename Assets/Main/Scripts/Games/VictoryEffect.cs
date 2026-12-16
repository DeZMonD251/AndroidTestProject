using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Main.Games
{
    public sealed class VictoryEffect : MonoBehaviour
    {
        [SerializeField] private GameObject _trophy;
        [SerializeField] private Image[] _particles;
        [SerializeField] private Color[] _colors = { Color.white };
        [SerializeField] private float _radius = 520f;
        [SerializeField] private float _duration = 1.4f;
        [SerializeField] private float _maxDelay = 0.3f;
        [SerializeField] private Vector2 _sizeRange = new(24f, 72f);

        private void OnDisable() => Stop();

        public void Play(bool won)
        {
            Stop();
            if (_trophy)
                _trophy.SetActive(won);
            if (!won)
                return;
            foreach (Image particle in _particles)
                Launch(particle);
        }

        private void Launch(Image particle)
        {
            RectTransform rect = particle.rectTransform;
            particle.gameObject.SetActive(true);
            particle.color = _colors[Random.Range(0, _colors.Length)];
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.one * Random.Range(_sizeRange.x, _sizeRange.y);
            Vector2 target = Random.insideUnitCircle.normalized * Random.Range(_radius * 0.4f, _radius);
            float delay = Random.Range(0f, _maxDelay);
            rect.DOAnchorPos(target, _duration).SetDelay(delay).SetEase(Ease.OutCubic);
            particle.DOFade(0f, _duration).SetDelay(delay).SetEase(Ease.InQuad)
                .OnComplete(() => particle.gameObject.SetActive(false));
        }

        private void Stop()
        {
            foreach (Image particle in _particles)
            {
                particle.rectTransform.DOKill();
                particle.DOKill();
                particle.gameObject.SetActive(false);
            }
        }
    }
}
