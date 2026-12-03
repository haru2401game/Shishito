using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 設定パネル（音量：マスター・BGM・SE）。
/// 入力は TitleMenuController から HandleInput() で渡される。
///
/// 行の並び：音量の行（m_rows の順） → 最後に「もどる」ボタン
/// ・上下：行を選択
/// ・左右：音量を m_step ずつ変更
/// ・決定：「もどる」選択中なら閉じる
/// マウス・タッチではスライダーを直接ドラッグできる。
/// </summary>
public class TitleSettingsPanel : MonoBehaviour
{
    [Serializable]
    private class VolumeRow
    {
        [Tooltip("どの音量を変えるか")]
        public AudioVolumeManager.Category Category;

        [Tooltip("音量スライダー")]
        public Slider Slider;

        [Tooltip("数値表示（例：80）。無くても可")]
        public TMP_Text ValueText;

        [Tooltip("選択中に色を変える背景。無くても可")]
        public Graphic Highlight;
    }


    [Header("音量の行（上から順に）")]
    [SerializeField]
    private VolumeRow[] m_rows;


    [Header("もどるボタン")]
    [SerializeField]
    private Button m_backButton;

    [Tooltip("もどるボタン選択中に色を変える背景。空ならボタンのImage")]
    [SerializeField]
    private Graphic m_backHighlight;


    [Header("操作")]
    [Tooltip("左右キー1回で変わる音量")]
    [SerializeField]
    private float m_step = 0.1f;


    [Header("見た目")]
    [SerializeField]
    private Color m_rowNormalColor = new Color(0.0f, 0.0f, 0.0f, 0.39f);

    [SerializeField]
    private Color m_rowSelectedColor = new Color(0.0f, 0.0f, 0.0f, 0.8f);


    [Header("音")]
    [Tooltip("SE・マスター音量を変えたときの確認音を鳴らすAudioSource（名前にBGMを含めないこと）")]
    [SerializeField]
    private AudioSource m_previewSource;

    [Tooltip("確認音")]
    [SerializeField]
    private AudioClip m_previewClip;

    [Tooltip("確認音を鳴らす最短間隔（秒）")]
    [SerializeField]
    private float m_previewInterval = 0.12f;


    private int m_index;

    private bool m_isInitialized;

    private float m_lastPreviewTime = -1.0f;


    /// <summary>
    /// 「もどる」を含めた行数
    /// </summary>
    private int RowCount =>
        (m_rows != null ? m_rows.Length : 0) + 1;

    private int BackIndex =>
        RowCount - 1;


    /// <summary>
    /// もどるボタンが押されたとき（マウス・タッチ）
    /// </summary>
    public event Action BackRequested;


    // =============================
    // Initialize
    // =============================

    private void Initialize()
    {
        if (m_isInitialized)
            return;

        m_isInitialized = true;

        if (m_rows != null)
        {
            for (int i = 0; i < m_rows.Length; i++)
            {
                VolumeRow row = m_rows[i];

                if (row == null || row.Slider == null)
                    continue;

                int rowIndex = i;

                row.Slider.minValue = 0.0f;
                row.Slider.maxValue = 1.0f;
                row.Slider.wholeNumbers = false;

                // キー操作はこのスクリプトで行うのでUI標準のナビゲーションは切る
                row.Slider.navigation =
                    new Navigation { mode = Navigation.Mode.None };

                row.Slider.onValueChanged.AddListener(
                    value => OnSliderChanged(rowIndex, value));

                AddPointerRelay(
                    row.Slider.gameObject,
                    rowIndex);
            }
        }

        if (m_backButton != null)
        {
            m_backButton.navigation =
                new Navigation { mode = Navigation.Mode.None };

            m_backButton.onClick.AddListener(
                () => BackRequested?.Invoke());

            AddPointerRelay(
                m_backButton.gameObject,
                BackIndex);

            if (m_backHighlight == null)
            {
                m_backHighlight = m_backButton.targetGraphic;
            }
        }
    }


    private void AddPointerRelay(
        GameObject target,
        int rowIndex)
    {
        TitleMenuPointerRelay relay =
            target.GetComponent<TitleMenuPointerRelay>();

        if (relay == null)
        {
            relay = target.AddComponent<TitleMenuPointerRelay>();
        }

        relay.Initialize(() => SelectRow(rowIndex));
    }


    // =============================
    // Open / Close
    // =============================

    public void Open()
    {
        Initialize();

        gameObject.SetActive(true);

        AudioVolumeManager manager =
            AudioVolumeManager.Instance;

        if (m_rows != null)
        {
            foreach (VolumeRow row in m_rows)
            {
                if (row == null || row.Slider == null)
                    continue;

                row.Slider.SetValueWithoutNotify(
                    manager.GetVolume(row.Category));

                UpdateValueText(row);
            }
        }

        m_index = 0;

        UpdateHighlight();
    }


    public void Close()
    {
        AudioVolumeManager.Instance.Save();

        gameObject.SetActive(false);
    }


    // =============================
    // Input
    // =============================

    /// <summary>
    /// キー・コントローラー入力を処理する
    /// </summary>
    /// <param name="vertical">上=-1 / 下=+1（押した瞬間・リピート時のみ）</param>
    /// <param name="horizontal">左=-1 / 右=+1（押した瞬間・リピート時のみ）</param>
    /// <param name="decide">決定</param>
    /// <returns>閉じる場合 true</returns>
    public bool HandleInput(
        int vertical,
        int horizontal,
        bool decide)
    {
        if (vertical != 0)
        {
            SelectRow(
                (m_index + vertical + RowCount) % RowCount);
        }

        if (horizontal != 0 &&
            m_index < BackIndex)
        {
            VolumeRow row = m_rows[m_index];

            if (row != null && row.Slider != null)
            {
                // 0.1刻みにそろえてから増減
                float value =
                    Mathf.Round(row.Slider.value / m_step) * m_step
                    + horizontal * m_step;

                row.Slider.value = Mathf.Clamp01(value);
            }
        }

        if (decide &&
            m_index == BackIndex)
        {
            return true;
        }

        return false;
    }


    // =============================
    // Slider
    // =============================

    private void OnSliderChanged(
        int rowIndex,
        float value)
    {
        VolumeRow row = m_rows[rowIndex];

        AudioVolumeManager.Instance.SetVolume(
            row.Category,
            value);

        UpdateValueText(row);

        if (row.Category != AudioVolumeManager.Category.BGM)
        {
            PlayPreview();
        }
    }


    private void UpdateValueText(VolumeRow row)
    {
        if (row.ValueText == null || row.Slider == null)
            return;

        row.ValueText.text =
            Mathf.RoundToInt(row.Slider.value * 100.0f).ToString();
    }


    private void PlayPreview()
    {
        if (m_previewSource == null || m_previewClip == null)
            return;

        if (Time.unscaledTime - m_lastPreviewTime < m_previewInterval)
            return;

        m_lastPreviewTime = Time.unscaledTime;

        m_previewSource.PlayOneShot(m_previewClip);
    }


    // =============================
    // Highlight
    // =============================

    private void SelectRow(int index)
    {
        if (index == m_index)
            return;

        m_index = index;

        UpdateHighlight();
    }


    private void UpdateHighlight()
    {
        if (m_rows != null)
        {
            for (int i = 0; i < m_rows.Length; i++)
            {
                if (m_rows[i] == null || m_rows[i].Highlight == null)
                    continue;

                m_rows[i].Highlight.color =
                    i == m_index
                    ? m_rowSelectedColor
                    : m_rowNormalColor;
            }
        }

        if (m_backHighlight != null)
        {
            m_backHighlight.color =
                m_index == BackIndex
                ? m_rowSelectedColor
                : m_rowNormalColor;
        }
    }
}
