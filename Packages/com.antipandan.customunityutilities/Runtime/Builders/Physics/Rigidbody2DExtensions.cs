using UnityEngine;

namespace CustomUtility
{
    public static class Rigidbody2DExtensions
    {
        /// <summary>
        /// Sets the angular damping of a Rigidbody2D instance using float values via <see cref="Rigidbody2D.angularDamping" />.
        /// Allows you to configure rotational friction programmatically, which is useful for stabilization and motion control in 2D physics.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="angularDamping">The new angular damping value (0.0 = none, 1.0 = maximum friction)</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithAngularDamping(this Rigidbody2D instance, float angularDamping)
        {
            instance.angularDamping = angularDamping;
            return instance;
        }

        /// <summary>
        /// Sets the angular velocity of a Rigidbody2D instance using float values via <see cref="Rigidbody2D.angularVelocity" />.
        /// Allows you to control rotational motion programmatically, which is useful for 2D physics-based animation.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="angularVelocity">The new angular velocity value (rad/s)</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithAngularVelocity(this Rigidbody2D instance, float angularVelocity)
        {
            instance.angularVelocity = angularVelocity;
            return instance;
        }

        /// <summary>
        /// Sets the body type of Rigidbody2D instance using RigidbodyType2D enum values via <see cref="Rigidbody2D.bodyType" />.
        /// Allows you to configure physics behavior programmatically, which is useful for rigid body vs character physics control.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="bodyType">The new body type (Kinematic or Dynamic)</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithBodyType(this Rigidbody2D instance, RigidbodyType2D bodyType)
        {
            instance.bodyType = bodyType;
            return instance;
        }

        /// <summary>
        /// Sets the center of mass of a Rigidbody2D instance using Vector2 values via <see cref="Rigidbody2D.centerOfMass" />.
        /// Allows you to define physical center programmatically, which is useful for custom 2D physics objects.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="centerOfMass">The new center of mass position relative to transform origin</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithCenterOfMass(this Rigidbody2D instance, Vector2 centerOfMass)
        {
            instance.centerOfMass = centerOfMass;
            return instance;
        }

        /// <summary>
        /// Sets the collision detection mode of a Rigidbody2D instance using CollisionDetectionMode2D enum values via <see cref="Rigidbody2D.collisionDetectionMode" />.
        /// Allows you to configure 2D physics collision behavior programmatically, which is useful for simulation tuning.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="collisionDetectionMode">The new collision mode (Continuous or Discrete)</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithCollisionDetectionMode(this Rigidbody2D instance,
            CollisionDetectionMode2D collisionDetectionMode)
        {
            instance.collisionDetectionMode = collisionDetectionMode;
            return instance;
        }

        /// <summary>
        /// Sets the motion constraints of a Rigidbody2D instance using RigidbodyConstraints2D enum values via <see cref="Rigidbody2D.constraints" />.
        /// Allows you to restrict 2D body movement programmatically, which is useful for articulated physics systems.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="constraints">The new constraints mask (Translation or Rotation restrictions)</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithConstraints(this Rigidbody2D instance, RigidbodyConstraints2D constraints)
        {
            instance.constraints = constraints;
            return instance;
        }

        /// <summary>
        /// Sets the layer mask for excluded colliding objects using LayerMask values via <see cref="Rigidbody2D.excludeLayers" />.
        /// Allows you to define collision exclusions programmatically, which is useful for object interaction filtering.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="excludeLayers">The layer mask of objects to exclude from collisions</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithExcludeLayers(this Rigidbody2D instance, LayerMask excludeLayers)
        {
            instance.excludeLayers = excludeLayers;
            return instance;
        }

        /// <summary>
        /// Enables or disables rotation freeze for a Rigidbody2D instance using boolean values via <see cref="Rigidbody2D.freezeRotation" />.
        /// Allows you to control rotational restrictions programmatically, which is useful for linear object 2D physics.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="freezeRotation">If true, rotation is frozen; if false, it can rotate freely.</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithFreezeRotation(this Rigidbody2D instance, bool freezeRotation)
        {
            instance.freezeRotation = freezeRotation;
            return instance;
        }

        /// <summary>
        /// Sets the gravity scale of a Rigidbody2D instance using float values via <see cref="Rigidbody2D.gravityScale" />.
        /// Allows you to control gravitational force programmatically, which is useful for custom 2D physics tuning.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="gravityScale">The new gravity scale value (1.0 = default gravity)</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithGravityScale(this Rigidbody2D instance, float gravityScale)
        {
            instance.gravityScale = gravityScale;
            return instance;
        }

        /// <summary>
        /// Sets the layer mask for included colliding objects using LayerMask values via <see cref="Rigidbody2D.includeLayers" />.
        /// Allows you to define collision inclusions programmatically, which is useful for object interaction grouping.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="includeLayers">The layer mask of objects to include in collisions</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithIncludeLayers(this Rigidbody2D instance, LayerMask includeLayers)
        {
            instance.includeLayers = includeLayers;
            return instance;
        }

        /// <summary>
        /// Sets the inertia of a Rigidbody2D instance using float values via <see cref="Rigidbody2D.inertia" />.
        /// Allows you to define rotational resistance programmatically, which is useful for custom 2D physics objects.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="inertia">The new inertia value (positive float)</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithInertia(this Rigidbody2D instance, float inertia)
        {
            instance.inertia = inertia;
            return instance;
        }

        /// <summary>
        /// Sets the interpolation mode of a Rigidbody2D instance using RigidbodyInterpolation2D enum values via <see cref="Rigidbody2D.interpolation" />.
        /// Allows you to configure 2D physics rendering programmatically, which is useful for smooth movement control.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="interpolation">The new interpolation mode (None or Interpolate)</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithInterpolation(this Rigidbody2D instance, RigidbodyInterpolation2D interpolation)
        {
            instance.interpolation = interpolation;
            return instance;
        }

        /// <summary>
        /// Sets the linear damping of a Rigidbody2D instance using float values via <see cref="Rigidbody2D.linearDamping" />.
        /// Allows you to configure translational friction programmatically, which is useful for ground contact simulation in 2D.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="linearDamping">The new linear damping value (0.0 = none, 1.0 = maximum friction)</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithLinearDamping(this Rigidbody2D instance, float linearDamping)
        {
            instance.linearDamping = linearDamping;
            return instance;
        }

        /// <summary>
        /// Sets the linear velocity of a Rigidbody2D instance using Vector2 values via <see cref="Rigidbody2D.linearVelocity" />.
        /// Allows you to control translational motion programmatically, which is useful for 2D physics-based animation.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="linearVelocity">The new linear velocity vector (m/s)</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithLinearVelocity(this Rigidbody2D instance, Vector2 linearVelocity)
        {
            instance.linearVelocity = linearVelocity;
            return instance;
        }

        /// <summary>
        /// Sets the X component of linear velocity for a Rigidbody2D instance using float values via <see cref="Rigidbody2D.linearVelocityX" />.
        /// Allows you to control horizontal motion programmatically, which is useful for 2D movement systems.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="linearVelocityX">The new X component velocity (m/s)</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithLinearVelocityX(this Rigidbody2D instance, float linearVelocityX)
        {
            instance.linearVelocityX = linearVelocityX;
            return instance;
        }

        /// <summary>
        /// Sets the Y component of linear velocity for a Rigidbody2D instance using float values via <see cref="Rigidbody2D.linearVelocityY" />.
        /// Allows you to control vertical motion programmatically, which is useful for 2D movement systems.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="linearVelocityY">The new Y component velocity (m/s)</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithLinearVelocityY(this Rigidbody2D instance, float linearVelocityY)
        {
            instance.linearVelocityY = linearVelocityY;
            return instance;
        }

        /// <summary>
        /// Sets the mass of a Rigidbody2D instance using float values via <see cref="Rigidbody2D.mass" />.
        /// Allows you to define physical weight programmatically, which is useful for 2D object simulation control.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="mass">The new mass value (0.0 to positive float)</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithMass(this Rigidbody2D instance, float mass)
        {
            instance.mass = mass;
            return instance;
        }

        /// <summary>
        /// Sets the position of a Rigidbody2D instance using Vector2 values via <see cref="Rigidbody2D.position" />.
        /// Allows you to control 2D object position programmatically, which is useful for physics-based movement.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="position">The new world position in space (meters)</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithPosition(this Rigidbody2D instance, Vector2 position)
        {
            instance.position = position;
            return instance;
        }

        /// <summary>
        /// Sets the rotation of a Rigidbody2D instance using float values via <see cref="Rigidbody2D.rotation" />.
        /// Allows you to control 2D rotational orientation programmatically, which is useful for object animation.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="rotation">The new rotation value (radians)</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithRotation(this Rigidbody2D instance, float rotation)
        {
            instance.rotation = rotation;
            return instance;
        }

        /// <summary>
        /// Sets the shared material of a Rigidbody2D instance using PhysicsMaterial2D reference via <see cref="Rigidbody2D.sharedMaterial" />.
        /// Allows you to apply collision properties programmatically, which is useful for custom 2D physics objects.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="material">The new PhysicsMaterial2D to use or null to remove material</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithSharedMaterial(this Rigidbody2D instance, PhysicsMaterial2D material)
        {
            instance.sharedMaterial = material;
            return instance;
        }

        /// <summary>
        /// Enables or disables physics simulation for a Rigidbody2D instance using boolean values via <see cref="Rigidbody2D.simulated" />.
        /// Allows you to control whether physics is active programmatically, which is useful for runtime physics toggling.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="simulated">If true, physics simulation is enabled; if false, it's disabled.</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithSimulated(this Rigidbody2D instance, bool simulated)
        {
            instance.simulated = simulated;
            return instance;
        }

        /// <summary>
        /// Sets the sleep mode of a Rigidbody2D instance using RigidbodySleepMode2D enum values via <see cref="Rigidbody2D.sleepMode" />.
        /// Allows you to configure physics optimization programmatically, which is useful for performance tuning.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="sleepMode">The new sleep mode (None or AutoSleep)</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithSleepMode(this Rigidbody2D instance, RigidbodySleepMode2D sleepMode)
        {
            instance.sleepMode = sleepMode;
            return instance;
        }

        /// <summary>
        /// Sets the total force applied to a Rigidbody2D instance using Vector2 values via <see cref="Rigidbody2D.totalForce" />.
        /// Allows you to control 2D push forces programmatically, which is useful for direct physics manipulation.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="totalForce">The new total force vector (N)</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithTotalForce(this Rigidbody2D instance, Vector2 totalForce)
        {
            instance.totalForce = totalForce;
            return instance;
        }

        /// <summary>
        /// Sets the total torque applied to a Rigidbody2D instance using float values via <see cref="Rigidbody2D.totalTorque" />.
        /// Allows you to control rotational forces programmatically, which is useful for direct physics manipulation.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="totalTorque">The new total torque value (N·m)</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithTotalTorque(this Rigidbody2D instance, float totalTorque)
        {
            instance.totalTorque = totalTorque;
            return instance;
        }

        /// <summary>
        /// Enables or disables automatic mass calculation for a Rigidbody2D instance using boolean values via <see cref="Rigidbody2D.useAutoMass" />.
        /// Allows you to control physics mass computation programmatically, which is useful for custom object properties.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="useAutoMass">If true, mass recalculates automatically; if false, it's set manually.</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D WithUseAutoMass(this Rigidbody2D instance, bool useAutoMass)
        {
            instance.useAutoMass = useAutoMass;
            return instance;
        }

        /// <summary>
        /// Enables or disables full kinematic contacts for a Rigidbody2D instance using boolean values via <see cref="Rigidbody2D.useFullKinematicContacts" />.
        /// Allows you to control advanced collision behavior programmatically, which is useful for precise 2D physics interactions.
        /// </summary>
        /// <param name="instance">The Rigidbody2D instance to modify</param>
        /// <param name="useFullKinematicContacts">If true, full kinematic contact calculation is enabled; if false, it's disabled.</param>
        /// <returns>The modified Rigidbody2D for fluent method chaining (builder pattern)</returns>
        public static Rigidbody2D UseFullKinematicContacts(this Rigidbody2D instance, bool useFullKinematicContacts)
        {
            instance.useFullKinematicContacts = useFullKinematicContacts;
            return instance;
        }
    }
}