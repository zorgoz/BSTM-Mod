using System;
using HarmonyLib;
using HMUI;
using TMPro;
using UnityEngine;

namespace BeatTime
{
    internal sealed class BeatTimeClockUi
    {
        private const string ClockName = "BeatTime.Clock";
        private readonly Transform _parent;
        private readonly TMP_Text _template;
        private readonly bool _matchTemplateFontSize;
        private GameObject _clockObject;

        internal BeatTimeClockUi(NavigationController navigation)
        {
            _parent = navigation.transform;
            _template = FindTextTemplate(navigation);
            _matchTemplateFontSize = false;
        }

        internal BeatTimeClockUi(Transform parent, TMP_Text template, bool matchTemplateFontSize = false)
        {
            _parent = parent;
            _template = template;
            _matchTemplateFontSize = matchTemplateFontSize;
        }

        internal void Attach()
        {
            var existing = _parent.Find(ClockName);
            if (existing != null)
                UnityEngine.Object.Destroy(existing.gameObject);

            if (_template == null)
                throw new InvalidOperationException("The target screen has no TextMeshPro template.");

            _clockObject = UnityEngine.Object.Instantiate(_template.gameObject, _parent, false);
            _clockObject.name = ClockName;
            DisableLocalization(_clockObject, "BGLib.Polyglot.LocalizedTextMeshProUGUI");
            DisableLocalization(_clockObject, "BGLib.Polyglot.LocalizedTextMeshPro");

            var rect = _clockObject.transform as RectTransform;
            var text = _clockObject.GetComponent<TMP_Text>();
            if (rect == null || text == null)
            {
                Dispose();
                throw new InvalidOperationException("The native text template is missing RectTransform or TMP_Text.");
            }

            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 14f);
            rect.sizeDelta = new Vector2(96f, 20f);
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.raycastTarget = false;
            if (!_matchTemplateFontSize)
                text.fontSize = 18f;
            text.richText = false;
            var color = text.color;
            color.a = 0.65f;
            text.color = color;
            text.text = BeatTimeSelectionPolicy.FormatClock(DateTime.Now);

            var ticker = _clockObject.AddComponent<BeatTimeClockTicker>();
            ticker.Initialize(text);
            _clockObject.transform.SetAsLastSibling();
        }

        internal void SetVisible(bool visible)
        {
            if (_clockObject != null)
                _clockObject.SetActive(visible);
        }

        internal void Dispose()
        {
            if (_clockObject != null)
                UnityEngine.Object.Destroy(_clockObject);
            _clockObject = null;
        }

        private static TMP_Text FindTextTemplate(NavigationController navigation)
        {
            var missionNavigation = navigation as MissionSelectionNavigationController;
            if (missionNavigation != null)
            {
                var missionDetail = Read<MissionLevelDetailViewController>(
                    missionNavigation, typeof(MissionSelectionNavigationController),
                    "_missionLevelDetailViewController");
                var missionButton = Read<UnityEngine.UI.Button>(
                    missionDetail, typeof(MissionLevelDetailViewController), "_playButton");
                var missionText = missionButton?.GetComponentInChildren<TMP_Text>(true);
                if (missionText != null)
                    return missionText;
            }

            var collection = Read<LevelCollectionNavigationController>(
                navigation, typeof(LevelSelectionNavigationController),
                "_levelCollectionNavigationController");
            var detailController = Read<StandardLevelDetailViewController>(
                collection, typeof(LevelCollectionNavigationController),
                "_levelDetailViewController");
            var detailView = Read<StandardLevelDetailView>(
                detailController, typeof(StandardLevelDetailViewController),
                "_standardLevelDetailView");
            var nativeText = detailView?.actionButton?.GetComponentInChildren<TMP_Text>(true);
            if (nativeText != null)
                return nativeText;

            foreach (var text in navigation.GetComponentsInChildren<TMP_Text>(true))
            {
                if (text != null)
                    return text;
            }
            return null;
        }

        private static T Read<T>(object instance, Type declaringType, string fieldName) where T : class
        {
            if (instance == null)
                return null;
            var field = AccessTools.Field(declaringType, fieldName);
            if (field == null)
                throw new MissingFieldException(declaringType.FullName, fieldName);
            return field.GetValue(instance) as T;
        }

        private static void DisableLocalization(GameObject target, string typeName)
        {
            var type = AccessTools.TypeByName(typeName);
            if (type == null)
                return;
            foreach (var component in target.GetComponentsInChildren(type, true))
            {
                if (component is Behaviour behaviour)
                    behaviour.enabled = false;
            }
        }
    }

    internal sealed class BeatTimeClockTicker : MonoBehaviour
    {
        private TMP_Text _text;
        private int _lastSecond = -1;

        internal void Initialize(TMP_Text text)
        {
            _text = text;
            Refresh(true);
        }

        private void Update()
        {
            Refresh(false);
        }

        private void Refresh(bool force)
        {
            if (_text == null)
                return;
            var now = DateTime.Now;
            var second = now.Hour * 3600 + now.Minute * 60 + now.Second;
            if (!force && second == _lastSecond)
                return;
            _lastSecond = second;
            _text.text = BeatTimeSelectionPolicy.FormatClock(now);
        }
    }
}
