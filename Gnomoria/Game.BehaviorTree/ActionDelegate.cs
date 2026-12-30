namespace Game.BehaviorTree;

public delegate TaskResult ActionDelegate<T>(T character, float dt) where T : Character;
