public readonly struct Move
{
        public readonly bool Action;
        public readonly float RotationSpeed;
        public readonly float MovementSpeed;

        public Move(bool action, float rotationSpeed, float movementSpeed)
        {
                Action = action;
                RotationSpeed = rotationSpeed;
                MovementSpeed = movementSpeed;
        }

}
