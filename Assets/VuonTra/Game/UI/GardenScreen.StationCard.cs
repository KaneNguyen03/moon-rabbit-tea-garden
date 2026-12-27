using UnityEngine;

namespace VuonTra.Game.UI
{
    public sealed partial class GardenScreen
    {
        const float CardInfoTop = 74f, CardInfoHeight = 64f, CardInfoGap = 4f, CardSceneTop = 140f, CardModesTop = 142f, CardModesFoot = 202f;

        string _cardInfoLaid;

        void LayCard()
        {
            if (string.Equals(_cardInfoLaid, _cardInfo.text)) return;
            _cardInfoLaid = _cardInfo.text;
            float extra = Mathf.Max(0f, Mathf.Ceil(_cardInfo.preferredHeight) + CardInfoGap - CardInfoHeight);
            float height = CardHeight + extra;
            _card.sizeDelta = new Vector2(CardWidth, height);
            _card.anchoredPosition = new Vector2(0f, TabCover + height / 2f);
            _cardInfo.rectTransform.Stretch(0, 1, 1, 1, 32, -(CardInfoTop + CardInfoHeight + extra), 32, CardInfoTop);
            _cardModes.Stretch(0, 1, 1, 1, 0, -(CardModesFoot + extra), 0, CardModesTop + extra);
            CardScene.MoveTo(CardSceneTop + extra);
        }
    }
}
