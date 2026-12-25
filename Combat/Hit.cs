namespace Lab3.Combat;

// удар - урон + был ли крит
public readonly record struct Hit(int Damage, bool Critical);
