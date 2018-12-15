using UnityEngine;

[CreateAssetMenu(menuName = "MoveSet")]
public class BaseMove : ScriptableObject, IMove
{
    [SerializeField] private MoveSet move;
    public MoveSet Move { get { return move; } }

    [SerializeField] private MoveSet counterMove;
    public MoveSet CounterMove { get { return counterMove; } }
}
