using System.Collections;
using DG.Tweening;
using Main.Games;
using Main.Hub;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.InputSystem;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Main.App
{
    public sealed class GlobalService : MonoBehaviour
    {
        [SerializeField] private RectTransform _screenLayer;
        [SerializeField] private HubScreen _hubPrefab;
        [SerializeField] private TransitionOverlay _overlay;

        private HubScreen _hub;
        private MiniGameRoot _game;
        private AsyncOperationHandle<GameObject> _handle;
        private bool _busy;

        private AppScreen Current => _game ? _game : _hub;

        private void Awake()
        {
            _hub = Spawn(_hubPrefab);
            _hub.GameSelected += entry => StartCoroutine(OpenGame(entry));
            _hub.CloseRequested += Application.Quit;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (!_busy && keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
                Current.Back();
        }

        private void OnDestroy() => Release();

        private IEnumerator OpenGame(GameEntry entry)
        {
            if (_busy || entry.Prefab == null || !entry.Prefab.RuntimeKeyIsValid())
                yield break;
            _busy = true;
            yield return _overlay.Show().WaitForCompletion();

            _handle = Addressables.LoadAssetAsync<GameObject>(entry.Prefab);
            while (!_handle.IsDone)
            {
                _overlay.SetProgress(_handle.PercentComplete);
                yield return null;
            }
            _overlay.SetProgress(1f);

            MiniGameRoot prefab = _handle.Status == AsyncOperationStatus.Succeeded ? _handle.Result.GetComponent<MiniGameRoot>() : null;
            if (prefab)
            {
                _game = Spawn(prefab);
                _game.CloseRequested += () => StartCoroutine(CloseGame());
                _hub.gameObject.SetActive(false);
            }
            else
            {
                Debug.LogError($"Failed to load game {entry.Prefab.RuntimeKey}");
                Release();
            }

            yield return _overlay.Hide().WaitForCompletion();
            _busy = false;
        }

        private IEnumerator CloseGame()
        {
            if (_busy)
                yield break;
            _busy = true;
            yield return _overlay.Show().WaitForCompletion();

            Destroy(_game.gameObject);
            _game = null;
            Release();
            _hub.gameObject.SetActive(true);

            yield return _overlay.Hide().WaitForCompletion();
            _busy = false;
        }

        private T Spawn<T>(T prefab) where T : Component
        {
            T instance = Instantiate(prefab, _screenLayer);
            RectTransform rect = (RectTransform)instance.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return instance;
        }

        private void Release()
        {
            if (_handle.IsValid())
                Addressables.Release(_handle);
            _handle = default;
        }
    }
}
