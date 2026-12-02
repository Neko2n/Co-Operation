using TMPro;
using Unity.Mathematics;
using UnityEngine;

public class HudManager : MonoBehaviour
{
    [field: SerializeField] public GameManager Game { get; private set; }

    [Header("Widgets")]
    [SerializeField]
    private TextMeshProUGUI timer;

    void Update()
    {
        this.timer.SetText("{0:0}", math.max(0f, math.ceil(this.Game.SecondsRemaining)));
    }
}
