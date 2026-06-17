using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Ink.Runtime;
using UnityEngine.EventSystems;

public class DialogueManager : MonoBehaviour
{
    [Header("Params")]
    [SerializeField] private float typingSpeed = 0.04f;

    [Header("Load Globals JSON")]
    [SerializeField] private TextAsset loadGlobalsJSON;

    [Header("Dialogue UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private GameObject continueIcon;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private TextMeshProUGUI displayNameText;
    [SerializeField] private Animator portraitAnimator;
    private Animator layoutAnimator;

    [Header("Choices UI")]
    [SerializeField] private GameObject[] choices;
    private TextMeshProUGUI[] choicesText;

    [Header("Audio")]
    [SerializeField] private DialogueAudioInfoSO defaultAudioInfo;
    [SerializeField] private DialogueAudioInfoSO[] audioInfos;
    [SerializeField] private bool makePredictable;
    private DialogueAudioInfoSO currentAudioInfo;
    private Dictionary<string, DialogueAudioInfoSO> audioInfoDictionary;
    private AudioSource audioSource;

    [Header("Background Music")]
    [SerializeField] private AudioClip backgroundMusic;
    private AudioSource bgmAudioSource;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip[] sfxClips;
    private Dictionary<string, AudioClip> sfxDictionary;
    private AudioSource sfxAudioSource;

    [Header("Emote Animator")]
    [SerializeField] private Animator emoteAnimator;

    [Header("Ink JSON")]
    [SerializeField] private TextAsset inkJSON;

    [Header("Backgrounds")]
    public GameObject background; 
    public Sprite[] backgroundSprite;

    [Header("Portrait Control")]
    public GameObject portrait;
    public GameObject portraitFrame;
    public Sprite[] portraitSprites;
    
    [Header("Portrait Animation")]
    [SerializeField] private float portraitAnimationSpeed = 0.1f;
    private Dictionary<string, Sprite[]> portraitAnimationFrames; // speaker -> animation frames
    private Coroutine portraitAnimationCoroutine;
    private string currentSpeaker = "";

    private Story currentStory;
    public bool dialogueIsPlaying { get; private set; }

    private bool canContinueToNextLine = false;

    private Coroutine displayLineCoroutine;

    private static DialogueManager instance;

    //Tags
    private const string SPEAKER_TAG = "speaker";
    private const string PORTRAIT_TAG = "portrait";
    private const string PORTRAIT_ANIM_TAG = "portrait_anim";
    private const string AUDIO_TAG = "audio";
    private const string FONT_TAG = "font";
    private const string BGM_TAG = "bgm";
    private const string SFX_TAG = "sfx";

    //Variables and External Functions
    private DialogueVariables dialogueVariables;
    private InkExternalFunctions inkExternalFunctions;

    private void Awake() 
    {
        if (instance != null)
        {
            Debug.LogWarning("Found more than one Dialogue Manager in the scene");
        }
        instance = this;

        dialogueVariables = new DialogueVariables(loadGlobalsJSON);
        inkExternalFunctions = new InkExternalFunctions();

        audioSource = this.gameObject.AddComponent<AudioSource>();
        currentAudioInfo = defaultAudioInfo;

        // BGM audio source
        bgmAudioSource = this.gameObject.AddComponent<AudioSource>();
        bgmAudioSource.clip = backgroundMusic;
        bgmAudioSource.loop = true;
        bgmAudioSource.volume = 0.5f; // Adjust as needed

        // SFX audio source
        sfxAudioSource = this.gameObject.AddComponent<AudioSource>();
        sfxAudioSource.volume = 0.8f; // Adjust as needed
    }

    public static DialogueManager GetInstance() 
    {
        return instance;
    }

    private void Start() 
    {
        dialogueIsPlaying = false;
        dialoguePanel.SetActive(false);

        // get all of the choices text 
        choicesText = new TextMeshProUGUI[choices.Length];
        int index = 0;
        foreach (GameObject choice in choices) 
        {
            choicesText[index] = choice.GetComponentInChildren<TextMeshProUGUI>();
            index++;
        }

        InitializeAudioInfoDictionary();
        InitializeSFXDictionary();
        InitializePortraitAnimationDictionary();
        DialogueManager.GetInstance().EnterDialogueMode(inkJSON, emoteAnimator);
    }

    private void InitializeAudioInfoDictionary() 
    {
        audioInfoDictionary = new Dictionary<string, DialogueAudioInfoSO>();
        audioInfoDictionary.Add(defaultAudioInfo.id, defaultAudioInfo);
        foreach (DialogueAudioInfoSO audioInfo in audioInfos) 
        {
            audioInfoDictionary.Add(audioInfo.id, audioInfo);
        }
    }

    private void InitializeSFXDictionary()
    {
        sfxDictionary = new Dictionary<string, AudioClip>();
        foreach (AudioClip clip in sfxClips)
        {
            sfxDictionary.Add(clip.name, clip);
        }
    }

    private void InitializePortraitAnimationDictionary()
    {
        portraitAnimationFrames = new Dictionary<string, Sprite[]>();
        // Will be filled by ink tags: portrait_anim: speakerName, sprite1, sprite2, sprite3
    }

    private void SetCurrentAudioInfo(string id) 
    {
        DialogueAudioInfoSO audioInfo = null;
        audioInfoDictionary.TryGetValue(id, out audioInfo);
        if (audioInfo != null) 
        {
            this.currentAudioInfo = audioInfo;
        }
        else 
        {
            Debug.LogWarning("Failed to find audio info for id: " + id);
        }
    }

    private void Update() 
    {
        // return right away if dialogue isn't playing
        if (!dialogueIsPlaying) 
        {
            return;
        }

        // handle continuing to the next line in the dialogue when submit is pressed
        // NOTE: The 'currentStory.currentChoiecs.Count == 0' part was to fix a bug after the Youtube video was made
        if (canContinueToNextLine 
            && currentStory.currentChoices.Count == 0 
            && InputManager.GetInstance().GetSubmitPressed())
        {
            ContinueStory();
        }
    }

    public void EnterDialogueMode(TextAsset inkJSON, Animator emoteAnimator) 
    {
        currentStory = new Story(inkJSON.text);
        dialogueIsPlaying = true;
        dialoguePanel.SetActive(true);

        dialogueVariables.StartListening(currentStory);
        inkExternalFunctions.Bind(currentStory, emoteAnimator);

        // reset portrait, layout, and speaker
        InkExternalFunctions.showportrait(false);
        displayNameText.text = "???";
        ContinueStory();
    }

    private IEnumerator ExitDialogueMode() 
    {
        yield return new WaitForSeconds(0.2f);

        dialogueVariables.StopListening(currentStory);
        inkExternalFunctions.Unbind(currentStory);

        dialogueIsPlaying = false;
        dialoguePanel.SetActive(false);
        dialogueText.text = "";

        // go back to default audio
        SetCurrentAudioInfo(defaultAudioInfo.id);
    }

    private void ContinueStory() 
    {
        if (currentStory.canContinue) 
        {
            // set text for the current dialogue line
            if (displayLineCoroutine != null) 
            {
                StopCoroutine(displayLineCoroutine);
            }
            string nextLine = currentStory.Continue();
            // handle case where the last line is an external function
            if (nextLine.Equals("") && !currentStory.canContinue)
            {
                StartCoroutine(ExitDialogueMode());
            }
            // otherwise, handle the normal case for continuing the story
            else 
            {
                // handle tags
                HandleTags(currentStory.currentTags);
                displayLineCoroutine = StartCoroutine(DisplayLine(nextLine));
            }
        }
        else 
        {
            StartCoroutine(ExitDialogueMode());
        }
    }

    private IEnumerator DisplayLine(string line) 
    {
        // set the text to the full line, but set the visible characters to 0
        dialogueText.text = line;
        dialogueText.maxVisibleCharacters = 0;
        // hide items while text is typing
        continueIcon.SetActive(false);
        HideChoices();

        canContinueToNextLine = false;

        bool isAddingRichTextTag = false;

        // display each letter one at a time
        foreach (char letter in line.ToCharArray())
        {
            // if the submit button is pressed, finish up displaying the line right away
            if (InputManager.GetInstance().GetSubmitPressed()) 
            {
                dialogueText.maxVisibleCharacters = line.Length;
                break;
            }

            // check for rich text tag, if found, add it without waiting
            if (letter == '<' || isAddingRichTextTag) 
            {
                isAddingRichTextTag = true;
                if (letter == '>')
                {
                    isAddingRichTextTag = false;
                }
            }
            // if not rich text, add the next letter and wait a small time
            else 
            {
                PlayDialogueSound(dialogueText.maxVisibleCharacters, dialogueText.text[dialogueText.maxVisibleCharacters]);
                dialogueText.maxVisibleCharacters++;
                yield return new WaitForSeconds(typingSpeed);
            }
        }

        // actions to take after the entire line has finished displaying
        continueIcon.SetActive(true);
        DisplayChoices();

        canContinueToNextLine = true;
    }

    private void PlayDialogueSound(int currentDisplayedCharacterCount, char currentCharacter)
    {
        // set variables for the below based on our config
        AudioClip[] dialogueTypingSoundClips = currentAudioInfo.dialogueTypingSoundClips;
        int frequencyLevel = currentAudioInfo.frequencyLevel;
        float minPitch = currentAudioInfo.minPitch;
        float maxPitch = currentAudioInfo.maxPitch;
        bool stopAudioSource = currentAudioInfo.stopAudioSource;

        // play the sound based on the config
        if (currentDisplayedCharacterCount % frequencyLevel == 0)
        {
            if (stopAudioSource) 
            {
                audioSource.Stop();
            }
            AudioClip soundClip = null;
            // create predictable audio from hashing
            if (makePredictable) 
            {
                int hashCode = currentCharacter.GetHashCode();
                // sound clip
                int predictableIndex = hashCode % dialogueTypingSoundClips.Length;
                soundClip = dialogueTypingSoundClips[predictableIndex];
                // pitch
                int minPitchInt = (int) (minPitch * 100);
                int maxPitchInt = (int) (maxPitch * 100);
                int pitchRangeInt = maxPitchInt - minPitchInt;
                // cannot divide by 0, so if there is no range then skip the selection
                if (pitchRangeInt != 0) 
                {
                    int predictablePitchInt = (hashCode % pitchRangeInt) + minPitchInt;
                    float predictablePitch = predictablePitchInt / 100f;
                    audioSource.pitch = predictablePitch;
                }
                else 
                {
                    audioSource.pitch = minPitch;
                }
            }
            // otherwise, randomize the audio
            else 
            {
                // sound clip
                int randomIndex = Random.Range(0, dialogueTypingSoundClips.Length);
                soundClip = dialogueTypingSoundClips[randomIndex];
                // pitch
                audioSource.pitch = Random.Range(minPitch, maxPitch);
            }
            
            // play sound
            audioSource.PlayOneShot(soundClip);
        }
    }

    private void HideChoices() 
    {
        foreach (GameObject choiceButton in choices) 
        {
            choiceButton.SetActive(false);
        }
    }

    private void HandleTags(List<string> currentTags)
    {
        // loop through each tag and handle it accordingly
        foreach (string tag in currentTags) 
        {
            // parse the tag
            string[] splitTag = tag.Split(':');
            if (splitTag.Length != 2) { Debug.LogError("Tag could not be appropriately parsed: " + tag); }
            string tagKey = splitTag[0].Trim();
            string tagValue = splitTag[1].Trim();
            
            // handle the tag
            switch (tagKey) 
            {
                case SPEAKER_TAG:
                    displayNameText.text = tagValue;
                    currentSpeaker = tagValue;
                    break;
                case PORTRAIT_TAG:
                    InkExternalFunctions.showportrait(true);
                    Image portraitImage = portrait.GetComponent<Image>();
                    Sprite[] sprites = portraitSprites; 
                    bool spriteFound = false;
                    foreach (Sprite sprite in sprites) {
                        Debug.Log("Loaded Sprite: " + sprite.name);
                        if (sprite.name == tagValue) {
                            portraitImage.sprite = sprite;  
                            spriteFound = true;
                            // Stop animation loop if playing
                            if (portraitAnimationCoroutine != null)
                            {
                                StopCoroutine(portraitAnimationCoroutine);
                                portraitAnimationCoroutine = null;
                            }
                            break;
                        }
                    }
                    if (!spriteFound) {
                        Debug.LogError("Did not Find Sprite with name: " + tagValue);
                    }
                    break;
                case PORTRAIT_ANIM_TAG:
                    StartPortraitAnimation(tagValue);
                    break;
                case AUDIO_TAG: 
                    SetCurrentAudioInfo(tagValue);
                    break;
                case FONT_TAG:
                    if (float.TryParse(tagValue, out float result)){
                        displayNameText.fontSize = result;
                    }
                    else{ Debug.LogWarning("Font Tag did not have a Float Extension");}
                    break;
                case BGM_TAG:
                    HandleBGMTag(tagValue);
                    break;
                case SFX_TAG:
                    PlaySFX(tagValue);
                    break;
                default:
                    Debug.LogWarning("Tag came in but is not currently being handled: " + tag);
                    break;
            }
        }
    }

    private void DisplayChoices() 
    {
        List<Choice> currentChoices = currentStory.currentChoices;

        // defensive check to make sure our UI can support the number of choices coming in
        if (currentChoices.Count > choices.Length)
        {
            Debug.LogError("More choices were given than the UI can support. Number of choices given: " 
                + currentChoices.Count);
        }

        int index = 0;
        // enable and initialize the choices up to the amount of choices for this line of dialogue
        foreach(Choice choice in currentChoices) 
        {
            choices[index].gameObject.SetActive(true);
            choicesText[index].text = choice.text;
            index++;
        }
        // go through the remaining choices the UI supports and make sure they're hidden
        for (int i = index; i < choices.Length; i++) 
        {
            choices[i].gameObject.SetActive(false);
        }

        StartCoroutine(SelectFirstChoice());
    }

    private IEnumerator SelectFirstChoice() 
    {
        // Event System requires we clear it first, then wait
        // for at least one frame before we set the current selected object.
        EventSystem.current.SetSelectedGameObject(null);
        yield return new WaitForEndOfFrame();
        EventSystem.current.SetSelectedGameObject(choices[0].gameObject);
    }

    public void MakeChoice(int choiceIndex)
    {
        if (canContinueToNextLine) 
        {
            currentStory.ChooseChoiceIndex(choiceIndex);
            InputManager.GetInstance().RegisterSubmitPressed(); 
            ContinueStory();
        }
    }

    public Ink.Runtime.Object GetVariableState(string variableName) 
    {
        Ink.Runtime.Object variableValue = null;
        dialogueVariables.variables.TryGetValue(variableName, out variableValue);
        if (variableValue == null) 
        {
            Debug.LogWarning("Ink Variable was found to be null: " + variableName);
        }
        return variableValue;
    }

    // This method will get called anytime the application exits.
    // Depending on your game, you may want to save variable state in other places.
    public void OnApplicationQuit() 
    {
        dialogueVariables.SaveVariables();
    }

    private void HandleBGMTag(string tagValue)
    {
        if (tagValue == "play")
        {
            if (backgroundMusic != null && !bgmAudioSource.isPlaying)
            {
                bgmAudioSource.Play();
            }
        }
        else if (tagValue == "stop")
        {
            bgmAudioSource.Stop();
        }
        else if (tagValue == "pause")
        {
            bgmAudioSource.Pause();
        }
        else if (tagValue == "resume")
        {
            bgmAudioSource.Play();
        }
        else
        {
            Debug.LogWarning("Unknown BGM command: " + tagValue);
        }
    }

    private void PlaySFX(string sfxName)
    {
        AudioClip clip = null;
        if (sfxDictionary.TryGetValue(sfxName, out clip))
        {
            sfxAudioSource.PlayOneShot(clip);
        }
        else
        {
            Debug.LogWarning("SFX not found: " + sfxName);
        }
    }

    private void StartPortraitAnimation(string animationData)
    {
        // Stop existing animation
        if (portraitAnimationCoroutine != null)
        {
            StopCoroutine(portraitAnimationCoroutine);
            portraitAnimationCoroutine = null;
        }

        // Parse: "speakerName, sprite1, sprite2, sprite3"
        string[] parts = animationData.Split(',');
        if (parts.Length < 2)
        {
            Debug.LogError("Portrait animation data invalid: " + animationData);
            return;
        }

        string speaker = parts[0].Trim();
        List<Sprite> animationSprites = new List<Sprite>();

        // Find sprites by name
        for (int i = 1; i < parts.Length; i++)
        {
            string spriteName = parts[i].Trim();
            Sprite foundSprite = System.Array.Find(portraitSprites, s => s.name == spriteName);
            if (foundSprite != null)
            {
                animationSprites.Add(foundSprite);
            }
            else
            {
                Debug.LogWarning("Portrait sprite not found: " + spriteName);
            }
        }

        if (animationSprites.Count == 0)
        {
            Debug.LogError("No animation sprites found for: " + animationData);
            return;
        }

        // Store animation for this speaker
        portraitAnimationFrames[speaker] = animationSprites.ToArray();

        // Start animation
        InkExternalFunctions.showportrait(true);
        portraitAnimationCoroutine = StartCoroutine(AnimatePortrait(animationSprites.ToArray()));
    }

    private IEnumerator AnimatePortrait(Sprite[] frames)
    {
        Image portraitImage = portrait.GetComponent<Image>();
        int frameIndex = 0;

        while (true)
        {
            portraitImage.sprite = frames[frameIndex];
            frameIndex = (frameIndex + 1) % frames.Length;
            yield return new WaitForSeconds(portraitAnimationSpeed);
        }
    }

}