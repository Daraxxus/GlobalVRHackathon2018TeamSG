public enum MoveSet { RightPunch, LeftPunch, DodgeRight, DodgeLeft, Neutral }

public interface IMove  {
    MoveSet Move { get; }
}
