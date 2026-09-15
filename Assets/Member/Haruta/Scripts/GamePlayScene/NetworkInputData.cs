using Fusion;

/// <summary>
/// オンライン対戦で送信する入力
/// </summary>
public struct NetworkInputData : INetworkInput
{
    public NetworkButtons Buttons;
}


/// <summary>
/// ネットワーク入力ボタン
/// </summary>
public enum NetworkInputButton
{
    Up,
    Left,
    Down,
    Right
}