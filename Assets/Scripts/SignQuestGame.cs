using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SignQuest
{
    /// <summary>
    /// Main game flow: Title, Learn mode, Quiz mode, Result and Settings.
    /// The whole UI is built in code, so the scene only needs this component
    /// (plus a MeadowBackdrop and an AudioSynth, which the SignQuest/Build Scene menu adds).
    /// </summary>
    public class SignQuestGame : MonoBehaviour
    {
        public MeadowBackdrop Backdrop;

        const int MaxHearts = 3;
        const string BestStarsKey = "SignQuest_BestStars";
        const string BestScoreKey = "SignQuest_BestScore";

        Canvas canvas;
        Sprite frameSprite, heartFullSprite, heartEmptySprite, starSprite;
        readonly Dictionary<string, Sprite> signSprites = new Dictionary<string, Sprite>();
        readonly List<GameObject> panels = new List<GameObject>();

        GameObject titlePanel, learnPanel, quizPanel, resultPanel, settingsPanel;

        // Title
        TMP_Text bestText;

        // Learn
        int learnIndex;
        Image learnSignImage;
        TMP_Text learnWordText, learnTipText, learnCounterText;

        // Quiz
        readonly Image[] heartImages = new Image[MaxHearts];
        TMP_Text progressText, wordText, hintText;
        readonly Button[] choiceButtons = new Button[3];
        readonly Image[] choiceFills = new Image[3];
        readonly Image[] choiceSigns = new Image[3];
        readonly string[] choiceIds = new string[3];
        List<SignEntry> questions = new List<SignEntry>();
        SignEntry current;
        int qIndex, hearts, score, mistakes;
        bool wrongThisQuestion, inputLocked;

        // Result
        TMP_Text resultTitleText, resultBodyText;
        readonly Image[] resultStars = new Image[3];

        // Settings
        TMP_Text musicText, sfxText;

        // ------------------------------------------------------------------
        // Startup
        // ------------------------------------------------------------------

        void Start()
        {
            if (Backdrop == null) Backdrop = FindAnyObjectByType<MeadowBackdrop>();
            if (AudioSynth.Instance == null) new GameObject("Audio").AddComponent<AudioSynth>();

            LoadSprites();
            EnsureEventSystem();
            BuildCanvas();

            BuildTitle();
            BuildLearn();
            BuildQuiz();
            BuildResult();
            BuildSettings();

            ShowTitle();
        }

        void LoadSprites()
        {
            frameSprite      = Resources.Load<Sprite>("Art/UIFrame");
            heartFullSprite  = Resources.Load<Sprite>("Art/HeartFull");
            heartEmptySprite = Resources.Load<Sprite>("Art/HeartEmpty");
            starSprite       = Resources.Load<Sprite>("Art/StarParticle");

            foreach (var s in SignDatabase.All)
                signSprites[s.Id] = Resources.Load<Sprite>(s.ResourcePath);

            if (frameSprite == null || !signSprites.ContainsKey("hello") || signSprites["hello"] == null)
                Debug.LogWarning("SignQuest: art is missing. Run the menu SignQuest > Setup Everything.");
        }

        static void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null) return;

            var go = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            var module = go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            module.AssignDefaultActions();
#else
            go.AddComponent<StandaloneInputModule>();
#endif
        }

        void BuildCanvas()
        {
            var go = new GameObject("SignQuestUI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(transform, false);
            canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;
        }

        // ------------------------------------------------------------------
        // Small UI helpers
        // ------------------------------------------------------------------

        static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        static void Stretch(RectTransform rt, float inset = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(inset, inset);
            rt.offsetMax = new Vector2(-inset, -inset);
        }

        static void Place(RectTransform rt, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        GameObject NewPanel(string name)
        {
            var rt = NewRect(name, canvas.transform);
            Stretch(rt);
            rt.gameObject.AddComponent<CanvasGroup>();
            rt.gameObject.SetActive(false);
            panels.Add(rt.gameObject);
            return rt.gameObject;
        }

        static Image NewImage(string name, Transform parent, Sprite sprite, Color color)
        {
            var rt = NewRect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.preserveAspect = sprite != null;
            return img;
        }

        Image NewFrame(string name, Transform parent, Color color)
        {
            var img = NewImage(name, parent, frameSprite, color);
            img.preserveAspect = false;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 0.6f;
            return img;
        }

        static TextMeshProUGUI NewText(string name, Transform parent, string text, float size, Color color,
            Vector2 pos, Vector2 boxSize, bool bold = false)
        {
            var rt = NewRect(name, parent);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = TextAlignmentOptions.Center;
            t.raycastTarget = false;
            if (bold) t.fontStyle = FontStyles.Bold;
            Place(rt, pos, boxSize);
            return t;
        }

        static void StyleButton(Button btn)
        {
            btn.transition = Selectable.Transition.ColorTint;
            var c = btn.colors;
            c.normalColor = Color.white;
            c.highlightedColor = new Color(1f, 0.92f, 0.65f, 1f);
            c.pressedColor = new Color(0.7f, 0.7f, 0.75f, 1f);
            c.selectedColor = Color.white;
            c.disabledColor = Color.white;
            c.colorMultiplier = 1f;
            c.fadeDuration = 0.08f;
            btn.colors = c;
        }

        Button NewButton(string name, Transform parent, string label, Vector2 pos, Vector2 size,
            Color fill, UnityAction onClick, float fontSize = 38f)
        {
            var frame = NewFrame(name, parent, Color.white);
            Place(frame.rectTransform, pos, size);

            var btn = frame.gameObject.AddComponent<Button>();
            btn.targetGraphic = frame;
            StyleButton(btn);

            var fillImg = NewImage("Fill", frame.transform, null, fill);
            Stretch(fillImg.rectTransform, 12f);
            fillImg.raycastTarget = false;

            var txt = NewText("Label", frame.transform, label, fontSize, Palette.TextDark, Vector2.zero, Vector2.zero, true);
            Stretch(txt.rectTransform, 12f);

            btn.onClick.AddListener(PlayClick);
            btn.onClick.AddListener(onClick);
            return btn;
        }

        static void PlayClick()
        {
            if (AudioSynth.Instance != null) AudioSynth.Instance.PlayClick();
        }

        Sprite GetSign(SignEntry s)
        {
            signSprites.TryGetValue(s.Id, out var sprite);
            return sprite;
        }

        static void Shuffle<T>(IList<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                T tmp = list[i];
                list[i] = list[j];
                list[j] = tmp;
            }
        }

        // ------------------------------------------------------------------
        // Panel switching and tiny animations
        // ------------------------------------------------------------------

        void Show(GameObject panel)
        {
            foreach (var p in panels) p.SetActive(p == panel);
            StartCoroutine(PopIn(panel.transform));
        }

        IEnumerator PopIn(Transform t)
        {
            yield return Ease.Tween(0.28f, v =>
            {
                if (t != null) t.localScale = Vector3.one * Mathf.LerpUnclamped(0.92f, 1f, v);
            }, Ease.OutBack);
            if (t != null) t.localScale = Vector3.one;
        }

        IEnumerator Pop(Transform t, float delay)
        {
            t.localScale = Vector3.zero;
            if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
            yield return Ease.Tween(0.28f, v =>
            {
                if (t != null) t.localScale = Vector3.one * v;
            }, Ease.OutBack);
            if (t != null) t.localScale = Vector3.one;
        }

        IEnumerator Shake(Transform t)
        {
            Vector3 basePos = t.localPosition;
            yield return Ease.Tween(0.3f, v =>
            {
                if (t != null) t.localPosition = basePos + new Vector3(Mathf.Sin(v * 40f) * 14f * (1f - v), 0f, 0f);
            }, Ease.Linear);
            if (t != null) t.localPosition = basePos;
        }

        // ------------------------------------------------------------------
        // Title
        // ------------------------------------------------------------------

        void BuildTitle()
        {
            titlePanel = NewPanel("TitlePanel");
            var p = titlePanel.transform;

            NewText("Logo", p, "SIGN QUEST", 128f, Palette.AccentGold, new Vector2(0f, 250f), new Vector2(1000f, 160f), true);
            NewText("Subtitle", p, "Learn sign language with Hero!", 40f, Palette.TextLight, new Vector2(0f, 160f), new Vector2(1000f, 60f));
            bestText = NewText("Best", p, "", 28f, Palette.TextMuted, new Vector2(0f, 105f), new Vector2(1000f, 44f));

            NewButton("PlayBtn", p, "PLAY QUIZ", new Vector2(0f, 20f), new Vector2(440f, 90f), Palette.SuccessMint, StartQuiz);
            NewButton("LearnBtn", p, "LEARN SIGNS", new Vector2(0f, -90f), new Vector2(440f, 90f), Palette.AccentGold, ShowLearn);
            NewButton("SettingsBtn", p, "SETTINGS", new Vector2(0f, -200f), new Vector2(440f, 90f), Palette.TextMuted, ShowSettings);
        }

        void ShowTitle()
        {
            StopAllCoroutines();
            if (Backdrop != null)
            {
                Backdrop.ResetHeroProgress();
                Backdrop.TitlePanActive = true;
            }

            int stars = PlayerPrefs.GetInt(BestStarsKey, 0);
            int best = PlayerPrefs.GetInt(BestScoreKey, 0);
            bestText.text = best > 0
                ? $"Best score: {best}     Best stars: {stars}/3"
                : "Finish the quiz to earn stars!";

            Show(titlePanel);
        }

        // ------------------------------------------------------------------
        // Learn mode
        // ------------------------------------------------------------------

        void BuildLearn()
        {
            learnPanel = NewPanel("LearnPanel");
            var p = learnPanel.transform;

            var card = NewFrame("Card", p, Color.white);
            Place(card.rectTransform, new Vector2(0f, 135f), new Vector2(600f, 420f));
            var fill = NewImage("Fill", card.transform, null, Palette.PanelInner);
            Stretch(fill.rectTransform, 12f);

            learnCounterText = NewText("Counter", card.transform, "", 28f, Palette.TextMuted, new Vector2(0f, 187f), new Vector2(400f, 36f));
            learnSignImage = NewImage("Sign", card.transform, null, Color.white);
            Place(learnSignImage.rectTransform, new Vector2(0f, 40f), new Vector2(240f, 240f));
            learnWordText = NewText("Word", card.transform, "", 64f, Palette.AccentGold, new Vector2(0f, -130f), new Vector2(560f, 80f), true);

            learnTipText = NewText("Tip", p, "", 34f, Palette.TextLight, new Vector2(0f, -100f), new Vector2(1100f, 50f));

            NewButton("PrevBtn", p, "< PREV", new Vector2(-400f, 135f), new Vector2(190f, 90f), Palette.TextMuted, () => ChangeLearn(-1));
            NewButton("NextBtn", p, "NEXT >", new Vector2(400f, 135f), new Vector2(190f, 90f), Palette.AccentGold, () => ChangeLearn(1));
            NewButton("MenuBtn", p, "MENU", new Vector2(540f, 325f), new Vector2(180f, 64f), Palette.AccentAmber, ShowTitle, 30f);
        }

        void ShowLearn()
        {
            StopAllCoroutines();
            learnIndex = 0;
            RefreshLearn();
            Show(learnPanel);
        }

        void ChangeLearn(int delta)
        {
            int n = SignDatabase.All.Count;
            learnIndex = (learnIndex + delta + n) % n;
            RefreshLearn();
        }

        void RefreshLearn()
        {
            var s = SignDatabase.All[learnIndex];
            learnSignImage.sprite = GetSign(s);
            learnWordText.text = s.Word;
            learnTipText.text = s.KidTip;
            learnCounterText.text = $"{learnIndex + 1} / {SignDatabase.All.Count}";
            StartCoroutine(Pop(learnSignImage.transform, 0f));
        }

        // ------------------------------------------------------------------
        // Quiz
        // ------------------------------------------------------------------

        void BuildQuiz()
        {
            quizPanel = NewPanel("QuizPanel");
            var p = quizPanel.transform;

            for (int i = 0; i < MaxHearts; i++)
            {
                heartImages[i] = NewImage("Heart" + i, p, heartFullSprite, Color.white);
                Place(heartImages[i].rectTransform, new Vector2(-570f + i * 64f, 325f), new Vector2(56f, 56f));
            }

            progressText = NewText("Progress", p, "", 34f, Palette.TextLight, new Vector2(0f, 325f), new Vector2(700f, 50f));
            NewText("Prompt", p, "Find the sign for:", 32f, Palette.TextMuted, new Vector2(0f, 268f), new Vector2(800f, 44f));
            wordText = NewText("Word", p, "", 84f, Palette.AccentGold, new Vector2(0f, 205f), new Vector2(900f, 100f), true);
            hintText = NewText("Hint", p, "", 32f, Palette.CoralWarn, new Vector2(0f, -115f), new Vector2(1200f, 44f));

            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                var frame = NewFrame("Choice" + i, p, Color.white);
                Place(frame.rectTransform, new Vector2((i - 1) * 340f, 30f), new Vector2(300f, 250f));

                var btn = frame.gameObject.AddComponent<Button>();
                btn.targetGraphic = frame;
                StyleButton(btn);

                var fill = NewImage("Fill", frame.transform, null, Palette.SkyMid);
                Stretch(fill.rectTransform, 12f);
                fill.raycastTarget = false;

                var sign = NewImage("Sign", frame.transform, null, Color.white);
                Stretch(sign.rectTransform, 28f);
                sign.raycastTarget = false;

                btn.onClick.AddListener(() => OnChoice(idx));

                choiceButtons[i] = btn;
                choiceFills[i] = fill;
                choiceSigns[i] = sign;
            }

            NewButton("MenuBtn", p, "MENU", new Vector2(540f, 325f), new Vector2(180f, 64f), Palette.AccentAmber, ShowTitle, 30f);
        }

        void StartQuiz()
        {
            StopAllCoroutines();
            questions = new List<SignEntry>(SignDatabase.All);
            Shuffle(questions);

            qIndex = 0;
            hearts = MaxHearts;
            score = 0;
            mistakes = 0;

            if (Backdrop != null)
            {
                Backdrop.ResetHeroProgress();
                Backdrop.TitlePanActive = false;
            }

            Show(quizPanel);
            LoadQuestion();
        }

        void LoadQuestion()
        {
            current = questions[qIndex];
            wrongThisQuestion = false;
            inputLocked = false;

            var pool = new List<SignEntry>(SignDatabase.All);
            pool.RemoveAll(s => s.Id == current.Id);
            Shuffle(pool);

            var options = new List<SignEntry> { current, pool[0], pool[1] };
            Shuffle(options);

            for (int i = 0; i < 3; i++)
            {
                choiceIds[i] = options[i].Id;
                choiceSigns[i].sprite = GetSign(options[i]);
                choiceFills[i].color = Palette.SkyMid;
                choiceButtons[i].interactable = true;
                StartCoroutine(Pop(choiceButtons[i].transform, i * 0.07f));
            }

            wordText.text = current.Word;
            hintText.text = "";
            UpdateHud();
        }

        void UpdateHud()
        {
            for (int i = 0; i < MaxHearts; i++)
                heartImages[i].sprite = i < hearts ? heartFullSprite : heartEmptySprite;

            progressText.text = $"Question {Mathf.Min(qIndex + 1, questions.Count)} / {questions.Count}      Score {score}";
        }

        void OnChoice(int i)
        {
            if (inputLocked) return;

            bool correct = choiceIds[i] == current.Id;
            if (correct)
            {
                inputLocked = true;
                choiceFills[i].color = Palette.SuccessMint;
                if (AudioSynth.Instance != null) AudioSynth.Instance.PlayCorrect();
                score += wrongThisQuestion ? 50 : 100;
                hintText.text = "";
                UpdateHud();
                StartCoroutine(AfterCorrect());
            }
            else
            {
                wrongThisQuestion = true;
                mistakes++;
                hearts--;
                choiceFills[i].color = Palette.CoralWarn;
                choiceButtons[i].interactable = false;
                if (AudioSynth.Instance != null) AudioSynth.Instance.PlayWrong();
                hintText.text = "Hint: " + current.KidTip;
                StartCoroutine(Shake(choiceButtons[i].transform));
                UpdateHud();

                if (hearts <= 0)
                {
                    inputLocked = true;
                    StartCoroutine(AfterGameOver());
                }
            }
        }

        IEnumerator AfterCorrect()
        {
            if (Backdrop != null) Backdrop.AdvanceHeroToStep(qIndex + 1, questions.Count);
            yield return new WaitForSeconds(0.95f);

            qIndex++;
            if (qIndex >= questions.Count)
            {
                FinishQuiz(true);
                yield break;
            }
            LoadQuestion();
        }

        IEnumerator AfterGameOver()
        {
            yield return new WaitForSeconds(0.9f);
            FinishQuiz(false);
        }

        // ------------------------------------------------------------------
        // Result
        // ------------------------------------------------------------------

        void BuildResult()
        {
            resultPanel = NewPanel("ResultPanel");
            var p = resultPanel.transform;

            var card = NewFrame("Card", p, Color.white);
            Place(card.rectTransform, new Vector2(0f, 130f), new Vector2(780f, 440f));
            var fill = NewImage("Fill", card.transform, null, Palette.PanelInner);
            Stretch(fill.rectTransform, 12f);

            resultTitleText = NewText("Title", p, "", 72f, Palette.AccentGold, new Vector2(0f, 262f), new Vector2(740f, 90f), true);

            for (int i = 0; i < 3; i++)
            {
                resultStars[i] = NewImage("Star" + i, p, starSprite, Color.white);
                Place(resultStars[i].rectTransform, new Vector2((i - 1) * 150f, 160f), new Vector2(120f, 120f));
            }

            resultBodyText = NewText("Body", p, "", 36f, Palette.TextLight, new Vector2(0f, 55f), new Vector2(720f, 100f));

            NewButton("AgainBtn", p, "PLAY AGAIN", new Vector2(-185f, -45f), new Vector2(330f, 80f), Palette.SuccessMint, StartQuiz, 34f);
            NewButton("MenuBtn", p, "MENU", new Vector2(185f, -45f), new Vector2(330f, 80f), Palette.AccentAmber, ShowTitle, 34f);
        }

        void FinishQuiz(bool won)
        {
            int stars = 0;
            if (won) stars = mistakes == 0 ? 3 : (mistakes <= 2 ? 2 : 1);

            if (stars > PlayerPrefs.GetInt(BestStarsKey, 0)) PlayerPrefs.SetInt(BestStarsKey, stars);
            if (score > PlayerPrefs.GetInt(BestScoreKey, 0)) PlayerPrefs.SetInt(BestScoreKey, score);
            PlayerPrefs.Save();

            resultTitleText.text = won ? "GREAT JOB!" : "OUT OF HEARTS";
            resultBodyText.text = won
                ? $"Score: {score}\nYou learned all {questions.Count} signs!"
                : $"Score: {score}\nPractice in Learn mode and try again!";

            if (won)
            {
                if (AudioSynth.Instance != null) AudioSynth.Instance.PlayMilestone();
                if (Backdrop != null) Backdrop.PlayCelebrationBurst();
            }

            Show(resultPanel);
            StartCoroutine(RevealStars(stars));
        }

        IEnumerator RevealStars(int stars)
        {
            for (int i = 0; i < 3; i++)
            {
                resultStars[i].transform.localScale = Vector3.zero;
                resultStars[i].color = i < stars ? Color.white : new Color(0.24f, 0.27f, 0.37f, 1f);
            }

            yield return new WaitForSecondsRealtime(0.35f);

            for (int i = 0; i < 3; i++)
            {
                Transform t = resultStars[i].transform;
                if (i < stars && AudioSynth.Instance != null) AudioSynth.Instance.PlayCorrect();
                yield return Ease.Tween(0.35f, v => { if (t != null) t.localScale = Vector3.one * v; }, Ease.OutBack);
                yield return new WaitForSecondsRealtime(0.12f);
            }
        }

        // ------------------------------------------------------------------
        // Settings
        // ------------------------------------------------------------------

        void BuildSettings()
        {
            settingsPanel = NewPanel("SettingsPanel");
            var p = settingsPanel.transform;

            var card = NewFrame("Card", p, Color.white);
            Place(card.rectTransform, new Vector2(0f, 100f), new Vector2(760f, 440f));
            var fill = NewImage("Fill", card.transform, null, Palette.PanelInner);
            Stretch(fill.rectTransform, 12f);

            NewText("Title", p, "SETTINGS", 64f, Palette.AccentGold, new Vector2(0f, 270f), new Vector2(600f, 80f), true);

            musicText = NewText("MusicText", p, "", 40f, Palette.TextLight, new Vector2(0f, 170f), new Vector2(420f, 60f));
            NewButton("MusicDown", p, "-", new Vector2(-260f, 170f), new Vector2(90f, 80f), Palette.TextMuted, () => ChangeMusic(-0.1f), 48f);
            NewButton("MusicUp", p, "+", new Vector2(260f, 170f), new Vector2(90f, 80f), Palette.SuccessMint, () => ChangeMusic(0.1f), 48f);

            sfxText = NewText("SfxText", p, "", 40f, Palette.TextLight, new Vector2(0f, 70f), new Vector2(420f, 60f));
            NewButton("SfxDown", p, "-", new Vector2(-260f, 70f), new Vector2(90f, 80f), Palette.TextMuted, () => ChangeSfx(-0.1f), 48f);
            NewButton("SfxUp", p, "+", new Vector2(260f, 70f), new Vector2(90f, 80f), Palette.SuccessMint, () => ChangeSfx(0.1f), 48f);

            NewButton("BackBtn", p, "BACK", new Vector2(0f, -25f), new Vector2(320f, 80f), Palette.AccentAmber, ShowTitle, 36f);
        }

        void ShowSettings()
        {
            StopAllCoroutines();
            RefreshSettingsText();
            Show(settingsPanel);
        }

        void ChangeMusic(float delta)
        {
            if (AudioSynth.Instance == null) return;
            AudioSynth.Instance.SetMusicVolume(Mathf.Round((AudioSynth.Instance.MusicVol + delta) * 10f) / 10f);
            RefreshSettingsText();
        }

        void ChangeSfx(float delta)
        {
            if (AudioSynth.Instance == null) return;
            AudioSynth.Instance.SetSFXVolume(Mathf.Round((AudioSynth.Instance.SFXVol + delta) * 10f) / 10f);
            RefreshSettingsText();
        }

        void RefreshSettingsText()
        {
            float m = AudioSynth.Instance != null ? AudioSynth.Instance.MusicVol : 0f;
            float s = AudioSynth.Instance != null ? AudioSynth.Instance.SFXVol : 0f;
            musicText.text = $"Music: {Mathf.RoundToInt(m * 100f)}%";
            sfxText.text = $"Sounds: {Mathf.RoundToInt(s * 100f)}%";
        }
    }
}
