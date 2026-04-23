using UnityEngine;

public class CharacterAnimationManager : MonoBehaviour
{
    [SerializeField] Animator _animator;

    public void UpdateMovingParameter(float x, float y, bool isMoving)
    {
        _animator.SetFloat("InputX", x);
        _animator.SetFloat("InputY", y);
        _animator.SetBool("IsMoving", isMoving);

        if (isMoving)
        {
            _animator.SetFloat("LastInputX", x);
            _animator.SetFloat("LastInputY", y);
        }
    }
}