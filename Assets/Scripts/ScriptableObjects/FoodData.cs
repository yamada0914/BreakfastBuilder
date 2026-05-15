using UnityEngine;

[CreateAssetMenu(fileName = "NewFoodData", menuName = "BreakfastBuilder/FoodData")]
public class FoodData : ScriptableObject
{
    [Header("基本情報")]
    [Tooltip("食材または料理の名前")]
    public string foodName;

    [Tooltip("進化レベル（1が最初の食材、数字が大きいほど進化形）")]
    public int level;

    [Header("見た目")]
    [Tooltip("Inspectorとゲーム内で表示されるアイコン")]
    public Sprite icon;

    [Tooltip("ゲーム内で生成されるPrefab")]
    public GameObject prefab;

    [Header("物理パラメータ")]
    [Tooltip("オブジェクトのサイズ（Scaleに反映される）")]
    public float size = 1.0f;

    [Header("スコア")]
    [Tooltip("この食材/料理が完成したときのスコア")]
    public int score = 50;

    [Header("分類")]
    [Tooltip("生の食材（米、卵など）か、料理（ご飯、卵焼き）か")]
    public bool isCookedFood = false;
}