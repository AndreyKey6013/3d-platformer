using System;
using UnityEngine;

namespace Project
{
    [Serializable]
    public sealed class PlayerMovementSettings
    {
        [SerializeField, Min(0f)] private float _runSpeed = 5f;
        [SerializeField, Min(1f)] private float _sprintMultiplier = 1.6f;
        [SerializeField, Min(0f)] private float _acceleration = 30f;
        [SerializeField, Min(0f)] private float _deceleration = 40f;
        [SerializeField, Min(0f)] private float _airAcceleration = 14f;
        [SerializeField, Min(0f)] private float _jumpHeight = 1.5f;
        [SerializeField, Min(0f)] private float _gravity = 20f;
        [SerializeField, Min(0.01f)] private float _dashSpeed = 20f;
        [SerializeField, Min(0.01f)] private float _dashDuration = 0.25f;
        [SerializeField, Min(0.01f)] private float _liftHeight = 2.7f;

        public float RunSpeed => _runSpeed;
        public float SprintSpeed => _runSpeed * _sprintMultiplier;
        public float Acceleration => _acceleration;
        public float Deceleration => _deceleration;
        public float AirAcceleration => _airAcceleration;
        public float JumpSpeed => Mathf.Sqrt(2f * _gravity * _jumpHeight);
        public float Gravity => _gravity;
        public float DashSpeed => _dashSpeed;
        public float DashDuration => _dashDuration;
        public float LiftSpeed => Mathf.Sqrt(2f * _gravity * _liftHeight);
    }
}
