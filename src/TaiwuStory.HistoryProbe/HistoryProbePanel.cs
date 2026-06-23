using System;
using Game.Views.CharacterMenu;
using UnityEngine;

namespace TaiwuStory.HistoryProbe
{
    internal sealed class HistoryProbePanel : MonoBehaviour
    {
        private const int RangeWindowId = 774021;
        private const int StoryWindowId = 774022;
        private const int SettingsWindowId = 774023;
        private ViewCharacterMenuLifeRecords _view;
        private StoryGenerationManager _manager;
        private ModSettingsStore _settingsStore;
        private int _characterId;
        private bool _showRange;
        private bool _showStory;
        private bool _showSettings;
        private bool _allHistory = true;
        private bool _awaitingStory;
        private string _yearsBack = "10";
        private string _status = string.Empty;
        private string _apiKey = string.Empty;
        private string _modelId = string.Empty;
        private SavedStory _story;
        private Vector2 _storyScroll;
        private GUIStyle _storyTitleStyle;
        private GUIStyle _storyMetaStyle;
        private GUIStyle _storyBodyStyle;
        private GUIStyle _storyBoxStyle;
        private GUIStyle _storyFooterStyle;
        private GUIStyle _statusStyle;
        private Texture2D _modalBackdropTexture;
        private Texture2D _readerBackgroundTexture;
        private Texture2D _readerBodyTexture;
        private Texture2D _readerAccentTexture;
        private Rect _rangeRect = new Rect(0, 0, 390, 250);
        private Rect _storyRect = new Rect(0, 0, 1180, 780);
        private Rect _settingsRect = new Rect(0, 0, 520, 260);

        internal void Attach(ViewCharacterMenuLifeRecords view, StoryGenerationManager manager, ModSettingsStore settingsStore)
        { _view = view; _manager = manager; _settingsStore = settingsStore; }

        internal void SetCharacter(int characterId)
        {
            _characterId = characterId;
            _status = string.Empty;
            _story = null;
            CloseWindows();
        }

        internal void CloseWindows()
        { _showRange = false; _showStory = false; _showSettings = false; }

        private void OnGUI()
        {
            if (_view == null || !_view.isActiveAndEnabled || _manager == null) return;

            if (GUI.Button(new Rect(Screen.width - 205, 105, 165, 34), "Story")) OpenStoryOrRange();
            if (GUI.Button(new Rect(Screen.width - 205, 145, 165, 30), "OpenRouter Settings")) OpenSettings();

            StoryGenerationStatus generation = _manager.Status;
            if (generation.IsActive)
                GUI.Box(new Rect(Screen.width - 365, 182, 325, 52), generation.Phase + "\n" + generation.CharacterName);
            else if (_awaitingStory && generation.ArchiveId >= 0 && generation.CharacterId == _characterId)
            {
                _awaitingStory = false;
                if (!string.IsNullOrEmpty(generation.Error)) _status = generation.Error;
                else
                {
                    try
                    {
                        if (TaiwuArchiveIdentity.GetCurrentArchiveId() == generation.ArchiveId) TryOpenSaved(generation.ArchiveId);
                        else _status = "Story saved under its originating archive slot.";
                    }
                    catch (Exception ex) { _status = "Story saved, but could not reopen it: " + ex.Message; }
                }
            }

            if (HasOpenModal()) DrawModalBackdrop();
            if (!string.IsNullOrEmpty(_status)) DrawStatus();
            if (_showRange) _rangeRect = GUI.ModalWindow(RangeWindowId, Center(_rangeRect), DrawRange, "Generate character story");
            else if (_showStory) _storyRect = GUI.ModalWindow(StoryWindowId, CenterLarge(_storyRect), DrawStory, "Character story");
            else if (_showSettings) _settingsRect = GUI.ModalWindow(SettingsWindowId, Center(_settingsRect), DrawSettings, "OpenRouter settings");
        }

        private void OpenStoryOrRange()
        {
            _status = string.Empty;
            try
            {
                int archiveId = TaiwuArchiveIdentity.GetCurrentArchiveId();
                if (!TryOpenSaved(archiveId)) ShowRange();
            }
            catch (Exception ex) { _status = "Could not identify the current archive: " + ex.Message; }
        }

        private bool TryOpenSaved(int archiveId)
        {
            if (!_manager.TryLoadSaved(archiveId, _characterId, out _story)) return false;
            _storyScroll = Vector2.zero;
            ShowStory();
            return true;
        }

        private void OpenSettings()
        {
            try
            {
                OpenRouterSettings settings = _settingsStore.Load();
                _apiKey = settings.ApiKey;
                _modelId = settings.ModelId;
                ShowSettings();
            }
            catch (Exception ex)
            {
                CloseWindows();
                _status = "Could not open OpenRouter settings: " + DescribeException(ex);
            }
        }

        private void DrawRange(int id)
        {
            GUI.Label(new Rect(20, 38, 350, 24), "Use all recorded history or a recent game-year window.");
            _allHistory = GUI.Toggle(new Rect(20, 76, 180, 25), _allHistory, "All history");
            bool recent = GUI.Toggle(new Rect(20, 110, 180, 25), !_allHistory, "Last N years");
            if (recent) _allHistory = false;
            GUI.enabled = !_allHistory;
            _yearsBack = GUI.TextField(new Rect(200, 108, 80, 28), _yearsBack, 5);
            GUI.Label(new Rect(290, 111, 70, 24), "years");
            GUI.enabled = true;
            if (!string.IsNullOrEmpty(_status)) GUI.Label(new Rect(20, 148, 350, 40), _status);
            if (GUI.Button(new Rect(210, 202, 75, 30), "Cancel")) _showRange = false;
            if (GUI.Button(new Rect(295, 202, 75, 30), "Generate")) StartGeneration();
            GUI.DragWindow(new Rect(0, 0, 390, 28));
        }

        private void StartGeneration()
        {
            int? years = null;
            if (!_allHistory)
            {
                if (!int.TryParse(_yearsBack, out int parsed) || parsed <= 0) { _status = "Enter a positive whole number of years."; return; }
                years = parsed;
            }
            if (_manager.TryStart(_view, _characterId, years, out string error))
            { CloseWindows(); _awaitingStory = true; _status = string.Empty; }
            else
            {
                _status = error;
                if (error != null && error.StartsWith("Configure")) OpenSettings();
            }
        }

        private void DrawStory(int id)
        {
            if (_story == null) { _showStory = false; return; }
            EnsureStoryStyles();

            float width = _storyRect.width;
            float height = _storyRect.height;
            const float margin = 24f;
            const float headerTop = 38f;
            const float headerHeight = 76f;
            const float footerHeight = 56f;
            const float bodyPadding = 14f;

            GUI.DrawTexture(new Rect(8f, 30f, width - 16f, height - 38f), _readerBackgroundTexture);
            GUI.DrawTexture(new Rect(margin, headerTop + headerHeight - 7f, width - margin * 2f, 2f), _readerAccentTexture);

            string range = _story.YearsBack.HasValue ? "Last " + _story.YearsBack.Value + " years" : "All history";
            GUI.Label(new Rect(margin, headerTop, width - margin * 2f, 28f), _story.CharacterName, _storyTitleStyle);
            GUI.Label(
                new Rect(margin, headerTop + 32f, width - margin * 2f, 42f),
                "Model: " + _story.ModelId + "\nGenerated: " + _story.GeneratedAtUtc.ToLocalTime().ToString("g") + "   |   Range: " + range,
                _storyMetaStyle);

            Rect bodyFrame = new Rect(margin, headerTop + headerHeight, width - margin * 2f, height - headerTop - headerHeight - footerHeight - 10f);
            GUI.Box(bodyFrame, GUIContent.none, _storyBoxStyle);

            Rect scrollRect = new Rect(
                bodyFrame.x + bodyPadding,
                bodyFrame.y + bodyPadding,
                bodyFrame.width - bodyPadding * 2f,
                bodyFrame.height - bodyPadding * 2f);
            float storyTextWidth = Math.Max(260f, scrollRect.width - 28f);
            string storyText = _story.Story ?? string.Empty;
            float storyTextHeight = Math.Max(
                scrollRect.height + 1f,
                _storyBodyStyle.CalcHeight(new GUIContent(storyText), storyTextWidth) + 8f);

            _storyScroll = GUI.BeginScrollView(
                scrollRect,
                _storyScroll,
                new Rect(0, 0, storyTextWidth, storyTextHeight),
                false,
                true);
            GUI.Label(new Rect(0, 0, storyTextWidth, storyTextHeight), storyText, _storyBodyStyle);
            GUI.EndScrollView();

            float footerY = height - 44f;
            float buttonStart = width - margin - 302f;
            GUI.Label(new Rect(margin, footerY + 4f, buttonStart - margin - 10f, 24f), "Use the mouse wheel or drag the scrollbar to read the full story.", _storyFooterStyle);
            if (GUI.Button(new Rect(buttonStart, footerY, 100f, 32f), "Copy text")) CopyStoryText();
            if (GUI.Button(new Rect(buttonStart + 108f, footerY, 86f, 32f), "Close")) _showStory = false;
            if (GUI.Button(new Rect(buttonStart + 202f, footerY, 100f, 32f), "Regenerate")) ShowRange();
            GUI.DragWindow(new Rect(0, 0, width, 28));
        }

        private void CopyStoryText()
        {
            try
            {
                GUIUtility.systemCopyBuffer = _story?.Story ?? string.Empty;
                _status = "Story text copied to clipboard.";
            }
            catch (Exception ex)
            {
                _status = "Could not copy story text: " + DescribeException(ex);
            }
        }

        private void EnsureStoryStyles()
        {
            if (_storyBodyStyle != null) return;

            _storyTitleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 20,
                normal = { textColor = new Color(0.96f, 0.82f, 0.52f, 1f) },
                clipping = TextClipping.Clip,
                wordWrap = false
            };
            _storyMetaStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                normal = { textColor = new Color(0.78f, 0.70f, 0.56f, 1f) },
                wordWrap = true,
                clipping = TextClipping.Clip
            };
            _storyBodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                normal = { textColor = new Color(0.94f, 0.88f, 0.76f, 1f) },
                wordWrap = true,
                richText = false,
                clipping = TextClipping.Clip
            };
            _storyBoxStyle = new GUIStyle(GUI.skin.box)
            {
                normal = { background = _readerBodyTexture },
                padding = new RectOffset(12, 12, 12, 12)
            };
            _storyFooterStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                normal = { textColor = new Color(0.66f, 0.60f, 0.49f, 1f) },
                wordWrap = false,
                clipping = TextClipping.Clip
            };
        }

        private bool HasOpenModal()
        {
            return _showRange || _showStory || _showSettings;
        }

        private void DrawModalBackdrop()
        {
            EnsureReaderTextures();
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), _modalBackdropTexture);
        }

        private void EnsureReaderTextures()
        {
            if (_modalBackdropTexture != null) return;
            _modalBackdropTexture = MakeTexture(new Color(0f, 0f, 0f, 0.72f));
            _readerBackgroundTexture = MakeTexture(new Color(0.055f, 0.042f, 0.030f, 0.97f));
            _readerBodyTexture = MakeTexture(new Color(0.13f, 0.095f, 0.060f, 0.98f));
            _readerAccentTexture = MakeTexture(new Color(0.70f, 0.49f, 0.22f, 1f));
        }

        private static Texture2D MakeTexture(Color color)
        {
            var texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
        }

        private void DrawStatus()
        {
            if (_statusStyle == null)
            {
                _statusStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 13,
                    wordWrap = true,
                    clipping = TextClipping.Clip
                };
            }

            float width = Math.Min(520f, Math.Max(325f, Screen.width - 80f));
            float textHeight = _statusStyle.CalcHeight(new GUIContent(_status), width - 24f);
            float height = Math.Min(160f, Math.Max(58f, textHeight + 20f));
            Rect rect = new Rect(Screen.width - width - 40f, 240f, width, height);
            GUI.Box(rect, GUIContent.none);
            GUI.Label(new Rect(rect.x + 12f, rect.y + 10f, rect.width - 24f, rect.height - 20f), _status, _statusStyle);
        }

        private void DrawSettings(int id)
        {
            GUI.Label(new Rect(20, 45, 120, 24), "API key");
            _apiKey = GUI.PasswordField(new Rect(145, 42, 350, 28), _apiKey, '*');
            GUI.Label(new Rect(20, 90, 120, 24), "Model ID");
            _modelId = GUI.TextField(new Rect(145, 87, 350, 28), _modelId);
            GUI.Label(new Rect(20, 128, 475, 45), "Stored as plaintext in this mod's local Settings.lua. Use a restricted key.");
            if (GUI.Button(new Rect(330, 205, 75, 30), "Cancel")) _showSettings = false;
            if (GUI.Button(new Rect(420, 205, 75, 30), "Save"))
            {
                try { _settingsStore.Save(new OpenRouterSettings { ApiKey = _apiKey, ModelId = _modelId }); _showSettings = false; _status = "OpenRouter settings saved."; }
                catch (Exception ex) { _status = "Could not save settings: " + DescribeException(ex); }
            }
            GUI.DragWindow(new Rect(0, 0, 520, 28));
        }

        private void ShowRange()
        {
            _showRange = true;
            _showStory = false;
            _showSettings = false;
        }

        private void ShowStory()
        {
            _showRange = false;
            _showStory = true;
            _showSettings = false;
        }

        private void ShowSettings()
        {
            _showRange = false;
            _showStory = false;
            _showSettings = true;
        }

        private static string DescribeException(Exception ex)
        {
            Exception root = ex.GetBaseException();
            return string.IsNullOrEmpty(root.Message) ? root.GetType().Name : root.Message;
        }

        private static Rect Center(Rect rect)
        { rect.x = (Screen.width - rect.width) / 2f; rect.y = (Screen.height - rect.height) / 2f; return rect; }

        private static Rect CenterLarge(Rect rect)
        {
            rect.width = Math.Min(1280, Math.Max(420, Screen.width - 80));
            rect.height = Math.Min(880, Math.Max(360, Screen.height - 80));
            return Center(rect);
        }
    }
}
