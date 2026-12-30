namespace Game.BehaviorTree;

public delegate TaskResult ConditionDelegate<T>(T character, float dt) where T : Character;
