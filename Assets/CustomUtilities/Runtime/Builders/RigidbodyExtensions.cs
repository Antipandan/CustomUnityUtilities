using UnityEngine;

namespace CustomUtility
{
    public static class RigidbodyExtensions
    {
        /// <summary>
        /// Sets the angular damping of a Rigidbody instance using float values via <see cref="Rigidbody.angularDamping" />.
        /// Allows you to configure rotational friction programmatically, which is useful for stabilization and motion control.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="angularDamping">The new angular damping value (0.0 = none, 1.0 = maximum friction)</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithAngularDamping(this Rigidbody instance, float angularDamping)
        {
            instance.angularDamping = angularDamping;
            return instance;
        }

        /// <summary>
        /// Sets the angular velocity of a Rigidbody instance using Vector3 values via <see cref="Rigidbody.angularVelocity" />.
        /// Allows you to control rotational motion programmatically, which is useful for physics-based animation.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="angularVelocity">The new angular velocity vector (rad/s)</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithAngularVelocity(this Rigidbody instance, Vector3 angularVelocity)
        {
            instance.angularVelocity = angularVelocity;
            return instance;
        }

        /// <summary>
        /// Enables or disables automatic center of mass calculation for a Rigidbody instance using boolean values via <see cref="Rigidbody.automaticCenterOfMass" />.
        /// Allows you to control physics center calculation programmatically, which is useful for custom body configurations.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="automaticCenterOfMass">If true, center of mass recalculates during simulation; if false, it's fixed.</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithAutomaticCenterOfMass(this Rigidbody instance, bool automaticCenterOfMass)
        {
            instance.automaticCenterOfMass = automaticCenterOfMass;
            return instance;
        }

        /// <summary>
        /// Calculates inertia tensor automatically for a Rigidbody instance using boolean values via <see cref="Rigidbody.automaticInertiaTensor" />.
        /// Allows you to control physics inertia computation programmatically, which is useful for complex object shapes.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="automaticInertiaTensor">If true, inertia tensor is calculated from mesh; if false, it's set manually.</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithInertiaTensor(this Rigidbody instance, bool automaticInertiaTensor)
        {
            instance.automaticInertiaTensor = automaticInertiaTensor;   
            return instance;
        }

        /// <summary>
        /// Sets the center of mass of a Rigidbody instance using Vector3 values via <see cref="Rigidbody.centerOfMass" />.
        /// Allows you to define physical center programmatically, which is useful for custom physics objects.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="centerOfMass">The new center of mass position relative to transform origin</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithCenterOfMass(this Rigidbody instance, Vector3 centerOfMass)
        {
            instance.centerOfMass = centerOfMass;
            return instance;
        }

        /// <summary>
        /// Sets the collision detection mode of a Rigidbody instance using CollisionDetectionMode enum values via <see cref="Rigidbody.collisionDetectionMode" />.
        /// Allows you to configure physics collision behavior programmatically, which is useful for simulation tuning.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="collisionDetectionMode">The new collision mode (Continuous, Discrete, or Fixed)</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithCollisionDetectionMode(this Rigidbody instance, CollisionDetectionMode collisionDetectionMode)
        {
            instance.collisionDetectionMode = collisionDetectionMode;
            return instance;
        }

        /// <summary>
        /// Sets the motion constraints of a Rigidbody instance using RigidbodyConstraints enum values via <see cref="Rigidbody.constraints" />.
        /// Allows you to restrict body movement programmatically, which is useful for articulated physics systems.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="constraints">The new constraints mask (Translation or Rotation restrictions)</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithConstraints(this Rigidbody instance, RigidbodyConstraints constraints)
        {
            instance.constraints = constraints;
            return instance;
        }

        /// <summary>
        /// Enables or disables collision detection for a Rigidbody instance using boolean values via <see cref="Rigidbody.detectCollisions" />.
        /// Allows you to control physics collision triggering programmatically, which is useful for object interaction management.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="detectCollisions">If true, collisions are detected; if false, it's disabled.</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithDetectCollisions(this Rigidbody instance, bool detectCollisions)
        {
            instance.detectCollisions = detectCollisions;
            return instance;
        }

        /// <summary>
        /// Sets the layer mask for excluded colliding objects using LayerMask values via <see cref="Rigidbody.excludeLayers" />.
        /// Allows you to define collision exclusions programmatically, which is useful for object interaction filtering.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="excludeLayers">The layer mask of objects to exclude from collisions</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithExcludeLayers(this Rigidbody instance, LayerMask excludeLayers)
        {
            instance.excludeLayers = excludeLayers;
            return instance;
        }

        /// <summary>
        /// Enables or disables rotation freeze for a Rigidbody instance using boolean values via <see cref="Rigidbody.freezeRotation" />.
        /// Allows you to control rotational restrictions programmatically, which is useful for linear object physics.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="freezeRotation">If true, rotation is frozen; if false, it can rotate freely.</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithFreezeRotation(this Rigidbody instance, bool freezeRotation)
        {
            instance.freezeRotation = freezeRotation;
            return instance;
        }

        /// <summary>
        /// Sets the layer mask for included colliding objects using LayerMask values via <see cref="Rigidbody.includeLayers" />.
        /// Allows you to define collision inclusions programmatically, which is useful for object interaction grouping.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="includeLayers">The layer mask of objects to include in collisions</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithIncludeLayers(this Rigidbody instance, LayerMask includeLayers)
        {
            instance.includeLayers = includeLayers;
            return instance;
        }

        /// <summary>
        /// Sets the interpolation mode of a Rigidbody instance using RigidbodyInterpolation enum values via <see cref="Rigidbody.interpolation" />.
        /// Allows you to configure physics rendering programmatically, which is useful for smooth movement control.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="interpolation">The new interpolation mode (None or Interpolate)</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithInterpolation(this Rigidbody instance, RigidbodyInterpolation interpolation)
        {
            instance.interpolation = interpolation;
            return instance;
        }

        /// <summary>
        /// Sets the kinematic state of a Rigidbody instance using boolean values via <see cref="Rigidbody.isKinematic" />.
        /// Allows you to control whether object is affected by physics programmatically, which is useful for animated characters.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="isKinematic">If true, the object doesn't respond to physics; if false, it's dynamic.</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithIsKinematic(this Rigidbody instance, bool isKinematic)
        {
            instance.isKinematic = isKinematic;
            return instance;
        }

        /// <summary>
        /// Sets the linear damping of a Rigidbody instance using float values via <see cref="Rigidbody.linearDamping" />.
        /// Allows you to configure translational friction programmatically, which is useful for ground contact simulation.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="linearDamping">The new linear damping value (0.0 = none, 1.0 = maximum friction)</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithLinearDamping(this Rigidbody instance, float linearDamping)
        {
            instance.linearDamping = linearDamping;
            return instance;
        }

        /// <summary>
        /// Sets the linear velocity of a Rigidbody instance using Vector3 values via <see cref="Rigidbody.linearVelocity" />.
        /// Allows you to control translational motion programmatically, which is useful for physics-based animation.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="linearVelocity">The new linear velocity vector (m/s)</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithLinearVelocity(this Rigidbody instance, Vector3 linearVelocity)
        {
            instance.linearVelocity = linearVelocity;
            return instance;
        }

        /// <summary>
        /// Sets the mass of a Rigidbody instance using float values via <see cref="Rigidbody.mass" />.
        /// Allows you to define physical weight programmatically, which is useful for object simulation control.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="mass">The new mass value (0.0 to positive float)</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithMass(this Rigidbody instance, float mass)
        {
            instance.mass = mass;
            return instance;
        }

        /// <summary>
        /// Sets the maximum angular velocity of a Rigidbody instance using float values via <see cref="Rigidbody.maxAngularVelocity" />.
        /// Allows you to limit rotational speed programmatically, which is useful for vehicle physics control.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="maxAngularVelocity">The maximum angular velocity allowed (rad/s)</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithMaxAngularVelocity(this Rigidbody instance, float maxAngularVelocity)
        {
            instance.maxAngularVelocity = maxAngularVelocity;
            return instance;
        }

        /// <summary>
        /// Sets the maximum penetration velocity of a Rigidbody instance using float values via <see cref="Rigidbody.maxDepenetrationVelocity" />.
        /// Allows you to control collision resolution speed programmatically, which is useful for stable physics simulation.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="maxDepenetrationVelocity">The maximum penetration velocity allowed (m/s)</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithMaxDepenetrationVelocity(this Rigidbody instance, float maxDepenetrationVelocity)
        {
            instance.maxDepenetrationVelocity = maxDepenetrationVelocity;
            return instance;
        }

        /// <summary>
        /// Sets the maximum linear velocity of a Rigidbody instance using float values via <see cref="Rigidbody.maxLinearVelocity" />.
        /// Allows you to limit translational speed programmatically, which is useful for vehicle speed control.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="maxLinearVelocity">The maximum linear velocity allowed (m/s)</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithMaxLinearVelocity(this Rigidbody instance, float maxLinearVelocity)
        {
            instance.maxLinearVelocity = maxLinearVelocity;
            return instance;
        }

        /// <summary>
        /// Sets the position of a Rigidbody instance using Vector3 values via <see cref="Rigidbody.position" />.
        /// Allows you to control object position programmatically, which is useful for physics-based movement.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="position">The new world position in space (meters)</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithPosition(this Rigidbody instance, Vector3 position)
        {
            instance.position = position;
            return instance;
        }

        /// <summary>
        /// Sets the rotation of a Rigidbody instance using Quaternion values via <see cref="Rigidbody.rotation" />.
        /// Allows you to control rotational orientation programmatically, which is useful for object animation.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="rotation">The new rotation in world space (Quaternion)</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithRotation(this Rigidbody instance, Quaternion rotation)
        {
            instance.rotation = rotation;
            return instance;
        }

        /// <summary>
        /// Sets the rotation of a Rigidbody instance using EulerAngles values.
        /// Allows you to control rotational orientation programmatically, which is useful for object animation in degrees.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="eulerAngles">The new rotation in euler angles (x, y, z) (degrees)</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithRotation(this Rigidbody instance, Vector3 eulerAngles)
        {
            instance.rotation = Quaternion.Euler(eulerAngles);
            return instance;
        }

        /// <summary>
        /// Sets the sleep threshold of a Rigidbody instance using float values via <see cref="Rigidbody.sleepThreshold" />.
        /// Allows you to configure motion detection programmatically, which is useful for physics optimization.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="sleepThreshold">The new sleep threshold value (m/s)</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithSleepThreshold(this Rigidbody instance, float sleepThreshold)
        {
            instance.sleepThreshold = sleepThreshold;
            return instance;
        }

        /// <summary>
        /// Sets the solver iterations of a Rigidbody instance using int values via <see cref="Rigidbody.solverIterations" />.
        /// Allows you to configure physics resolution programmatically, which is useful for simulation stability.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="solverIterations">The number of iterations for solving collisions (positive integer)</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithSolverIterations(this Rigidbody instance, int solverIterations)
        {
            instance.solverIterations = solverIterations;
            return instance;
        }

        /// <summary>
        /// Enables or disables gravity application for a Rigidbody instance using boolean values via <see cref="Rigidbody.useGravity" />.
        /// Allows you to control gravitational force programmatically, which is useful for physics-based animations.
        /// </summary>
        /// <param name="instance">The Rigidbody instance to modify</param>
        /// <param name="useGravity">If true, gravity affects the object; if false, it's disabled.</param>
        /// <returns>The modified Rigidbody for fluent method chaining (builder pattern)</returns>
        public static Rigidbody WithUseGravity(this Rigidbody instance, bool useGravity)
        {
            instance.useGravity = useGravity;
            return instance;
        }
    }
}