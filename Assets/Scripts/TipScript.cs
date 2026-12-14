using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public sealed class TipScript : MonoBehaviour {
    private static readonly string[] Tips = {
        "Tip: 자성은 자석에 반응하는 물질의 성질이다.",
        "Tip: 자성체는 외부 자기장에 의해 자기화되는 성질을 가진 물질이다.",
        "Tip: 자기화는 물질 내 원자 자석들이 외부 자기장에 반응해 물질이 자성을 띄는 현상이다.",
        "Tip: 자성체에는 강자성체, 반자성체, 상자성체 3종류가 존재한다.",
        "Tip: 관상은 과학이 아니다!!",
        "Tip: 기린은 무정한 동물이다.",
        "Tip: 강자성체는 물체를 끌어 당긴다.",
        "Tip: 반자성체는 물체를 반대 방향으로 밀어낸다.",
        "Tip: 아ㅏㅏ 배고프다ㅏ.",
        "Tip: 이 편지는 영국에서부터 시작되어....",
        "Tip: 야스오는 과학이다.",
        "Tip: 내가 태어난 날은 내 생일과 같다.",
        "Tip: 무려 레몬 한개에는 비타민C가 레몬 한개 만큼 들어있다."
    };

    [FormerlySerializedAs("textmess")]
    [SerializeField] private TextMeshProUGUI tipText;

    public void Click() {
        if (tipText == null) return;
        tipText.text = Tips[Random.Range(0, Tips.Length)];
    }
}
