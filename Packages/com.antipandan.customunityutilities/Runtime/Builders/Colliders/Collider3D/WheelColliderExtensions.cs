using UnityEngine;

namespace CustomUtility
{
    public static class WheelColliderExtensions
    {
        /// <summary>
        /// Sets the brake torque of a WheelCollider instance using float values via <see cref="WheelCollider.brakeTorque" />.
        /// Allows you to control braking force programmatically, which is useful for vehicle physics configuration.
        /// </summary>
        /// <param name="instance">The WheelCollider instance to modify</param>
        /// <param name="breakTorque">The new brake torque value (magnitude of braking force)</param>
        /// <returns>The modified WheelCollider for fluent method chaining (builder pattern)</returns>
        public static WheelCollider WithBrakeTorque(this WheelCollider instance, float breakTorque)
        {
            instance.brakeTorque = breakTorque;
            return instance;
        }

        /// <summary>
        /// Sets the center of a WheelCollider instance using Vector3 values via <see cref="WheelCollider.center" />.
        /// Allows you to define wheel position programmatically, which is useful for custom wheel placement control.
        /// </summary>
        /// <param name="instance">The WheelCollider instance to modify</param>
        /// <param name="center">The new center value (x, y, z coordinates)</param>
        /// <returns>The modified WheelCollider for fluent method chaining (builder pattern)</returns>
        public static WheelCollider WithCenter(this WheelCollider instance, Vector3 center)
        {
            instance.center = center;
            return instance;
        }

        /// <summary>
        /// Sets the force application point distance of a WheelCollider instance using float values via <see cref="WheelCollider.forceAppPointDistance" />.
        /// Allows you to control force application programmatically, which is useful for wheel physics tuning.
        /// </summary>
        /// <param name="instance">The WheelCollider instance to modify</param>
        /// <param name="forceAppPointDistance">The new force application point distance value (distance from center)</param>
        /// <returns>The modified WheelCollider for fluent method chaining (builder pattern)</returns>
        public static WheelCollider WithForceAppPointDistance(this WheelCollider instance, float forceAppPointDistance)
        {
            instance.forceAppPointDistance = forceAppPointDistance;
            return instance;
        }

        /// <summary>
        /// Sets the forward friction of a WheelCollider instance using WheelFrictionCurve enum values via <see cref="WheelCollider.forwardFriction" />.
        /// Allows you to control longitudinal friction behavior programmatically, which is useful for traction management.
        /// </summary>
        /// <param name="instance">The WheelCollider instance to modify</param>
        /// <param name="forwardFriction">The new forward friction curve configuration (linear or custom)</param>
        /// <returns>The modified WheelCollider for fluent method chaining (builder pattern)</returns>
        public static WheelCollider WithForwardFriction(this WheelCollider instance, WheelFrictionCurve forwardFriction)
        {
            instance.forwardFriction = forwardFriction;
            return instance;
        }

        /// <summary>
        /// Sets the mass of a WheelCollider instance using float values via <see cref="WheelCollider.mass" />.
        /// Allows you to define wheel weight programmatically, which is useful for vehicle physics tuning.
        /// </summary>
        /// <param name="instance">The WheelCollider instance to modify</param>
        /// <param name="mass">The new mass value (weight of the wheel)</param>
        /// <returns>The modified WheelCollider for fluent method chaining (builder pattern)</returns>
        public static WheelCollider WithMass(this WheelCollider instance, float mass)
        {
            instance.mass = mass;
            return instance;
        }

        /// <summary>
        /// Sets the motor torque of a WheelCollider instance using float values via <see cref="WheelCollider.motorTorque" />.
        /// Allows you to control driving force programmatically, which is useful for vehicle acceleration management.
        /// </summary>
        /// <param name="instance">The WheelCollider instance to modify</param>
        /// <param name="motorTorque">The new motor torque value (driving force magnitude)</param>
        /// <returns>The modified WheelCollider for fluent method chaining (builder pattern)</returns>
        public static WheelCollider WithMotorTorque(this WheelCollider instance, float motorTorque)
        {
            instance.motorTorque = motorTorque;
            return instance;
        }

        /// <summary>
        /// Sets the radius of a WheelCollider instance using float values via <see cref="WheelCollider.radius" />.
        /// Allows you to define wheel size programmatically, which is useful for custom wheel configuration.
        /// </summary>
        /// <param name="instance">The WheelCollider instance to modify</param>
        /// <param name="radius">The new radius value (distance from center to edge)</param>
        /// <returns>The modified WheelCollider for fluent method chaining (builder pattern)</returns>
        public static WheelCollider WithRadius(this WheelCollider instance, float radius)
        {
            instance.radius = radius;
            return instance;
        }

        /// <summary>
        /// Sets the rotation speed of a WheelCollider instance using float values via <see cref="WheelCollider.rotationSpeed" />.
        /// Allows you to control rotational velocity programmatically, which is useful for wheel speed management.
        /// </summary>
        /// <param name="instance">The WheelCollider instance to modify</param>
        /// <param name="rotationSpeed">The new rotation speed value (angular velocity)</param>
        /// <returns>The modified WheelCollider for fluent method chaining (builder pattern)</returns>
        public static WheelCollider WithRotationSpeed(this WheelCollider instance, float rotationSpeed)
        {
            instance.rotationSpeed = rotationSpeed;
            return instance;
        }

        /// <summary>
        /// Sets the sideways friction of a WheelCollider instance using WheelFrictionCurve enum values via <see cref="WheelCollider.sidewaysFriction" />.
        /// Allows you to control lateral friction behavior programmatically, which is useful for cornering management.
        /// </summary>
        /// <param name="instance">The WheelCollider instance to modify</param>
        /// <param name="sidewaysFriction">The new sideways friction curve configuration (linear or custom)</param>
        /// <returns>The modified WheelCollider for fluent method chaining (builder pattern)</returns>
        public static WheelCollider WithSidewaysFriction(this WheelCollider instance,
            WheelFrictionCurve sidewaysFriction)
        {
            instance.sidewaysFriction = sidewaysFriction;
            return instance;
        }

        /// <summary>
        /// Sets the sprung mass of a WheelCollider instance using float values via <see cref="WheelCollider.sprungMass" />.
        /// Allows you to define vehicle body weight programmatically, which is useful for suspension physics tuning.
        /// </summary>
        /// <param name="instance">The WheelCollider instance to modify</param>
        /// <param name="sprungMass">The new sprung mass value (weight supported by springs)</param>
        /// <returns>The modified WheelCollider for fluent method chaining (builder pattern)</returns>
        public static WheelCollider WithSprungMass(this WheelCollider instance, float sprungMass)
        {
            instance.sprungMass = sprungMass;
            return instance;
        }

        /// <summary>
        /// Sets the steer angle of a WheelCollider instance using float values via <see cref="WheelCollider.steerAngle" />.
        /// Allows you to control wheel turning programmatically, which is useful for vehicle steering management.
        /// </summary>
        /// <param name="instance">The WheelCollider instance to modify</param>
        /// <param name="steerAngle">The new steer angle value (turning angle in radians)</param>
        /// <returns>The modified WheelCollider for fluent method chaining (builder pattern)</returns>
        public static WheelCollider WithSteerAngle(this WheelCollider instance, float steerAngle)
        {
            instance.steerAngle = steerAngle;
            return instance;
        }

        /// <summary>
        /// Sets the suspension distance of a WheelCollider instance using float values via <see cref="WheelCollider.suspensionDistance" />.
        /// Allows you to define vertical travel programmatically, which is useful for suspension tuning.
        /// </summary>
        /// <param name="instance">The WheelCollider instance to modify</param>
        /// <param name="suspensionDistance">The new suspension distance value (full travel length)</param>
        /// <returns>The modified WheelCollider for fluent method chaining (builder pattern)</returns>
        public static WheelCollider WithSuspensionDistance(this WheelCollider instance, float suspensionDistance)
        {
            instance.suspensionDistance = suspensionDistance;
            return instance;
        }

        /// <summary>
        /// Sets the suspension expansion limited option of a WheelCollider instance using boolean values via <see cref="WheelCollider.suspensionExpansionLimited" />.
        /// Allows you to control suspension behavior programmatically, which is useful for vehicle physics configuration.
        /// </summary>
        /// <param name="instance">The WheelCollider instance to modify</param>
        /// <param name="suspensionExpansionLimited">If true, suspension expansion is limited; if false, it's unlimited.</param>
        /// <returns>The modified WheelCollider for fluent method chaining (builder pattern)</returns>
        public static WheelCollider WithSuspensionExpansionLimited(this WheelCollider instance,
            bool suspensionExpansionLimited)
        {
            instance.suspensionExpansionLimited = suspensionExpansionLimited;
            return instance;
        }

        /// <summary>
        /// Sets the suspension spring configuration of a WheelCollider instance using JointSpring values via <see cref="WheelCollider.suspensionSpring" />.
        /// Allows you to control suspension stiffness programmatically, which is useful for ride comfort and handling tuning.
        /// </summary>
        /// <param name="instance">The WheelCollider instance to modify</param>
        /// <param name="suspensionSpring">The new suspension spring configuration (spring type)</param>
        /// <returns>The modified WheelCollider for fluent method chaining (builder pattern)</returns>
        public static WheelCollider WithSuspensionSpring(this WheelCollider instance, JointSpring suspensionSpring)
        {
            instance.suspensionSpring = suspensionSpring;
            return instance;
        }

        /// <summary>
        /// Sets the wheel damping rate of a WheelCollider instance using float values via <see cref="WheelCollider.wheelDampingRate" />.
        /// Allows you to control rotational damping programmatically, which is useful for wheel physics stabilization.
        /// </summary>
        /// <param name="instance">The WheelCollider instance to modify</param>
        /// <param name="wheelDampingRate">The new wheel damping rate value (rotation decay)</param>
        /// <returns>The modified WheelCollider for fluent method chaining (builder pattern)</returns>
        public static WheelCollider WithWheelDampingRate(this WheelCollider instance, float wheelDampingRate)
        {
            instance.wheelDampingRate = wheelDampingRate;
            return instance;
        }
    }
}