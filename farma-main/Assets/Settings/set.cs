using UnityEngine;
using UnityEngine.UIElements;

public class set : MonoBehaviour
{
    private Button closeButton;

    private Button masterPlusButton;
    private Button masterMinusButton;

    private Button bgmPlusButton;
    private Button bgmMinusButton;
    private Button bgmOffButton;

    private Button sfxPlusButton;
    private Button sfxMinusButton;

    private IntegerField masterValue;
    private IntegerField bgmValue;
    private IntegerField sfxValue;

    private Slider masterSlider;
    private Slider bgmSlider;
    private Slider sfxSlider;

    private bool bgmMuted = false;
    private int bgmBeforeMute = 100;
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        Time.timeScale = 0;

        var root = GetComponent<UIDocument>().rootVisualElement;

        closeButton = root.Q<Button>("CloseButton");

        masterPlusButton = root.Q<Button>("MasterPlusButton");
        masterMinusButton = root.Q<Button>("MasterMinusButton");

        bgmPlusButton = root.Q<Button>("BGMPlusButton");
        bgmMinusButton = root.Q<Button>("BGMMinusButton");
        bgmOffButton = root.Q<Button>("BGMOffButton");

        sfxPlusButton = root.Q<Button>("SFXPlusButton");
        sfxMinusButton = root.Q<Button>("SFXMinusButton");

        masterValue = root.Q<IntegerField>("MasterValue");
        bgmValue = root.Q<IntegerField>("BGMValue");
        sfxValue = root.Q<IntegerField>("SFXValue");

        masterSlider = root.Q<Slider>("MasterSlider");
        bgmSlider = root.Q<Slider>("BGMSlider");
        sfxSlider = root.Q<Slider>("SFXSlider");

        // ����� �� �ҷ�����
        masterValue.value = PlayerPrefs.GetInt("MasterVolume", 100);
        bgmValue.value = PlayerPrefs.GetInt("BGMVolume", 100);
        sfxValue.value = PlayerPrefs.GetInt("SFXVolume", 100);

        masterSlider.value = masterValue.value;
        bgmSlider.value = bgmValue.value;
        sfxSlider.value = sfxValue.value;

        closeButton.clicked += Close;

        masterPlusButton.clicked += () => ChangeValue(masterValue, masterSlider, 1);
        masterMinusButton.clicked += () => ChangeValue(masterValue, masterSlider, -1);

        bgmPlusButton.clicked += () => ChangeValue(bgmValue, bgmSlider, 1);
        bgmMinusButton.clicked += () => ChangeValue(bgmValue, bgmSlider, -1);

        sfxPlusButton.clicked += () => ChangeValue(sfxValue, sfxSlider, 1);
        sfxMinusButton.clicked += () => ChangeValue(sfxValue, sfxSlider, -1);

        bgmOffButton.clicked += ToggleBGM;

        SetupField(masterValue, masterSlider);
        SetupField(bgmValue, bgmSlider);
        SetupField(sfxValue, sfxSlider);

        SetupSlider(masterSlider, masterValue);
        SetupSlider(bgmSlider, bgmValue);
        SetupSlider(sfxSlider, sfxValue);

        if (bgmValue.value == 0)
        {
            bgmMuted = true;
            bgmOffButton.text = "ON";
            bgmOffButton.style.backgroundColor = new Color(0.2f, 0.7f, 0.2f);
        }
        else
        {
            bgmMuted = false;
            bgmOffButton.text = "OFF";
            bgmOffButton.style.backgroundColor = new Color(0.7f, 0.2f, 0.2f);
        }

        ApplyVolumes();
    }

    private void OnDisable()
    {
        Time.timeScale = 1;
    }

    private void ChangeValue(IntegerField field, Slider slider, int amount)
    {
        int value = Mathf.Clamp(field.value + amount, 0, 100);

        field.value = value;
        slider.value = value;

        ApplyVolumes();
    }

    private void SetupField(IntegerField field, Slider slider)
    {
        field.RegisterValueChangedCallback(evt =>
        {
            int value = Mathf.Clamp(evt.newValue, 0, 100);

            field.SetValueWithoutNotify(value);
            slider.SetValueWithoutNotify(value);

            ApplyVolumes();
        });
    }

    private void SetupSlider(Slider slider, IntegerField field)
    {
        slider.RegisterValueChangedCallback(evt =>
        {
            int value = Mathf.RoundToInt(evt.newValue);

            field.SetValueWithoutNotify(value);

            ApplyVolumes();
        });
    }

    private void ApplyVolumes()
    {
        float master = masterValue.value / 100f;
        float bgm = bgmValue.value / 100f;
        float sfx = sfxValue.value / 100f;

        PlayerPrefs.SetInt("MasterVolume", masterValue.value);
        PlayerPrefs.SetInt("BGMVolume", bgmValue.value);
        PlayerPrefs.SetInt("SFXVolume", sfxValue.value);
        PlayerPrefs.Save();

        if (BgmSoundManager.Instance != null)
        {
            BgmSoundManager.Instance.SetVolume(master * bgm);
        }

        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.SetMasterVolume(master);
            SFXManager.Instance.SetSFXVolume(sfx);
        }
    }

    private void ToggleBGM()
    {
        bgmMuted = !bgmMuted;

        if (bgmMuted)
        {
            bgmBeforeMute = bgmValue.value;

            bgmValue.value = 0;
            bgmSlider.value = 0;

            bgmOffButton.text = "ON";
            bgmOffButton.style.backgroundColor = new Color(0.2f, 0.7f, 0.2f);
        }
        else
        {
            // ★ 이 부분을 기존 bgmBeforeMute 대신 무조건 100이 되도록 수정합니다.
            // 단, 백업된 값이 0이었다면 대피용으로 100을 넣어줍니다.
            bgmValue.value = 100;
            bgmSlider.value = 100;

            bgmOffButton.text = "OFF";
            bgmOffButton.style.backgroundColor = new Color(0.7f, 0.2f, 0.2f);
        }

        ApplyVolumes();
    }

    public void Close()
    {
        SFXManager.Instance.Play("ButtonClick");
        gameObject.SetActive(false);
    }
}