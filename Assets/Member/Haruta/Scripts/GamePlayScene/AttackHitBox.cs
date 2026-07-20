using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class AttackHitBox : MonoBehaviour
{
    [SerializeField]
    private PlayerController m_owner;

    private void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 自分自身には当たらない
        if (other.transform.root == transform.root)
            return;

        if (other.TryGetComponent(out BodyPart bodyPart))
        {
            bodyPart.Damage();
        }
    }
}