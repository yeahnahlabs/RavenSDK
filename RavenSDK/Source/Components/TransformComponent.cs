using System.Collections.Generic;
using System.Numerics;
using RavenSDK.Debug;


namespace RavenSDK;

public class TransformComponent : Component, IExecutable
{
    public Vector3 LocalPosition { get; private set; } = Vector3.Zero;

    public Vector3 Position
    {
        get => (Owner != null && Owner.Parent != null) ? Owner.Parent.Transform.Position + LocalPosition : LocalPosition;
        set => LocalPosition = value;
    }

    public Vector3 RotationAxis { get; set; } = Vector3.UnitY;

    public float localRotationAngle { get; private set; } = 0f;

    public float RotationAngle
    {
        get => (Owner != null && Owner.Parent != null) ? Owner.Parent.Transform.RotationAngle + localRotationAngle : localRotationAngle;
        set => localRotationAngle = value;
    }


    public Vector3 LocalScale { get; private set; } = Vector3.One;

    public Vector3 Scale
    {
        get => (Owner != null && Owner.Parent != null) ? Owner.Parent.Transform.Scale + LocalScale : LocalScale;
        set => LocalScale = value;
    }
    
}