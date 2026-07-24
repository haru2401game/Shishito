public interface IPlayerInput
{
    void Initialize(PlayerController player);

    void InputUpdate();

    void SetActive(bool active);
}